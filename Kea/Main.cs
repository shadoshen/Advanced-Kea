using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using HtmlAgilityPack;
using Kea.CommonFiles; // Import of updated models
using Newtonsoft.Json.Linq;

namespace Kea
{
    public partial class Main : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        public List<ToonListEntry> ToonList;
        public string SaveAs;

        private CancellationTokenSource _cts;
        private bool _isPaused = false;

        private static readonly HttpClient HttpClient;

        static Main()
        {
            //Globals.LoadSettings();

            var handler = new HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = new CookieContainer(),
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };

            handler.CookieContainer.Add(new Uri("https://www.webtoons.com"), new Cookie("pagGDPR", "true"));

            HttpClient = new HttpClient(handler);
            HttpClient.DefaultRequestHeaders.Add("User-Agent", Globals.SpoofedUserAgent);
            HttpClient.Timeout = TimeSpan.FromSeconds(15);
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private const int CS_DROPSHADOW = 0x00020000;
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        public Main()
        {
            Globals.LoadSettings(); // Loads saved settings at startup
            InitializeComponent();
            this.SelectFolderBtn.Text = "\uF12B"; // Folder icon (Segoe MDL2 Assets U+F12B) "\uF12B"
            this.SettingsBtn.Text = "\uE115"; // Settings icon (Segoe MDL2 Assets U+E115) "\uE115"
            QueueGrid.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            SaveAsOption.DropDownStyle = ComboBoxStyle.DropDownList;

            if (Globals.SaveMainSettings)
            {
                ApplyMainSettings();
            }
        }

        private void Main_Load(object sender, EventArgs e)
        {
            // Additional initializations if necessary
        }

        private void SettingsBtn_Click(object sender, EventArgs e)
        {
            using (var settings = new SettingsForm())
            {
                if (settings.ShowDialog(this) == DialogResult.OK && settings.SaveMainSettingsEnabled)
                {
                    SaveCurrentMainSettings();
                }
            }
        }

        private void ApplyMainSettings()
        {
            if (!string.IsNullOrEmpty(Globals.SavePath))
                SavepathTB.Text = Globals.SavePath;

            // Define the ComboBox FIRST, because it triggers the SaveAsOption_SelectedIndexChanged event.
            if (!string.IsNullOrEmpty(Globals.SaveAsOption) && SaveAsOption.Items.Contains(Globals.SaveAsOption))
                SaveAsOption.SelectedItem = Globals.SaveAsOption;

            // The CheckBoxes are applied AFTERWARDS, so that ChapterFoldersCB correctly retains its saved state.
            CartoonFoldersCB.Checked = Globals.CartoonFolders;
            ChapterFoldersCB.Checked = Globals.ChapterFolders;
            HighestQualityCB.Checked = Globals.HighestQuality;
            SkipDownloadedChaptersCB.Checked = Globals.SkipDownloadedChapters;
        }

        private void SaveCurrentMainSettings()
        {
            Globals.SavePath = SavepathTB.Text;
            Globals.SaveAsOption = SaveAsOption.SelectedItem?.ToString() ?? SaveAsOption.Text;
            Globals.CartoonFolders = CartoonFoldersCB.Checked;
            Globals.ChapterFolders = ChapterFoldersCB.Checked;
            Globals.HighestQuality = HighestQualityCB.Checked;
            Globals.SkipDownloadedChapters = SkipDownloadedChaptersCB.Checked;

            Globals.SaveSettings();
        }

        private void HandleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void AddToQueueBtn_Click(object sender, EventArgs e)
        {
            string[] lines = URLTextbox.Text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string lineRaw in lines)
            {
                string line = lineRaw.Trim();

                if (!line.Contains("https://www.webtoons.com/") || !line.Contains("/list?title_no=")) continue;

                if (!Uri.TryCreate(line, UriKind.Absolute, out Uri lineUri)) continue;

                string toonName = lineUri.Segments.Length >= 4 ? lineUri.Segments[3].TrimEnd('/') : string.Empty;
                if (string.IsNullOrEmpty(toonName)) continue;

                var query = HttpUtility.ParseQueryString(lineUri.Query);
                if (!int.TryParse(query.Get("title_no"), out int titleNo)) continue;

                string languageCode = query.Get("language");
                if (Helpers.IsStringEmptyNullOrWhiteSpace(languageCode))
                {
                    languageCode = "default";
                }
                else
                {
                    line = Helpers.RemoveQueryStringByKey(line, "language");
                }

                string teamVersion = query.Get("teamVersion");
                if (Helpers.IsStringEmptyNullOrWhiteSpace(teamVersion))
                {
                    teamVersion = "default";
                }
                else
                {
                    line = Helpers.RemoveQueryStringByKey(line, "teamVersion");
                }

                if (languageCode == "default" && teamVersion != "default")
                {
                    MessageBox.Show("default language can't have a team version.");
                    continue;
                }

                bool exists = QueueGrid.Rows.Cast<DataGridViewRow>().Any(row =>
                    row.Cells["titleName"].Value?.ToString() == toonName &&
                    row.Cells["titleNo"].Value?.ToString() == titleNo.ToString() &&
                    row.Cells["titleTranslationLanguageCode"].Value?.ToString() == languageCode &&
                    row.Cells["titleTranslationTeamVersion"].Value?.ToString() == teamVersion
                );

                if (!exists)
                {
                    QueueGrid.Rows.Add(titleNo, toonName, "1", "end", languageCode, teamVersion, line);
                }
            }
            URLTextbox.Text = "";
        }

        private async void StartBtn_Click(object sender, EventArgs e)
        {
            // Case 1: Resuming after a pause
            if (_isPaused && _cts != null)
            {
                _isPaused = false;
                ProcessInfo.Text = "Resuming...";
                SetButtonsState(isRunning: true, isPaused: false);
                return;
            }

            // Case 2: New start
            DisableAllControls(this);

            Label7.Text = "Advanced-Kea v1.3.5.5 (Scraping in progress...)";
            EnableControls(Label7);
            Label7.ForeColor = Color.LightGray;

            SaveAs = SaveAsOption.Text;

            if (SkipDownloadedChaptersCB.Checked && SaveAs == "multiple images")
            {
                MessageBox.Show("Skipping downloaded chapters cannot be used while saving as \"multiple images\"");
                ResetTitleUI();
                EnableAllControls(this);
                SetButtonsState(isRunning: false, isPaused: false);
                return;
            }

            bool wasWarned = false;
            foreach (DataGridViewRow r in QueueGrid.Rows)
            {
                if (r.IsNewRow) continue;

                if (!int.TryParse(r.Cells["titleEpBegin"].Value?.ToString(), out int start) || start < 1)
                {
                    MessageBox.Show("The start chapter must be a number greater than zero!");
                    ResetTitleUI();
                    EnableAllControls(this);
                    SetButtonsState(isRunning: false, isPaused: false);
                    return;
                }

                string endVal = r.Cells["titleEpEnd"].Value?.ToString();
                int end = 0;
                if (endVal != "end")
                {
                    if (!int.TryParse(endVal, out end) || end < 1)
                    {
                        MessageBox.Show("The end chapter must be a number greater than zero or 'end'!");
                        ResetTitleUI();
                        EnableAllControls(this);
                        SetButtonsState(isRunning: false, isPaused: false);
                        return;
                    }
                }

                if (end != 0 && end < start)
                {
                    MessageBox.Show("The start chapter must be smaller than the end chapter!");
                    ResetTitleUI();
                    EnableAllControls(this);
                    SetButtonsState(isRunning: false, isPaused: false);
                    return;
                }

                if (!wasWarned && HighestQualityCB.Checked && r.Cells["titleTranslationLanguageCode"].Value?.ToString() != "default")
                {
                    MessageBox.Show("Warning! High quality options will be ignored for fan translations.");
                    wasWarned = true;
                }
            }

            EnableControls(HandleBar);
            EnableControls(ExitBtn);
            EnableControls(MinimizeBtn);
            EnableControls(StartBtn);
            EnableControls(PauseBtn);
            EnableControls(CancelBtn);

            _cts = new CancellationTokenSource();
            _isPaused = false;
            SetButtonsState(isRunning: true, isPaused: false);

            try
            {
                await DownloadQueueAsync(_cts.Token);
            }
            catch (OperationCanceledException)
            {
                ProcessInfo.Text = "Cancelled!";
                ProgressBar.Value = ProgressBar.Minimum;
            }
            finally
            {
                _cts?.Dispose();
                _cts = null;
                _isPaused = false;

                ResetTitleUI();
                EnableAllControls(this);
                SetButtonsState(isRunning: false, isPaused: false);
                if (SaveAs != "multiple images") ChapterFoldersCB.Enabled = false;
            }
        }

        private void ResetTitleUI()
        {
            Label7.Text = "Advanced-Kea v1.3.5.5";
            Label7.ForeColor = Color.White;
        }

        private async Task DownloadQueueAsync(CancellationToken token)
        {
            if (!SavepathTB.Text.Contains('\\'))
            {
                SavepathTB.Text = "please select a directory for saving";
                return;
            }
            if (QueueGrid.Rows.Count == 0) return;

            ToonList = new List<ToonListEntry>();

            foreach (DataGridViewRow r in QueueGrid.Rows)
            {
                await WaitIfPausedAsync(token); // <-- HERE: pause/cancel between each chapter retrieval
                if (!r.IsNewRow)
                {
                    await GetChapterAsync(r, token); // <-- We pass the token
                }
            }

            for (int t = 0; t < ToonList.Count; t++)
            {
                await WaitIfPausedAsync(token); // <-- HERE: pause/cancel between each comic
                await DownloadComicAsync(ToonList[t], token); // <-- We pass the token
            }

            ProcessInfo.Text = "done!";

            // WinForms tip: force the bar to jump instantly to 100% without a slow animation
            if (ProgressBar.Maximum > ProgressBar.Minimum)
            {
                ProgressBar.Value = ProgressBar.Maximum;
                ProgressBar.Value = ProgressBar.Maximum - 1;
                ProgressBar.Value = ProgressBar.Maximum;
            }
        }

        private async Task GetChapterAsync(DataGridViewRow r, CancellationToken token)
        {
            string line = r.Cells["titleUrl"].Value?.ToString();
            if (Helpers.IsStringEmptyNullOrWhiteSpace(line)) return;

            var currentToonEntry = new ToonListEntry();
            var toonEpisodeList = new List<EpisodeListEntry>();

            int urlEnd = (line.IndexOf('&') == -1) ? line.Length : line.IndexOf('&');
            line = line.Substring(0, urlEnd);
            Uri baseUri = new Uri(line);

            currentToonEntry.ToonInfo.TitleNo = Convert.ToInt32(r.Cells["titleNo"].Value);
            currentToonEntry.ToonInfo.ToonTitleName = r.Cells["titleName"].Value?.ToString();
            currentToonEntry.ToonInfo.StartDownloadAtEpisode = r.Cells["titleEpBegin"].Value?.ToString();
            currentToonEntry.ToonInfo.StopDownloadAtEpisode = r.Cells["titleEpEnd"].Value?.ToString();
            currentToonEntry.ToonInfo.ToonTranslationLanguageCode = r.Cells["titleTranslationLanguageCode"].Value?.ToString();
            currentToonEntry.ToonInfo.ToonTranslationTeamVersion = r.Cells["titleTranslationTeamVersion"].Value?.ToString();

            int i = 0;
            string nextPageUrl = line + "&page=1";
            int episodeBegin = int.Parse(currentToonEntry.ToonInfo.StartDownloadAtEpisode);
            int episodeEnd = (currentToonEntry.ToonInfo.StopDownloadAtEpisode == "end") ? -1 : int.Parse(currentToonEntry.ToonInfo.StopDownloadAtEpisode);

            while (true)
            {
                await WaitIfPausedAsync(token);

                i++;
                ProcessInfo.Text = $"[ ({currentToonEntry.ToonInfo.TitleNo}) {currentToonEntry.ToonInfo.ToonTitleName} ] scoping tab {i}";

                string html = await GetStringWithRetryAsync(nextPageUrl, token);
                var htmlDoc = new HtmlAgilityPack.HtmlDocument();
                htmlDoc.LoadHtml(html);

                var episodeNodes = htmlDoc.DocumentNode.SelectNodes(Globals.episodeListItemHtmlXPath);

                if (episodeNodes != null)
                {
                    foreach (var node in episodeNodes)
                    {
                        int episodeNo = -1;
                        if (node.Attributes["data-episode-no"] != null)
                        {
                            episodeNo = Convert.ToInt32(node.Attributes["data-episode-no"].Value);
                        }

                        HtmlNode innerANode = node.SelectSingleNode("./a");
                        string url = innerANode.Attributes["href"].Value;
                        string episodeTitle = innerANode.SelectSingleNode("./span[@class='subj']/span").InnerHtml;
                        string episodeSequence = innerANode.SelectSingleNode("./span[@class='tx']").InnerHtml;

                        if (episodeNo < episodeBegin || (episodeEnd != -1 && episodeNo > episodeEnd))
                        {
                            continue;
                        }

                        var currentEpisode = new EpisodeListEntry
                        {
                            EpisodeSequence = episodeSequence,
                            EpisodeNo = episodeNo,
                            EpisodeTitle = Helpers.SanitizeStringForFilePath(episodeTitle),
                            Url = url
                        };

                        toonEpisodeList.Add(currentEpisode);
                    }
                }

                string nextPage = GetWebsiteNextPageUrl(htmlDoc);
                if (Helpers.IsStringEmptyNullOrWhiteSpace(nextPage)) break;

                if (!Helpers.IsValidURL(nextPage))
                    nextPage = baseUri.GetLeftPart(UriPartial.Authority) + nextPage;

                nextPageUrl = nextPage;
            }

            toonEpisodeList.Reverse();
            currentToonEntry.EpisodeList = toonEpisodeList.ToArray();
            ToonList.Add(currentToonEntry);
        }

        private async Task DownloadComicAsync(ToonListEntry currentToon, CancellationToken token)
        {
            string baseSavePath = SavepathTB.Text.TrimEnd('\\') + @"\";
            string comicSavePath = baseSavePath + ToonHelpers.GetToonSavePath(currentToon.ToonInfo);

            if (CartoonFoldersCB.Checked)
            {
                comicSavePath += @"\";
                Directory.CreateDirectory(comicSavePath);
            }

            string suffix = (HighestQualityCB.Checked && currentToon.ToonInfo.ToonTranslationLanguageCode == "default") ? "[HQ]" : "";

            int startNr = 0;
            int endNr = currentToon.EpisodeList.Length;

            ProgressBar.Minimum = startNr * 100;
            ProgressBar.Maximum = endNr * 100;

            for (int i = startNr; i < endNr; i++)
            {
                await WaitIfPausedAsync(token);

                int episodeNo = currentToon.EpisodeList[i].EpisodeNo;

                ProcessInfo.Text = $"[ ({currentToon.ToonInfo.TitleNo}) {currentToon.ToonInfo.ToonTitleName} ] grabbing the html of chapter {episodeNo}";
                try { ProgressBar.Value = i * 100; } catch { }

                string episodeSavePath = comicSavePath + ToonHelpers.GetToonEpisodeSavePath(currentToon.EpisodeList[i], suffix);
                string archiveSavePath = episodeSavePath;

                if (SkipDownloadedChaptersCB.Checked)
                {
                    string bundlePath = $"{archiveSavePath}{ToonHelpers.GetBundleExtension(SaveAs)}";
                    if (File.Exists(bundlePath))
                    {
                        ProcessInfo.Text = $"[ ({currentToon.ToonInfo.TitleNo}) {currentToon.ToonInfo.ToonTitleName} ] Skipping chapter {episodeNo}";
                        continue;
                    }
                }

                bool chapterDirectoryWasCreated = false;
                if (ChapterFoldersCB.Checked || SaveAs != "multiple images")
                {
                    episodeSavePath += @"\";
                    Directory.CreateDirectory(episodeSavePath);
                    chapterDirectoryWasCreated = true;
                }
                else
                {
                    episodeSavePath += "_";
                }

                var downloadedImages = new List<DownloadedToonChapterFileInfo>();
                int imageNo = 0;

                string html = await GetStringWithRetryAsync(currentToon.EpisodeList[i].Url, token);
                var doc = new HtmlAgilityPack.HtmlDocument();
                doc.LoadHtml(html);

                List<string> imgUrlList = new List<string>();

                if (currentToon.ToonInfo.ToonTranslationLanguageCode == "default")
                {
                    var episodeImgs = doc.DocumentNode.SelectNodes(Globals.episodeImageHtmlXPath);
                    if (episodeImgs != null)
                    {
                        var imgList = episodeImgs.OrderBy(node => node.StreamPosition).ToArray();
                        foreach (HtmlNode imageNode in imgList)
                        {
                            imgUrlList.Add(imageNode.Attributes["data-url"].Value);
                        }
                    }
                }
                else
                {
                    string jsonResponse = await GetStringWithRetryAsync($"{Globals.naverWebtoonAPIBaseUrl}/ctrans/translatedEpisodeLanguageInfo_jsonp.json?titleNo={currentToon.ToonInfo.TitleNo}&episodeNo={episodeNo}", token);
                    JObject o = JObject.Parse(jsonResponse);

                    string selectCondition = "@.languageCode == '" + currentToon.ToonInfo.ToonTranslationLanguageCode + "'";
                    if (currentToon.ToonInfo.ToonTranslationTeamVersion != "default")
                    {
                        selectCondition += " && @.teamVersion == " + currentToon.ToonInfo.ToonTranslationTeamVersion;
                    }

                    var languagesObject = o.SelectTokens("$.result.languageList[?(" + selectCondition + ")]").OrderByDescending(r => r["likeItCount"]);
                    JToken selectedTranslation = languagesObject.FirstOrDefault();

                    if (selectedTranslation != null)
                    {
                        string teamName = selectedTranslation["teamName"].ToString();
                        string teamVersion = selectedTranslation["teamVersion"].ToString();
                        string languageName = selectedTranslation["languageName"].ToString();

                        string imageListJsonResponse = await GetStringWithRetryAsync($"{Globals.naverWebtoonAPIBaseUrl}/ctrans/translatedEpisodeDetail_jsonp.json?titleNo={currentToon.ToonInfo.TitleNo}&episodeNo={episodeNo}&languageCode={currentToon.ToonInfo.ToonTranslationLanguageCode}&teamVersion={teamVersion}", token);
                        JObject imageListO = JObject.Parse(imageListJsonResponse);
                        var imageInfo = imageListO.SelectTokens("$.result.imageInfo[*]").OrderBy(r => r["sortOrder"]);

                        foreach (JToken currentImageInfo in imageInfo)
                        {
                            imgUrlList.Add(currentImageInfo["imageUrl"].ToString());
                        }

                        if (imgUrlList.Count > 0)
                        {
                            var fileInfo = new DownloadedToonChapterFileInfo();
                            string imgName = imageNo.ToString("D5");
                            string imgSaveName = $"{imgName}.jpg";
                            string imgSavePath = $"{episodeSavePath}{imgSaveName}";

                            ToonHelpers.DrawAndSaveUnofficialWarningImage(languageName, teamName, imgSavePath);
                            fileInfo.FilePath = imgSavePath;
                            fileInfo.FilePathInArchive = imgSaveName;
                            downloadedImages.Add(fileInfo);

                            imageNo++;
                        }
                    }
                }

                string[] imgUrlArray = imgUrlList.ToArray();
                int totalImgCount = imgUrlArray.Length;

                if (totalImgCount != 0)
                {
                    totalImgCount += imageNo;
                    bool hasFailed = false;

                    foreach (string imgUrlRaw in imgUrlArray)
                    {
                        await WaitIfPausedAsync(token);

                        string imgUrl = imgUrlRaw;
                        ProcessInfo.Text = $"[ ({currentToon.ToonInfo.TitleNo}) {currentToon.ToonInfo.ToonTitleName} ] downloading image {imageNo} of chapter {episodeNo}!";

                        string imgName = imageNo.ToString("D5");
                        if (HighestQualityCB.Checked && currentToon.ToonInfo.ToonTranslationLanguageCode == "default")
                        {
                            imgUrl = Helpers.RemoveQueryStringByKey(imgUrl, "type");
                            imgName += "[HQ]";
                        }

                        var fileInfo = new DownloadedToonChapterFileInfo();
                        string imgExtension = Helpers.GetFileExtensionFromUrl(imgUrl);
                        string imgSaveName = $"{imgName}{imgExtension}";
                        string imgSavePath = $"{episodeSavePath}{imgSaveName}";

                        try
                        {
                            await DownloadImageWithRetryAsync(imgUrl, currentToon.EpisodeList[i].Url, imgSavePath, token);
                        }
                        catch (OperationCanceledException)
                        {
                            throw;
                        }
                        catch
                        {
                            imgSaveName = $"{imgName}_failed.png";
                            imgSavePath = $"{episodeSavePath}{imgSaveName}";
                            ToonHelpers.DrawAndSaveNotFoundImage(imageNo, imgSavePath);
                            hasFailed = true;
                        }

                        fileInfo.FilePath = imgSavePath;
                        fileInfo.FilePathInArchive = imgSaveName;
                        downloadedImages.Add(fileInfo);

                        try
                        {
                            int value = i * 100 + (int)((imageNo + 1) / (float)totalImgCount * 100);
                            if (value > ProgressBar.Maximum) value = ProgressBar.Maximum;

                            if (value > ProgressBar.Minimum)
                            {
                                ProgressBar.Value = value;
                                ProgressBar.Value = value - 1;
                            }
                            ProgressBar.Value = value;
                            ProgressBar.Refresh(); // Forces an immediate drawing
                        }
                        catch { }
                        imageNo++;
                    }

                    if (hasFailed) archiveSavePath += "_failed";

                    ToonHelpers.CreateBundledFile(SaveAs, archiveSavePath, downloadedImages);
                    if (chapterDirectoryWasCreated && ToonHelpers.IsBundle(SaveAs))
                    {
                        Directory.Delete(episodeSavePath, true);
                    }
                }
            }
        }

        public static string GetWebsiteNextPageUrl(HtmlAgilityPack.HtmlDocument htmlDoc)
        {
            var pageNodes = htmlDoc.DocumentNode.SelectNodes(Globals.episodeListPaginatorXPath);
            if (pageNodes == null) return "";

            bool bGetNextPage = false;
            foreach (var node in pageNodes)
            {
                if (node.Attributes["href"] != null)
                {
                    if (bGetNextPage)
                    {
                        return node.Attributes["href"].Value;
                    }

                    if (node.Attributes["href"].Value == "#")
                        bGetNextPage = true;
                }
            }
            return "";
        }

        private void SetButtonsState(bool isRunning, bool isPaused)
        {
            if (isRunning && !isPaused)
            {
                // Downloading: Start disabled (very dark anthracite), Pause and Cancel enabled (white)
                StartBtn.Enabled = false;
                StartBtn.Text = "Start";

                PauseBtn.Enabled = true;

                CancelBtn.Enabled = true;
            }
            else if (isRunning && isPaused)
            {
                // Paused: Start (Resume) and Cancel enabled (white), Pause disabled (very dark anthracite)
                StartBtn.Enabled = true;
                StartBtn.Text = "Resume"; // Or leave it "Start"

                PauseBtn.Enabled = false;

                CancelBtn.Enabled = true;
            }
            else
            {
                // At a standstill: Start enabled (white), Pause and Cancel disabled (very dark anthracite)
                StartBtn.Enabled = true;
                StartBtn.Text = "Start";

                PauseBtn.Enabled = false;

                CancelBtn.Enabled = false;
            }
        }

        private async Task WaitIfPausedAsync(CancellationToken token)
        {
            while (_isPaused)
            {
                token.ThrowIfCancellationRequested();
                await Task.Delay(300, token);
            }
            token.ThrowIfCancellationRequested();
        }

        private void PauseBtn_Click(object sender, EventArgs e)
        {
            if (_cts == null) return;

            _isPaused = true;
            ProcessInfo.Text = "Paused by user. Click Start to resume or Cancel to stop.";
            SetButtonsState(isRunning: true, isPaused: true);
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            if (_cts == null) return;

            _isPaused = false;
            ProcessInfo.Text = "Cancelling...";
            CancelBtn.Enabled = false;
            PauseBtn.Enabled = false;
            StartBtn.Enabled = false;
            _cts.Cancel();
        }

        #region Network Retry Helpers
        private async Task<string> GetStringWithRetryAsync(string url, CancellationToken token)
        {
            int maxRetries = 5;
            int retryCount = 0;
            string previousStatus = ProcessInfo.Text;

            while (true)
            {
                token.ThrowIfCancellationRequested();

                try
                {
                    using (var response = await HttpClient.GetAsync(url, token))
                    {
                        response.EnsureSuccessStatusCode();
                        return await response.Content.ReadAsStringAsync();
                    }
                }
                catch (Exception ex) when (ex is HttpRequestException || ex is IOException || ex is TaskCanceledException || ex is WebException)
                {
                    // If the user clicked Cancel, we stop immediately
                    if (token.IsCancellationRequested)
                        throw new OperationCanceledException(token);

                    if (!await Helpers.IsInternetAvailableAsync())
                    {
                        ProcessInfo.Text = "Connexion perdue. En pause (en attente du réseau)...";
                        while (!await Helpers.IsInternetAvailableAsync())
                        {
                            await Task.Delay(3000, token);
                        }

                        ProcessInfo.Text = previousStatus;
                        await Task.Delay(1000, token); // Allow 1s for the VPN to stabilize the route
                        retryCount = 0;
                        continue;
                    }

                    retryCount++;
                    if (retryCount >= maxRetries)
                        throw;

                    await Task.Delay(2000, token);
                }
            }
        }

        private async Task DownloadImageWithRetryAsync(string imgUrl, string referrerUrl, string imgSavePath, CancellationToken token)
        {
            int maxRetries = 5;
            int retryCount = 0;
            string previousStatus = ProcessInfo.Text;

            while (true)
            {
                token.ThrowIfCancellationRequested();

                try
                {
                    using (var request = new HttpRequestMessage(HttpMethod.Get, imgUrl))
                    {
                        request.Headers.Referrer = new Uri(referrerUrl);
                        using (var response = await HttpClient.SendAsync(request, token))
                        {
                            // If the image truly cannot be found (404) or is refused (403), there is no point in waiting for the Internet.
                            if (response.StatusCode == HttpStatusCode.NotFound || response.StatusCode == HttpStatusCode.Forbidden)
                            {
                                response.EnsureSuccessStatusCode();
                            }

                            response.EnsureSuccessStatusCode();
                            using (var stream = await response.Content.ReadAsStreamAsync())
                            using (var fileStream = new FileStream(imgSavePath, FileMode.Create, FileAccess.Write, FileShare.None))
                            {
                                await stream.CopyToAsync(fileStream, 81920, token);
                            }
                        }
                    }
                    return; // Download successful
                }
                catch (Exception ex) when (ex is HttpRequestException || ex is IOException || ex is TaskCanceledException || ex is WebException)
                {
                    // If a partial or corrupted file was created before the interruption, it is deleted.
                    if (File.Exists(imgSavePath))
                    {
                        try { File.Delete(imgSavePath); } catch { }
                    }

                    // If the user clicked Cancel, we stop immediately
                    if (token.IsCancellationRequested)
                        throw new OperationCanceledException(token);

                    if (!await Helpers.IsInternetAvailableAsync())
                    {
                        ProcessInfo.Text = "Connection lost. Paused (waiting for network)...";
                        while (!await Helpers.IsInternetAvailableAsync())
                        {
                            await Task.Delay(3000, token);
                        }

                        ProcessInfo.Text = previousStatus;
                        await Task.Delay(1000, token);
                        retryCount = 0;
                        continue;
                    }

                    retryCount++;
                    if (retryCount >= maxRetries)
                        throw;

                    await Task.Delay(2000, token);
                }
            }
        }
        #endregion

        #region visuals
        private void ExitBtn_Click(object sender, EventArgs e) { Application.Exit(); }
        private void ExitBtn_MouseEnter(object sender, EventArgs e) { ExitBtn.BackColor = Color.FromArgb(255, 20, 70, 34); }
        private void ExitBtn_MouseLeave(object sender, EventArgs e) { ExitBtn.BackColor = Color.FromArgb(255, 0, 30, 14); }

        private void MinimizeBtn_Click(object sender, EventArgs e) { WindowState = FormWindowState.Minimized; }
        private void MinimizeBtn_MouseEnter(object sender, EventArgs e) { MinimizeBtn.BackColor = Color.FromArgb(255, 20, 70, 34); }
        private void MinimizeBtn_MouseLeave(object sender, EventArgs e) { MinimizeBtn.BackColor = Color.FromArgb(255, 0, 30, 14); }

        private void SelectFolderBtn_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofile = new OpenFileDialog
            {
                ValidateNames = false,
                CheckFileExists = false,
                CheckPathExists = true,
                FileName = "Folder Selection"
            })
            {
                if (ofile.ShowDialog() == DialogResult.OK)
                {
                    SavepathTB.Text = Path.GetDirectoryName(ofile.FileName);
                }
            }
        }

        private void RemoveAllBtn_Click(object sender, EventArgs e)
        {
            QueueGrid.Rows.Clear();
        }

        private void RemoveSelectedBtn_Click(object sender, EventArgs e)
        {
            if (QueueGrid.SelectedRows.Count > 0)
            {
                QueueGrid.Rows.RemoveAt(QueueGrid.SelectedRows[0].Index);
            }
        }

        private void DisableAllControls(Control con)
        {
            foreach (Control c in con.Controls)
            {
                DisableAllControls(c);
            }
            con.Enabled = false;
        }

        private void HelpBtn_Click(object sender, EventArgs e)
        {
            Process.Start("https://github.com/shadoshen/Advanced-Kea#how-to-use");
        }

        private void SaveAsOption_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isMultipleImages = SaveAsOption.Text == "multiple images";
            ChapterFoldersCB.Enabled = isMultipleImages;
            ChapterFoldersCB.Checked = isMultipleImages;
        }

        private void EnableAllControls(Control con)
        {
            foreach (Control c in con.Controls)
            {
                EnableAllControls(c);
            }
            con.Enabled = true;
        }

        private void EnableControls(Control con)
        {
            if (con != null)
            {
                con.Enabled = true;
                EnableControls(con.Parent);
            }
        }
        #endregion

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
            {
                URLTextbox.Text = Clipboard.GetText();
            }
        }
    }
}
