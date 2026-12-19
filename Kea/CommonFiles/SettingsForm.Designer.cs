using System.Drawing;

namespace Kea
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.HandleBar = new System.Windows.Forms.Panel();
            this.TitleLabel = new System.Windows.Forms.Label();
            this.ExitBtn = new System.Windows.Forms.PictureBox();
            this.GbUserAgent = new System.Windows.Forms.GroupBox();
            this.RbFirefox = new System.Windows.Forms.RadioButton();
            this.LblFirefox = new System.Windows.Forms.Label();
            this.TxtFirefox = new System.Windows.Forms.TextBox();
            this.RbChrome = new System.Windows.Forms.RadioButton();
            this.LblChrome = new System.Windows.Forms.Label();
            this.TxtChrome = new System.Windows.Forms.TextBox();
            this.BtnUpdateGitHub = new System.Windows.Forms.Button();
            this.LblGlobeIcon = new System.Windows.Forms.Label();
            this.LblStatus = new System.Windows.Forms.Label();
            this.BtnSave = new System.Windows.Forms.Button();
            this.BtnCancel = new System.Windows.Forms.Button();
            this.GbGeneralSettings = new System.Windows.Forms.GroupBox();
            this.ChkSaveMainSettings = new System.Windows.Forms.CheckBox();
            this.HandleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ExitBtn)).BeginInit();
            this.GbUserAgent.SuspendLayout();
            this.BtnUpdateGitHub.SuspendLayout();
            this.GbGeneralSettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // HandleBar
            // 
            this.HandleBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(30)))), ((int)(((byte)(14)))));
            this.HandleBar.Controls.Add(this.TitleLabel);
            this.HandleBar.Controls.Add(this.ExitBtn);
            this.HandleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.HandleBar.Location = new System.Drawing.Point(0, 0);
            this.HandleBar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.HandleBar.Name = "HandleBar";
            this.HandleBar.Size = new System.Drawing.Size(975, 54);
            this.HandleBar.TabIndex = 0;
            this.HandleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.HandleBar_MouseDown);
            // 
            // TitleLabel
            // 
            this.TitleLabel.AutoSize = true;
            this.TitleLabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TitleLabel.ForeColor = System.Drawing.Color.White;
            this.TitleLabel.Location = new System.Drawing.Point(15, 12);
            this.TitleLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.Size = new System.Drawing.Size(245, 28);
            this.TitleLabel.TabIndex = 0;
            this.TitleLabel.Text = "Advanced-Kea - Settings";
            this.TitleLabel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.HandleBar_MouseDown);
            // 
            // ExitBtn
            // 
            this.ExitBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(30)))), ((int)(((byte)(14)))));
            this.ExitBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ExitBtn.Dock = System.Windows.Forms.DockStyle.Right;
            this.ExitBtn.Image = ((System.Drawing.Image)(resources.GetObject("ExitBtn.Image")));
            this.ExitBtn.Location = new System.Drawing.Point(923, 0);
            this.ExitBtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ExitBtn.Name = "ExitBtn";
            this.ExitBtn.Size = new System.Drawing.Size(52, 54);
            this.ExitBtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ExitBtn.TabIndex = 1;
            this.ExitBtn.TabStop = false;
            this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            this.ExitBtn.MouseEnter += new System.EventHandler(this.ExitBtn_MouseEnter);
            this.ExitBtn.MouseLeave += new System.EventHandler(this.ExitBtn_MouseLeave);
            // 
            // GbUserAgent
            // 
            this.GbUserAgent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(193)))), ((int)(((byte)(185)))));
            this.GbUserAgent.Controls.Add(this.RbFirefox);
            this.GbUserAgent.Controls.Add(this.LblFirefox);
            this.GbUserAgent.Controls.Add(this.TxtFirefox);
            this.GbUserAgent.Controls.Add(this.RbChrome);
            this.GbUserAgent.Controls.Add(this.LblChrome);
            this.GbUserAgent.Controls.Add(this.TxtChrome);
            this.GbUserAgent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.GbUserAgent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(40)))), ((int)(((byte)(36)))));
            this.GbUserAgent.Location = new System.Drawing.Point(30, 77);
            this.GbUserAgent.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.GbUserAgent.Name = "GbUserAgent";
            this.GbUserAgent.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.GbUserAgent.Size = new System.Drawing.Size(915, 318);
            this.GbUserAgent.TabIndex = 1;
            this.GbUserAgent.TabStop = false;
            this.GbUserAgent.Text = "User-Agent Spoofing Setting";
            // 
            // RbFirefox
            // 
            this.RbFirefox.AutoSize = true;
            this.RbFirefox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F);
            this.RbFirefox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(40)))), ((int)(((byte)(36)))));
            this.RbFirefox.Location = new System.Drawing.Point(30, 46);
            this.RbFirefox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RbFirefox.Name = "RbFirefox";
            this.RbFirefox.Size = new System.Drawing.Size(273, 29);
            this.RbFirefox.TabIndex = 0;
            this.RbFirefox.TabStop = true;
            this.RbFirefox.Text = "Use the Firefox User-Agent";
            this.RbFirefox.UseVisualStyleBackColor = true;
            // 
            // LblFirefox
            // 
            this.LblFirefox.AutoSize = true;
            this.LblFirefox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F);
            this.LblFirefox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(40)))), ((int)(((byte)(36)))));
            this.LblFirefox.Location = new System.Drawing.Point(30, 85);
            this.LblFirefox.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblFirefox.Name = "LblFirefox";
            this.LblFirefox.Size = new System.Drawing.Size(129, 25);
            this.LblFirefox.TabIndex = 1;
            this.LblFirefox.Text = "Firefox string:";
            // 
            // TxtFirefox
            // 
            this.TxtFirefox.BackColor = System.Drawing.SystemColors.Control;
            this.TxtFirefox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtFirefox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F);
            this.TxtFirefox.ForeColor = System.Drawing.SystemColors.WindowText;
            this.TxtFirefox.Location = new System.Drawing.Point(30, 115);
            this.TxtFirefox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TxtFirefox.Name = "TxtFirefox";
            this.TxtFirefox.Size = new System.Drawing.Size(854, 30);
            this.TxtFirefox.TabIndex = 2;
            // 
            // RbChrome
            // 
            this.RbChrome.AutoSize = true;
            this.RbChrome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F);
            this.RbChrome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(40)))), ((int)(((byte)(36)))));
            this.RbChrome.Location = new System.Drawing.Point(30, 177);
            this.RbChrome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.RbChrome.Name = "RbChrome";
            this.RbChrome.Size = new System.Drawing.Size(284, 29);
            this.RbChrome.TabIndex = 3;
            this.RbChrome.TabStop = true;
            this.RbChrome.Text = "Use the Chrome User-Agent";
            this.RbChrome.UseVisualStyleBackColor = true;
            // 
            // LblChrome
            // 
            this.LblChrome.AutoSize = true;
            this.LblChrome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F);
            this.LblChrome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(40)))), ((int)(((byte)(36)))));
            this.LblChrome.Location = new System.Drawing.Point(30, 215);
            this.LblChrome.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblChrome.Name = "LblChrome";
            this.LblChrome.Size = new System.Drawing.Size(140, 25);
            this.LblChrome.TabIndex = 4;
            this.LblChrome.Text = "Chrome string:";
            // 
            // TxtChrome
            // 
            this.TxtChrome.BackColor = System.Drawing.SystemColors.Control;
            this.TxtChrome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtChrome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F);
            this.TxtChrome.ForeColor = System.Drawing.SystemColors.WindowText;
            this.TxtChrome.Location = new System.Drawing.Point(30, 246);
            this.TxtChrome.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.TxtChrome.Name = "TxtChrome";
            this.TxtChrome.Size = new System.Drawing.Size(854, 30);
            this.TxtChrome.TabIndex = 5;
            // 
            // BtnUpdateGitHub
            // 
            this.BtnUpdateGitHub.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(165)))), ((int)(((byte)(157)))));
            this.BtnUpdateGitHub.Controls.Add(this.LblGlobeIcon);
            this.BtnUpdateGitHub.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(100)))), ((int)(((byte)(50)))));
            this.BtnUpdateGitHub.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnUpdateGitHub.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.BtnUpdateGitHub.ForeColor = System.Drawing.Color.White;
            this.BtnUpdateGitHub.Location = new System.Drawing.Point(30, 516);
            this.BtnUpdateGitHub.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnUpdateGitHub.Name = "BtnUpdateGitHub";
            this.BtnUpdateGitHub.Padding = new System.Windows.Forms.Padding(0, 0, 35, 0);
            this.BtnUpdateGitHub.Size = new System.Drawing.Size(270, 62);
            this.BtnUpdateGitHub.TabIndex = 2;
            this.BtnUpdateGitHub.Text = "GitHub Update!";
            this.BtnUpdateGitHub.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.BtnUpdateGitHub.UseVisualStyleBackColor = false;
            this.BtnUpdateGitHub.Click += new System.EventHandler(this.BtnUpdateGitHub_Click);
            // 
            // LblGlobeIcon
            // 
            this.LblGlobeIcon.BackColor = System.Drawing.Color.Transparent;
            this.LblGlobeIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblGlobeIcon.ForeColor = System.Drawing.Color.White;
            this.LblGlobeIcon.Location = new System.Drawing.Point(20, 5);
            this.LblGlobeIcon.Name = "LblGlobeIcon";
            this.LblGlobeIcon.Size = new System.Drawing.Size(42, 42);
            this.LblGlobeIcon.TabIndex = 6;
            this.LblGlobeIcon.Text = "🌐";
            this.LblGlobeIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.LblGlobeIcon.Click += new System.EventHandler(this.BtnUpdateGitHub_Click);
            // 
            // LblStatus
            // 
            this.LblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblStatus.ForeColor = System.Drawing.Color.LightGray;
            this.LblStatus.Location = new System.Drawing.Point(307, 515);
            this.LblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblStatus.Name = "LblStatus";
            this.LblStatus.Size = new System.Drawing.Size(300, 62);
            this.LblStatus.TabIndex = 5;
            this.LblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BtnSave
            // 
            this.BtnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(165)))), ((int)(((byte)(157)))));
            this.BtnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(60)))));
            this.BtnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.BtnSave.ForeColor = System.Drawing.Color.White;
            this.BtnSave.Location = new System.Drawing.Point(615, 516);
            this.BtnSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnSave.Name = "BtnSave";
            this.BtnSave.Size = new System.Drawing.Size(165, 62);
            this.BtnSave.TabIndex = 3;
            this.BtnSave.Text = "Save";
            this.BtnSave.UseVisualStyleBackColor = false;
            this.BtnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // BtnCancel
            // 
            this.BtnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(138)))), ((int)(((byte)(130)))));
            this.BtnCancel.FlatAppearance.BorderSize = 0;
            this.BtnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.BtnCancel.ForeColor = System.Drawing.Color.White;
            this.BtnCancel.Location = new System.Drawing.Point(795, 516);
            this.BtnCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.BtnCancel.Name = "BtnCancel";
            this.BtnCancel.Size = new System.Drawing.Size(150, 62);
            this.BtnCancel.TabIndex = 4;
            this.BtnCancel.Text = "Cancel";
            this.BtnCancel.UseVisualStyleBackColor = false;
            this.BtnCancel.Click += new System.EventHandler(this.ExitBtn_Click);
            // 
            // GbGeneralSettings
            // 
            this.GbGeneralSettings.Controls.Add(this.ChkSaveMainSettings);
            this.GbGeneralSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.GbGeneralSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(40)))), ((int)(((byte)(36)))));
            this.GbGeneralSettings.Location = new System.Drawing.Point(30, 403);
            this.GbGeneralSettings.Name = "GbGeneralSettings";
            this.GbGeneralSettings.Size = new System.Drawing.Size(915, 94);
            this.GbGeneralSettings.TabIndex = 6;
            this.GbGeneralSettings.TabStop = false;
            this.GbGeneralSettings.Text = "Save General Settings";
            // 
            // ChkSaveMainSettings
            // 
            this.ChkSaveMainSettings.AutoSize = true;
            this.ChkSaveMainSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F);
            this.ChkSaveMainSettings.Location = new System.Drawing.Point(30, 43);
            this.ChkSaveMainSettings.Name = "ChkSaveMainSettings";
            this.ChkSaveMainSettings.Size = new System.Drawing.Size(407, 29);
            this.ChkSaveMainSettings.TabIndex = 0;
            this.ChkSaveMainSettings.Text = "Save the main settings (without the queue)";
            this.ChkSaveMainSettings.UseVisualStyleBackColor = true;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(193)))), ((int)(((byte)(185)))));
            this.ClientSize = new System.Drawing.Size(975, 604);
            this.Controls.Add(this.GbGeneralSettings);
            this.Controls.Add(this.LblStatus);
            this.Controls.Add(this.BtnCancel);
            this.Controls.Add(this.BtnSave);
            this.Controls.Add(this.BtnUpdateGitHub);
            this.Controls.Add(this.GbUserAgent);
            this.Controls.Add(this.HandleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "SettingsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SettingsForm";
            this.HandleBar.ResumeLayout(false);
            this.HandleBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ExitBtn)).EndInit();
            this.GbUserAgent.ResumeLayout(false);
            this.GbUserAgent.PerformLayout();
            this.BtnUpdateGitHub.ResumeLayout(false);
            this.GbGeneralSettings.ResumeLayout(false);
            this.GbGeneralSettings.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel HandleBar;
        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.PictureBox ExitBtn;
        private System.Windows.Forms.GroupBox GbUserAgent;
        private System.Windows.Forms.RadioButton RbFirefox;
        private System.Windows.Forms.Label LblFirefox;
        private System.Windows.Forms.TextBox TxtFirefox;
        private System.Windows.Forms.RadioButton RbChrome;
        private System.Windows.Forms.Label LblChrome;
        private System.Windows.Forms.TextBox TxtChrome;
        private System.Windows.Forms.Button BtnUpdateGitHub;
        private System.Windows.Forms.Label LblGlobeIcon;
        private System.Windows.Forms.Label LblStatus;
        private System.Windows.Forms.Button BtnSave;
        private System.Windows.Forms.Button BtnCancel;
        private System.Windows.Forms.GroupBox GbGeneralSettings;
        private System.Windows.Forms.CheckBox ChkSaveMainSettings;
    }
}
