using Microsoft.Win32;
using OnAirNotifier.Controls;
using OnAirNotifier.Data;
using OnAirNotifier.Forms;
using OnAirNotifier.Models;
using OnAirNotifier.Properties;
using PLibNet.Application;
using PLibNet.Event;
using System.Diagnostics;
using System.Windows.Forms;
using System.Net.Http;


namespace OnAirNotifier
{
   
    public partial class MainForm : Form
    {
        private readonly CMsgEventReceiver oMsgEventReceiver;

        private NotifyIcon? m_oTrayIcon;
        private readonly CWebCamWatcher m_oWebCamWatcher = new CWebCamWatcher();
        private readonly CMicrophoneWatcher m_oMicrophoneWatcher = new CMicrophoneWatcher();
        // Newer Windows builds no longer write the usage timestamps into the registry,
        // so cameras and microphones are also detected via Media Foundation / WASAPI.
        private readonly CCameraActivityMonitor m_oCameraMonitor = new CCameraActivityMonitor();
        private readonly CAudioCaptureMonitor m_oAudioCaptureMonitor = new CAudioCaptureMonitor();
        private bool m_bCameraMonitorRunning;
        private bool m_bAudioCaptureMonitorFailed;

        private System.Windows.Forms.Timer m_oStatusTimer = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer m_oUpdateTimer = new System.Windows.Forms.Timer();

        // Currently only one device...
        private readonly COnAirDevice oOnAirDevice;

        // Tray menu items (texts are set in applyTexts)
        private readonly ToolStripMenuItem m_oTrayShowItem = new ToolStripMenuItem();
        private readonly ToolStripMenuItem m_oTraySettingsItem = new ToolStripMenuItem();
        private readonly ToolStripMenuItem m_oTrayExitItem = new ToolStripMenuItem();

        // Download page of a new version (shown in the tray notification)
        private string? m_strUpdateUrl;

        public MainForm()
        {
            InitializeComponent();
            applyTexts();
            InitializeData();

            // Link into the message bus of the application
            oMsgEventReceiver = new CMsgEventReceiver(this);
            oMsgEventReceiver.addMessageReceiver(AppMessages.STATUS_UPDATE, funcUpdateStatus);
            Appl.MsgBus.addReceiver(oMsgEventReceiver);

            // Currently only one device is in place...
            oOnAirDevice = new COnAirDevice(Data.Settings.OnAirLightUrl);

            Shown += MainForm_Shown;
            Resize += MainForm_Resize;
        }
        /// <summary>
        /// Set all texts in the current UI language (also called after the language was changed)
        /// </summary>
        void applyTexts()
        {
            optionsToolStripMenuItem.Text = Strings.Menu_Options;
            settingsToolStripMenuItem.Text = Strings.Menu_Settings;
            settingsToolStripMenuItem.ToolTipText = Strings.Menu_SettingsTip;
            openDeviceSettingsToolStripMenuItem.Text = Strings.Menu_OpenDeviceAdmin;
            openDeviceSettingsToolStripMenuItem.ToolTipText = Strings.Menu_OpenDeviceAdminTip;
            helpToolStripMenuItem.Text = Strings.Menu_Help;
            aboutToolStripMenuItem.Text = Strings.Menu_About;
            labelStatus.Text = Strings.Status_Ready;

            m_oTrayShowItem.Text = Strings.Tray_Show;
            m_oTraySettingsItem.Text = Strings.Tray_Settings;
            m_oTrayExitItem.Text = Strings.Tray_Exit;
        }

        void InitializeData()
        {
            // Adjust autostart settings if needed...
            checkAutoStart();
        }

        /// <summary>
        /// Check the autostart settings.
        /// but only if it is a release version - otherwise do nothing !!!
        /// </summary>
        void checkAutoStart()
        {
#if !DEBUG
            bool bAutoStart = Data.Settings.AutoStart;
            string strProgPath = Application.ExecutablePath;
            // ClickOnce: start via the start menu shortcut (.appref-ms), so ClickOnce
            // checks for updates on logon - starting the .exe in the ClickOnce cache would bypass it
            if (bAutoStart && CClickOnce.IsNetworkDeployed)
            {
                string? strShortcut = CClickOnce.findStartMenuShortcut();
                if (strShortcut != null) strProgPath = strShortcut;
                else Appl.Log.logInfo("ClickOnce start menu shortcut not found - autostart uses {0}", strProgPath);
            }
            string strProgName = Appl.getProgName();
            using (RegistryKey? oKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
            {
                if (oKey != null)
                {
                    try
                    {
                        // Quote the path - it may contain spaces (e.g. user profile name)
                        if (bAutoStart) oKey.SetValue(strProgName, "\"" + strProgPath + "\"");
                        else oKey.DeleteValue(strProgName, false);
                    }
                    catch (Exception ex)
                    {
                        Appl.Log.logException(ex, "Updating autostart setting for {0}", strProgName);
                    }
                }

            }
#endif
        }


        /// <summary>
        /// Message Bus Info STATUS_UPDATE
        /// </summary>
        /// <param name="oSender"></param>
        /// <param name="oMsg"></param>
        /// <param name="nType"></param>
        void funcUpdateStatus(object? oSender, object? oMsg, int nType)
        {
            if (oMsg is DeviceStatus)
            {
                string strMessage = "";
                DeviceStatus oStatus = (DeviceStatus)oMsg;
                string strBatPower = oStatus.bat.available ? $" / {oStatus.bat.volt:F2}V" : "";
                strMessage = string.Format(Strings.Status_Device,
                                                   oStatus.wifi.hostname,
                                                   oStatus.onair.isCamOn ? Strings.State_On : Strings.State_Off,
                                                   oStatus.onair.isMicOn ? Strings.State_On : Strings.State_Off,
                                                   oStatus.wifi.rssi,
                                                   strBatPower);
                if (this.InvokeRequired)
                {
                    Invoke(new Action(() => { labelStatus.Text = strMessage; }));
                }
                else
                {
                    labelStatus.Text = strMessage;
                }
            }
        }

        #region Windows MainForm Message Events 

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Restore the last windows information - but only if it is still visible
            // on one of the screens (e.g. a second monitor may have been removed)
            Rectangle oLastBounds = new Rectangle(Properties.Settings.Default.WindowPosition, Properties.Settings.Default.WindowSize);
            if (Screen.AllScreens.Any(oScreen => oScreen.WorkingArea.IntersectsWith(oLastBounds)))
            {
                Location = oLastBounds.Location;
                Size = oLastBounds.Size;
            }

            TopMost = Data.Settings.AlwaysOnTop;
            if (Data.Settings.MinimizeToTray) this.WindowState = FormWindowState.Minimized;

            loadTrayIcon();

            startCameraMonitor();
            updateOnAirStatus();
            // If the registry watcher (WMI) is not available, the status timer still detects changes
            startWatcher(m_oWebCamWatcher, "webcam");
            startWatcher(m_oMicrophoneWatcher, "microphone");
            m_oStatusTimer.Tick += new EventHandler(OnStatusTimer);
            m_oStatusTimer.Interval = 1000;
            m_oStatusTimer.Start();
            m_oUpdateTimer.Tick += new EventHandler(OnUpdateTimer);
            m_oUpdateTimer.Interval = 1000 * 60 * 10;
            m_oUpdateTimer.Start();

            oOnAirDevice.requestStatus();
        }

        private void startCameraMonitor()
        {
            try
            {
                m_oCameraMonitor.ActivityChanged += updateOnAirStatus;
                m_oCameraMonitor.start();
                m_bCameraMonitorRunning = true;
            }
            catch (Exception ex)
            {
                Appl.Log.logException(ex, "Starting camera activity monitor - using registry detection only");
            }
        }

        private void startWatcher(CMediaNodeWatcher oWatcher, string strName)
        {
            try
            {
                oWatcher.startWatching(updateOnAirStatus);
            }
            catch (Exception ex)
            {
                Appl.Log.logException(ex, "Starting {0} watcher - falling back to polling", strName);
            }
        }

        /// <summary>
        /// Start minimized in the tray, if configured.
        /// Must be done after the form was shown, otherwise the form becomes visible again.
        /// </summary>
        private void MainForm_Shown(object? sender, EventArgs e)
        {
            if (Data.Settings.MinimizeToTray)
            {
                WindowState = FormWindowState.Minimized;
                Hide();
            }

            // ClickOnce installations are updated by ClickOnce itself - no own update check
            if (CUpdateChecker.IsClickOnceDeployment)
            {
                Appl.Log.logInfo("ClickOnce deployment - update check is done by ClickOnce");
            }
            else if (Data.Settings.CheckForUpdates)
            {
                _ = checkForUpdateOnStartupAsync();
            }
        }

        /// <summary>
        /// Check for a new released version and show a tray notification, if there is one.
        /// Errors (e.g. no internet connection) are only logged.
        /// </summary>
        private async Task checkForUpdateOnStartupAsync()
        {
            try
            {
                CUpdateCheckResult oResult = await CUpdateChecker.checkAsync();
                Appl.Log.logInfo("Update check: installed {0}, latest {1}", oResult.Installed, oResult.Latest);
                if (oResult.IsUpdateAvailable && m_oTrayIcon != null && !IsDisposed)
                {
                    m_strUpdateUrl = oResult.DownloadUrl;
                    m_oTrayIcon.ShowBalloonTip(15000,
                        Strings.Update_NotifyTitle,
                        string.Format(Strings.Update_NotifyText, CUpdateChecker.format(oResult.Latest), CUpdateChecker.format(oResult.Installed)),
                        ToolTipIcon.Info);
                }
            }
            catch (Exception ex)
            {
                Appl.Log.logException(ex, "Checking for a new version");
            }
        }

        /// <summary>
        /// Click on the "new version" notification: open the download page
        /// </summary>
        private void OnTrayBalloonTipClicked(object? sender, EventArgs e)
        {
            if (m_strUpdateUrl == null) return;
            try
            {
                CUpdateChecker.openInBrowser(m_strUpdateUrl);
            }
            catch (Exception ex)
            {
                Appl.Log.logException(ex, "Opening download page {0}", m_strUpdateUrl);
            }
        }

        /// <summary>
        /// Minimize to tray: hide the window (and the taskbar button) when it is minimized.
        /// The window can be restored via the tray icon.
        /// </summary>
        private void MainForm_Resize(object? sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized && Visible && Data.Settings.MinimizeToTray)
            {
                Hide();
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            m_oWebCamWatcher.Dispose();
            m_oMicrophoneWatcher.Dispose();
            m_oCameraMonitor.ActivityChanged -= updateOnAirStatus;
            m_oCameraMonitor.Dispose();
            m_oAudioCaptureMonitor.Dispose();
            m_oStatusTimer.Stop();
            m_oStatusTimer.Dispose();
            m_oUpdateTimer.Stop();
            m_oUpdateTimer.Dispose();
            // Switch this client off on the light, otherwise it stays "on air" until the device timeout
            oOnAirDevice.deregister();
            oOnAirDevice.Dispose();
            if (m_oTrayIcon != null)
            {
                m_oTrayIcon.Visible = false;
                m_oTrayIcon.ContextMenuStrip?.Dispose();
                m_oTrayIcon.Dispose();
                m_oTrayIcon = null;
            }

            // Save the Window Staties
            if (WindowState == FormWindowState.Normal)
            {
                Properties.Settings.Default.WindowPosition = Location;
                Properties.Settings.Default.WindowSize = Size;
            }
            Properties.Settings.Default.WindowState = (int)WindowState;
            Properties.Settings.Default.Save();
        }

        int nStatusRequestCounter = 0;
        bool bIsNormalIconActiv = false;

        // Last state sent to the OnAir device (null = nothing sent yet)
        bool? m_bLastSentCamInUse;
        bool? m_bLastSentMicInUse;

        private void OnStatusTimer(object? myObject, EventArgs myEventArgs)
        {
            // Every 10 seconds - ask the OnAirDevice...
            if (++nStatusRequestCounter >= 10)
            {
                oOnAirDevice.requestStatus();
                nStatusRequestCounter = 0;
            }
            bool bIsCamActiv = isLocalCameraInUse();
            bool bIsMicActiv = isLocalMicrophoneInUse();

            // Fallback if a registry change event was missed (or WMI is not available):
            // send the new state as soon as it differs from the last one sent.
            if (bIsCamActiv != m_bLastSentCamInUse || bIsMicActiv != m_bLastSentMicInUse)
            {
                updateOnAirStatus();
            }
            updateTrayIcon(bIsCamActiv, bIsMicActiv);
            if (bIsCamActiv || bIsMicActiv)
            {
                this.Icon = bIsNormalIconActiv ? Resources.CamOn_Inverted : Resources.CamOn;
                bIsNormalIconActiv = !bIsNormalIconActiv;
            }
            else
            {
                this.Icon = Resources.MainIcon;
            }
        }

        private void OnUpdateTimer(object? myObject, EventArgs myEventArgs)
        {
            updateOnAirStatus();
        }

        /// <summary>
        /// Make this Form visible on the main screen
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnShowForm(object? sender, EventArgs e)
        {
            if (!this.Visible)
            {
                this.Show();
            }
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            this.Activate();
        }

        /// <summary>
        /// Settings Dialog should be shown...
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnShowSettingsDialog(object? sender, EventArgs e)
        {
            var oSettingForm = new FormSettings();
            // To avoid that main form hides the settings.. ;-)
            this.TopMost = false;
            if (oSettingForm.ShowDialog(this) == DialogResult.OK)
            {
                // Language may have been changed - switch immediately
                Localization.apply(Data.Settings.Language);
                applyTexts();

                oOnAirDevice.setAddress(Data.Settings.OnAirLightUrl);
                // Correct the autostart settings - if needed..
                checkAutoStart();
                if (WindowState == FormWindowState.Minimized)
                {
                    if (Data.Settings.MinimizeToTray)
                    {
                        this.Visible = false;
                    }
                    else
                    {
                        this.Show();
                    }
                }
            }
            this.TopMost = Data.Settings.AlwaysOnTop;
        }

        /// <summary>
        /// Exit the application...
        /// (the client is deregistered from the OnAir light in MainForm_FormClosing)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnExit(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        #endregion

        #region TrayIcon and Application Messagebus

        /// <summary>
        /// Load and initialize the Try Icon
        /// </summary>
        void loadTrayIcon()
        {
            // Initialize Tray Icon (texts are set in applyTexts)
            m_oTrayShowItem.Click += OnShowForm;
            m_oTrayShowItem.Font = new Font(m_oTrayShowItem.Font, FontStyle.Bold);
            m_oTraySettingsItem.Click += OnShowSettingsDialog;
            m_oTrayExitItem.Click += OnExit;
            m_oTrayIcon = new NotifyIcon()
            {
                Icon = Resources.CamOff,
                ContextMenuStrip = new ContextMenuStrip()
                {
                    Items = {
                        m_oTrayShowItem,
                        m_oTraySettingsItem,
                        m_oTrayExitItem,
                    }
                },
                Visible = true,
                Text = "OnAir Notifier"
            };
            m_oTrayIcon.DoubleClick += OnShowForm;
            m_oTrayIcon.BalloonTipClicked += OnTrayBalloonTipClicked;
        }

        void updateTrayIcon(bool bIsCamInUse, bool bIsMicInUse)
        {
            if (m_oTrayIcon != null)
            {
                if (bIsCamInUse || bIsMicInUse) m_oTrayIcon.Icon = bIsNormalIconActiv ? Resources.CamOn_Inverted : Resources.CamOn;
                else m_oTrayIcon.Icon = Resources.MainIcon;
            }
        }

        #endregion

        #region Application Device Properties

        /// <summary>
        /// Is a camera active and in use ?
        /// </summary>
        /// <returns></returns>
        private bool isLocalCameraInUse()
        {
            if (m_bCameraMonitorRunning && m_oCameraMonitor.IsActive) return true;
            // Fallback for older Windows versions (usage timestamps in the registry)
            return m_oWebCamWatcher.getActiveNodeCounter().Any();
        }
        private bool isLocalMicrophoneInUse()
        {
            if (!m_bAudioCaptureMonitorFailed)
            {
                try
                {
                    if (m_oAudioCaptureMonitor.isActive()) return true;
                }
                catch (Exception ex)
                {
                    // Log only once - this is polled every second
                    m_bAudioCaptureMonitorFailed = true;
                    Appl.Log.logException(ex, "Audio capture monitor - using registry detection only");
                }
            }
            // Fallback for older Windows versions (usage timestamps in the registry)
            return m_oMicrophoneWatcher.getActiveNodeCounter().Any();
        }

        #endregion

        #region Set the Status of the device (invoked from async or in sync)


        private void updateLocalDisplay(bool bIsCamInUse, bool bIsMicInUse)
        {
            if (bIsCamInUse || bIsMicInUse)
            {
                labelOnAir.BackColor = Color.Red;
            }
            else
            {
                labelOnAir.BackColor = Color.Gray;
            }
        }

        private void updateOnAirStatus()
        {
            if (InvokeRequired)
            {
                if (!IsDisposed && !Disposing && IsHandleCreated)
                {
                    BeginInvoke((Action)updateOnAirStatus);
                }
                return;
            }
            if (IsDisposed || Disposing)
            {
                return;
            }

            bool bIsCamInUse = isLocalCameraInUse();
            bool bIsMicInUse = isLocalMicrophoneInUse();
            updateTrayIcon(bIsCamInUse, bIsMicInUse);
            updateLocalDisplay(bIsCamInUse, bIsMicInUse);
            oOnAirDevice.switchOnOff(COnAirDevice.Device.Microphone, bIsMicInUse);
            oOnAirDevice.switchOnOff(COnAirDevice.Device.Camera, bIsCamInUse);
            oOnAirDevice.requestStatus();
            m_bLastSentCamInUse = bIsCamInUse;
            m_bLastSentMicInUse = bIsMicInUse;

            // switchOnAirDeviceLight(bInUse);
        }

        #endregion

        #region Menu Bar Clicks and Events

        /// <summary>
        /// Settings Dialog called by click in the Menu Bar
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OnShowSettingsDialog(sender, e);
        }

        /// <summary>
        /// Start the default explorer to browse to the OnAir Device Admin Web page
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void openDeviceSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                CUpdateChecker.openInBrowser(oOnAirDevice.Address);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        #endregion

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox oAboutPanel = new AboutBox();
            this.TopMost = false;
            oAboutPanel.ShowDialog();
            this.TopMost = Data.Settings.AlwaysOnTop;
        }
    }
}
