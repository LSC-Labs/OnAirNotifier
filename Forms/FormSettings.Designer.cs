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
            btnEscape = new Button();
            btnOK = new Button();
            groupBoxWindow.SuspendLayout();
            groupBoxOnAirLight.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxWindow
            // 
            groupBoxWindow.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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
            cbAutostart.Text = "Autostart with Windows";
            cbAutostart.UseVisualStyleBackColor = true;
            // 
            // cbMinimizeToTray
            // 
            cbMinimizeToTray.AutoSize = true;
            cbMinimizeToTray.Location = new Point(9, 47);
            cbMinimizeToTray.Name = "cbMinimizeToTray";
            cbMinimizeToTray.Size = new Size(156, 19);
            cbMinimizeToTray.TabIndex = 3;
            cbMinimizeToTray.Text = "Minimize to System-Tray";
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
            groupBoxOnAirLight.Text = "On Air Light";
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
            // btnEscape
            // 
            btnEscape.Location = new Point(320, 216);
            btnEscape.Name = "btnEscape";
            btnEscape.DialogResult = DialogResult.Cancel;
            btnEscape.Size = new Size(75, 23);
            btnEscape.TabIndex = 5;
            btnEscape.Text = "Abbrechen";
            btnEscape.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(239, 216);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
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
            ClientSize = new Size(409, 251);
            Controls.Add(btnEscape);
            Controls.Add(btnOK);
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
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxWindow;
        private GroupBox groupBoxOnAirLight;
        private CheckBox cbMinimizeToTray;
        private CheckBox cbAlwysOnTop;
        private Button btnEditUrls;
        private TextBox tbLightOff;
        private TextBox tbLightOn;
        private TextBox tbLampState;
        private Label labelLightOff;
        private Label labelLightOn;
        private Label labelAddress;
        private Button btnEscape;
        private Button btnOK;
        private CheckBox cbAutostart;
    }
}