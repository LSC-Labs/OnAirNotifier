namespace OnAirNotifier
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            statusStrip1 = new StatusStrip();
            labelStatus = new ToolStripStatusLabel();
            menuMainStrip = new MenuStrip();
            optionsToolStripMenuItem = new ToolStripMenuItem();
            settingsToolStripMenuItem = new ToolStripMenuItem();
            openDeviceSettingsToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            labelOnAir = new Label();
            statusStrip1.SuspendLayout();
            menuMainStrip.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { labelStatus });
            statusStrip1.Location = new Point(0, 161);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(424, 22);
            statusStrip1.TabIndex = 0;
            statusStrip1.Text = "statusStrip1";
            // 
            // labelStatus
            // 
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(409, 17);
            labelStatus.Spring = true;
            labelStatus.Text = "Ready...";
            labelStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // menuMainStrip
            // 
            menuMainStrip.Items.AddRange(new ToolStripItem[] { optionsToolStripMenuItem, helpToolStripMenuItem });
            menuMainStrip.Location = new Point(0, 0);
            menuMainStrip.Name = "menuMainStrip";
            menuMainStrip.Size = new Size(424, 24);
            menuMainStrip.TabIndex = 1;
            menuMainStrip.Text = "menuMainStrip";
            // 
            // optionsToolStripMenuItem
            // 
            optionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { settingsToolStripMenuItem, openDeviceSettingsToolStripMenuItem });
            optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            optionsToolStripMenuItem.Size = new Size(61, 20);
            optionsToolStripMenuItem.Text = "Options";
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new Size(229, 22);
            settingsToolStripMenuItem.Text = "Settings";
            settingsToolStripMenuItem.ToolTipText = "Settings for OnAir Notifier (local)";
            settingsToolStripMenuItem.Click += settingsToolStripMenuItem_Click;
            // 
            // openDeviceSettingsToolStripMenuItem
            // 
            openDeviceSettingsToolStripMenuItem.Name = "openDeviceSettingsToolStripMenuItem";
            openDeviceSettingsToolStripMenuItem.Size = new Size(229, 22);
            openDeviceSettingsToolStripMenuItem.Text = "Open Device Admin Interface";
            openDeviceSettingsToolStripMenuItem.ToolTipText = "Starts a Web Browser to the admin interface of OnAir Device";
            openDeviceSettingsToolStripMenuItem.Click += openDeviceSettingsToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(107, 22);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // labelOnAir
            // 
            labelOnAir.BackColor = Color.Red;
            labelOnAir.Dock = DockStyle.Fill;
            labelOnAir.Font = new Font("Segoe UI", 72F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelOnAir.ForeColor = Color.White;
            labelOnAir.Location = new Point(0, 24);
            labelOnAir.Name = "labelOnAir";
            labelOnAir.Size = new Size(424, 137);
            labelOnAir.TabIndex = 2;
            labelOnAir.Text = "ON AIR";
            labelOnAir.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 183);
            Controls.Add(labelOnAir);
            Controls.Add(statusStrip1);
            Controls.Add(menuMainStrip);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuMainStrip;
            Name = "MainForm";
            Text = "On Air Notifier";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            menuMainStrip.ResumeLayout(false);
            menuMainStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private ToolStripStatusLabel labelStatus;
        private MenuStrip menuMainStrip;
        private ToolStripMenuItem optionsToolStripMenuItem;
        private Label labelOnAir;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem openDeviceSettingsToolStripMenuItem;
    }
}
