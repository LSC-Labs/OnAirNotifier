using System.ComponentModel;
using OnAirNotifier.Controls;
using OnAirNotifier.Data;
using PLibNet.Application;
using Strings = OnAirNotifier.Properties.Strings;

namespace OnAirNotifier.Forms
{
    public partial class FormSettings : Form
    {
        /// <summary>
        /// Entry of the language list ("" = system default)
        /// </summary>
        private sealed class LanguageItem
        {
            public LanguageItem(string strCode, string strDisplayName)
            {
                Code = strCode;
                DisplayName = strDisplayName;
            }
            public string Code { get; }
            public string DisplayName { get; }
            public override string ToString() => DisplayName;
        }

        // Download page of a new version found by "Check now"
        private string? m_strUpdateUrl;

        public FormSettings()
        {
            InitializeComponent();
            applyTexts();
            InitializeData();
        }

        void applyTexts()
        {
            Text = Strings.Settings_Title;
            groupBoxOnAirLight.Text = Strings.Settings_GroupLight;
            labelAddress.Text = Strings.Settings_Address;
            groupBoxWindow.Text = Strings.Settings_GroupWindow;
            cbAlwysOnTop.Text = Strings.Settings_AlwaysOnTop;
            cbMinimizeToTray.Text = Strings.Settings_MinimizeToTray;
            cbAutostart.Text = Strings.Settings_Autostart;
            groupBoxLanguage.Text = Strings.Settings_GroupLanguage;
            groupBoxUpdates.Text = Strings.Settings_GroupUpdates;
            cbCheckForUpdates.Text = Strings.Settings_CheckOnStartup;
            btnCheckNow.Text = Strings.Settings_CheckNow;
            labelInstalledVersion.Text = string.Format(Strings.Settings_InstalledVersion, CUpdateChecker.format(CUpdateChecker.InstalledVersion));
            btnOK.Text = Strings.Button_OK;
            btnEscape.Text = Strings.Button_Cancel;
            linkUpdateResult.Text = "";

            // ClickOnce installations are updated by ClickOnce itself
            if (CUpdateChecker.IsClickOnceDeployment)
            {
                cbCheckForUpdates.Enabled = false;
                btnCheckNow.Enabled = false;
                showUpdateResult(Strings.Update_ManagedByClickOnce, false);
            }
        }

        void InitializeData()
        {
            LightStateUrl       = Data.Settings.OnAirLightUrl;
            AlwaysOnTop         = Data.Settings.AlwaysOnTop;
            MinimizeToTray      = Data.Settings.MinimizeToTray;
            AutoStartWithLogon  = Data.Settings.AutoStart;
            CheckForUpdates     = Data.Settings.CheckForUpdates;

            // Language list: system default first, then the languages by their native name
            cbLanguage.Items.Clear();
            cbLanguage.Items.Add(new LanguageItem("", string.Format(Strings.Settings_LanguageSystem,
                                                  Localization.getNativeName(Localization.getSystemLanguage()))));
            foreach (string strCode in Localization.SupportedLanguages
                                         .OrderBy(strCode => Localization.getNativeName(strCode), StringComparer.CurrentCultureIgnoreCase))
            {
                cbLanguage.Items.Add(new LanguageItem(strCode, Localization.getNativeName(strCode)));
            }
            Language = Data.Settings.Language;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // New Settings for all application versions...
            Data.Settings.OnAirLightUrl = this.LightStateUrl;
            Data.Settings.AutoStart = this.AutoStartWithLogon;
            Data.Settings.AlwaysOnTop = this.AlwaysOnTop;
            Data.Settings.MinimizeToTray = this.MinimizeToTray;
            Data.Settings.CheckForUpdates = this.CheckForUpdates;
            Data.Settings.Language = this.Language;
            DialogResult = DialogResult.OK;
        }

        /// <summary>
        /// "Check now": ask GitHub for the latest release and show the result
        /// </summary>
        private async void btnCheckNow_Click(object? sender, EventArgs e)
        {
            btnCheckNow.Enabled = false;
            m_strUpdateUrl = null;
            showUpdateResult(Strings.Update_Checking, false);
            try
            {
                CUpdateCheckResult oResult = await CUpdateChecker.checkAsync();
                if (IsDisposed) return;
                if (oResult.IsUpdateAvailable)
                {
                    m_strUpdateUrl = oResult.DownloadUrl;
                    showUpdateResult(string.Format(Strings.Update_Available, CUpdateChecker.format(oResult.Latest)), true);
                }
                else
                {
                    showUpdateResult(Strings.Update_UpToDate, false);
                }
            }
            catch (Exception ex)
            {
                Appl.Log.logException(ex, "Checking for a new version");
                if (!IsDisposed) showUpdateResult(string.Format(Strings.Update_Failed, ex.Message), false);
            }
            finally
            {
                if (!IsDisposed) btnCheckNow.Enabled = true;
            }
        }

        private void showUpdateResult(string strText, bool bIsLink)
        {
            linkUpdateResult.Text = strText;
            linkUpdateResult.LinkArea = bIsLink ? new LinkArea(0, strText.Length) : new LinkArea(0, 0);
        }

        private void linkUpdateResult_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            if (m_strUpdateUrl == null) return;
            try
            {
                CUpdateChecker.openInBrowser(m_strUpdateUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message);
            }
        }

        #region Form Properties
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LightStateUrl
        {
            get { return this.tbLampState.Text; }
            set { this.tbLampState.Text = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AlwaysOnTop
        {
            get { return this.cbAlwysOnTop.Checked; }
            set { this.cbAlwysOnTop.Checked = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool MinimizeToTray
        {
            get { return this.cbMinimizeToTray.Checked; }
            set { this.cbMinimizeToTray.Checked = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AutoStartWithLogon
        {
            get { return this.cbAutostart.Checked; }
            set { this.cbAutostart.Checked = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CheckForUpdates
        {
            get { return this.cbCheckForUpdates.Checked; }
            set { this.cbCheckForUpdates.Checked = value; }
        }

        /// <summary>
        /// Selected UI language ("" = system default)
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Language
        {
            get { return (cbLanguage.SelectedItem as LanguageItem)?.Code ?? ""; }
            set
            {
                cbLanguage.SelectedIndex = 0;
                for (int i = 0; i < cbLanguage.Items.Count; i++)
                {
                    if (cbLanguage.Items[i] is LanguageItem oItem && oItem.Code == (value ?? ""))
                    {
                        cbLanguage.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        #endregion
    }
}
