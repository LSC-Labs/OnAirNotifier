using OnAirNotifier.Data;
using PLibNet.Application;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnAirNotifier.Forms
{
    public partial class FormSettings : Form
    {
        private bool _extendedUrls = false;
        private string _onSuffix = "/on";
        private string _offSuffix = "/off";

        public FormSettings()
        {
            InitializeComponent();
            InitializeData();
        }

        void InitializeData()
        {
            LightStateUrl       = Data.Settings.OnAirLightUrl;
            AlwaysOnTop         = Data.Settings.AlwaysOnTop;
            MinimizeToTray      = Data.Settings.MinimizeToTray;
            AutoStartWithLogon  = Data.Settings.AutoStart;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // New Settings for all application versions...
            Settings.OnAirLightUrl = this.LightStateUrl;
            Settings.AutoStart = this.AutoStartWithLogon;
            Settings.AlwaysOnTop = this.AlwaysOnTop;
            Settings.MinimizeToTray = this.MinimizeToTray;
            DialogResult = DialogResult.OK;
            /*
            Properties.Settings.Default.LampStateUrl = this.LightStateUrl;
            Properties.Settings.Default.AlwaysOnTop = this.AlwaysOnTop;
            Properties.Settings.Default.MinimizeToTray = this.MinimizeToTray;
            Properties.Settings.Default.AutoStart = this.AutoStartWithLogon;
            Properties.Settings.Default.Save();
            */
        }

        #region Form Properties
        public string LightStateUrl
        {
            get { return this.tbLampState.Text; }
            set { this.tbLampState.Text = value; }
        }
        public bool AlwaysOnTop
        {
            get { return this.cbAlwysOnTop.Checked; }
            set { this.cbAlwysOnTop.Checked = value; }
        }
        public bool MinimizeToTray
        {
            get { return this.cbMinimizeToTray.Checked; }
            set { this.cbMinimizeToTray.Checked = value; }
        }
        public bool AutoStartWithLogon
        {
            get { return this.cbAutostart.Checked; }
            set { this.cbAutostart.Checked = value; }
        }

        #endregion
    }
}
