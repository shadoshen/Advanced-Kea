using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Kea.CommonFiles;

namespace Kea
{
    public partial class SettingsForm : Form
    {
        // Win32 DLL import for borderless moving
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public const int WmNclButtonDown = 0xA1;
        public const int HtCaption = 0x2;

        // Allows the Main form to know if the checkbox is checked.
        public bool SaveMainSettingsEnabled => ChkSaveMainSettings.Checked;

        public SettingsForm()
        {
            InitializeComponent();
            LoadCurrentSettings();
        }

        private void LoadCurrentSettings()
        {
            TxtFirefox.Text = Globals.FirefoxUserAgent;
            TxtChrome.Text = Globals.ChromeUserAgent;
            RbFirefox.Checked = Globals.UseFirefox;
            RbChrome.Checked = !Globals.UseFirefox;
            ChkSaveMainSettings.Checked = Globals.SaveMainSettings;
        }

        private void HandleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WmNclButtonDown, HtCaption, 0);
            }
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            Globals.FirefoxUserAgent = TxtFirefox.Text.Trim();
            Globals.ChromeUserAgent = TxtChrome.Text.Trim();
            Globals.UseFirefox = RbFirefox.Checked;
            Globals.SaveMainSettings = ChkSaveMainSettings.Checked;

            Globals.SaveSettings();

            LblStatus.ForeColor = Color.FromArgb(33, 89, 64);
            LblStatus.Text = "Settings saved !";

            await Task.Delay(1500);
            this.DialogResult = DialogResult.OK;
            Close();
        }

        private async void BtnUpdateGitHub_Click(object sender, EventArgs e)
        {
            BtnUpdateGitHub.Enabled = false;
            LblGlobeIcon.Enabled = false;
            BtnUpdateGitHub.Text = "Search...";

            LblStatus.ForeColor = Color.FromArgb(33, 89, 64);
            LblStatus.Text = "Connect to GitHub...";

            bool updated = await Globals.UpdateFromGitHubAsync();

            if (updated)
            {
                LoadCurrentSettings();
                LblStatus.ForeColor = Color.FromArgb(33, 89, 64);
                LblStatus.Text = "User-Agents updated!";
            }
            else
            {
                LblStatus.ForeColor = Color.FromArgb(255, 100, 100);
                LblStatus.Text = "Update failed.";
            }

            BtnUpdateGitHub.Text = "GitHub Update!";
            BtnUpdateGitHub.Enabled = true;
            LblGlobeIcon.Enabled = true;
        }

        private void ExitBtn_MouseEnter(object sender, EventArgs e)
        {
            ExitBtn.BackColor = Color.FromArgb(255, 20, 70, 34);
        }

        private void ExitBtn_MouseLeave(object sender, EventArgs e)
        {
            ExitBtn.BackColor = Color.FromArgb(255, 0, 30, 14);
        }
    }
}
