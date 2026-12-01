namespace OnAirNotifier.Forms
{
    partial class FormSettings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSettings));
            groupBoxWindow = new GroupBox();
            cbAutostart = new CheckBox();
            cbMinimizeToTray = new CheckBox();
            cbAlwysOnTop = new CheckBox();
            groupBoxOnAirLight = new GroupBox();
            tbLampState = new TextBox();
            labelAddress = new Label();
            groupBoxLanguage = new GroupBox();
            cbLanguage = new ComboBox();
            groupBoxUpdates = new GroupBox();
            cbCheckForUpdates = new CheckBox();
            labelInstalledVersion = new Label();
            btnCheckNow = new Button();
            linkUpdateResult = new LinkLabel();
            btnEscape = new Button();
            btnOK = new Button();
            groupBoxWindow.SuspendLayout();
            groupBoxOnAirLight.SuspendLayout();
            groupBoxLanguage.SuspendLayout();
            groupBoxUpdates.SuspendLayout();
            SuspendLayout();
            //
            // groupBoxWindow
            //
            groupBoxWindow.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxWindow.Controls.Add(cbAutostart);
            groupBoxWindow.Controls.Add(cbMinimizeToTray);
            groupBoxWindow.Controls.Add(cbAlwysOnTop);
            groupBoxWindow.Location = new Point(12, 103);
            groupBoxWindow.Name = "groupBoxWindow";
            groupBoxWindow.Size = new Size(387, 107);
            groupBoxWindow.TabIndex = 1;
            groupBoxWindow.TabStop = false;
            groupBoxWindow.Text = "Window";
            //
            // cbAutostart
            //
            cbAutostart.AutoSize = true;
            cbAutostart.Location = new Point(9, 72);
            cbAutostart.Name = "cbAutostart";
            cbAutostart.Size = new Size(153, 19);
            cbAutostart.TabIndex = 4;
            cbAutostart.Text = "Start with Windows";
            cbAutostart.UseVisualStyleBackColor = true;
            //
            // cbMinimizeToTray
            //
            cbMinimizeToTray.AutoSize = true;
            cbMinimizeToTray.Location = new Point(9, 47);
            cbMinimizeToTray.Name = "cbMinimizeToTray";
            cbMinimizeToTray.Size = new Size(156, 19);
            cbMinimizeToTray.TabIndex = 3;
            cbMinimizeToTray.Text = "Minimize to system tray";
            cbMinimizeToTray.UseVisualStyleBackColor = true;
            //
            // cbAlwysOnTop
            //
            cbAlwysOnTop.AutoSize = true;
            cbAlwysOnTop.Location = new Point(9, 22);
            cbAlwysOnTop.Name = "cbAlwysOnTop";
            cbAlwysOnTop.Size = new Size(101, 19);
            cbAlwysOnTop.TabIndex = 2;
            cbAlwysOnTop.Text = "Always on top";
            cbAlwysOnTop.UseVisualStyleBackColor = true;
            //
            // groupBoxOnAirLight
            //
            groupBoxOnAirLight.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxOnAirLight.Controls.Add(tbLampState);
            groupBoxOnAirLight.Controls.Add(labelAddress);
            groupBoxOnAirLight.Location = new Point(11, 13);
            groupBoxOnAirLight.Name = "groupBoxOnAirLight";
            groupBoxOnAirLight.Size = new Size(387, 84);
            groupBoxOnAirLight.TabIndex = 0;
            groupBoxOnAirLight.TabStop = false;
            groupBoxOnAirLight.Text = "OnAir Light";
            //
            // tbLampState
            //
            tbLampState.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbLampState.Location = new Point(97, 29);
            tbLampState.Name = "tbLampState";
            tbLampState.Size = new Size(284, 23);
            tbLampState.TabIndex = 3;
            //
            // labelAddress
            //
            labelAddress.AutoSize = true;
            labelAddress.Location = new Point(10, 32);
            labelAddress.Name = "labelAddress";
            labelAddress.Size = new Size(81, 15);
            labelAddress.TabIndex = 0;
            labelAddress.Text = "Address (URL)";
            //
            // groupBoxLanguage
            //
            groupBoxLanguage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxLanguage.Controls.Add(cbLanguage);
            groupBoxLanguage.Location = new Point(12, 216);
            groupBoxLanguage.Name = "groupBoxLanguage";
            groupBoxLanguage.Size = new Size(387, 56);
            groupBoxLanguage.TabIndex = 2;
            groupBoxLanguage.TabStop = false;
            groupBoxLanguage.Text = "Language";
            //
            // cbLanguage
            //
            cbLanguage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLanguage.FormattingEnabled = true;
            cbLanguage.Location = new Point(9, 22);
            cbLanguage.Name = "cbLanguage";
            cbLanguage.Size = new Size(372, 23);
            cbLanguage.TabIndex = 0;
            //
            // groupBoxUpdates
            //
            groupBoxUpdates.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxUpdates.Controls.Add(cbCheckForUpdates);
            groupBoxUpdates.Controls.Add(labelInstalledVersion);
            groupBoxUpdates.Controls.Add(btnCheckNow);
            groupBoxUpdates.Controls.Add(linkUpdateResult);
            groupBoxUpdates.Location = new Point(12, 278);
            groupBoxUpdates.Name = "groupBoxUpdates";
            groupBoxUpdates.Size = new Size(387, 128);
            groupBoxUpdates.TabIndex = 3;
            groupBoxUpdates.TabStop = false;
            groupBoxUpdates.Text = "Updates";
            //
            // cbCheckForUpdates
            //
            cbCheckForUpdates.AutoSize = true;
            cbCheckForUpdates.Location = new Point(9, 22);
            cbCheckForUpdates.Name = "cbCheckForUpdates";
            cbCheckForUpdates.Size = new Size(214, 19);
            cbCheckForUpdates.TabIndex = 0;
            cbCheckForUpdates.Text = "Check for new versions on startup";
            cbCheckForUpdates.UseVisualStyleBackColor = true;
            //
            // labelInstalledVersion
            //
            labelInstalledVersion.AutoSize = true;
            labelInstalledVersion.Location = new Point(9, 49);
            labelInstalledVersion.Name = "labelInstalledVersion";
            labelInstalledVersion.Size = new Size(98, 15);
            labelInstalledVersion.TabIndex = 1;
            labelInstalledVersion.Text = "Installed version:";
            //
            // btnCheckNow
            //
            btnCheckNow.Location = new Point(9, 70);
            btnCheckNow.Name = "btnCheckNow";
            btnCheckNow.Size = new Size(150, 25);
            btnCheckNow.TabIndex = 2;
            btnCheckNow.Text = "Check now";
            btnCheckNow.UseVisualStyleBackColor = true;
            btnCheckNow.Click += btnCheckNow_Click;
            //
            // linkUpdateResult
            //
            linkUpdateResult.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            linkUpdateResult.AutoEllipsis = true;
            linkUpdateResult.Location = new Point(9, 102);
            linkUpdateResult.Name = "linkUpdateResult";
            linkUpdateResult.Size = new Size(372, 18);
            linkUpdateResult.TabIndex = 3;
            linkUpdateResult.LinkClicked += linkUpdateResult_LinkClicked;
            //
            // btnEscape
            //
            btnEscape.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEscape.DialogResult = DialogResult.Cancel;
            btnEscape.Location = new Point(320, 414);
            btnEscape.Name = "btnEscape";
            btnEscape.Size = new Size(79, 25);
            btnEscape.TabIndex = 5;
            btnEscape.Text = "Cancel";
            btnEscape.UseVisualStyleBackColor = true;
            //
            // btnOK
            //
            btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOK.Location = new Point(235, 414);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(79, 25);
            btnOK.TabIndex = 4;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            //
            // FormSettings
            //
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnEscape;
            ClientSize = new Size(409, 451);
            Controls.Add(btnEscape);
            Controls.Add(btnOK);
            Controls.Add(groupBoxUpdates);
            Controls.Add(groupBoxLanguage);
            Controls.Add(groupBoxWindow);
            Controls.Add(groupBoxOnAirLight);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSettings";
            StartPosition = FormStartPosition.CenterParent;
            Text = "On Air Notifier - Settings";
            groupBoxWindow.ResumeLayout(false);
            groupBoxWindow.PerformLayout();
            groupBoxOnAirLight.ResumeLayout(false);
            groupBoxOnAirLight.PerformLayout();
            groupBoxLanguage.ResumeLayout(false);
            groupBoxUpdates.ResumeLayout(false);
            groupBoxUpdates.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxWindow;
        private GroupBox groupBoxOnAirLight;
        private CheckBox cbMinimizeToTray;
        private CheckBox cbAlwysOnTop;
        private TextBox tbLampState;
        private Label labelAddress;
        private Button btnEscape;
        private Button btnOK;
        private CheckBox cbAutostart;
        private GroupBox groupBoxLanguage;
        private ComboBox cbLanguage;
        private GroupBox groupBoxUpdates;
        private CheckBox cbCheckForUpdates;
        private Label labelInstalledVersion;
        private Button btnCheckNow;
        private LinkLabel linkUpdateResult;
    }
}
