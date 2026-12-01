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
using System.Diagnostics.Eventing.Reader;
using System.Net.Http;
using System.Security.Policy;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace OnAirNotifier
{
   
    public partial class MainForm : Form
    {
        private readonly CMsgEventReceiver oMsgEventReceiver;

        private NotifyIcon? m_oTrayIcon;
        private readonly CWebCamWatcher m_oWebCamWatcher = new CWebCamWatcher();
        private readonly CMicrophoneWatcher m_oMicrophoneWatcher = new CMicrophoneWatcher();

        private System.Windows.Forms.Timer m_oStatusTimer = new System.Windows.Forms.Timer();
        private System.Windows.Forms.Timer m_oUpdateTimer = new System.Windows.Forms.Timer();

        // Currently only one device...
        private readonly COnAirDevice oOnAirDevice;

        public MainForm()
        {
            InitializeComponent();
            InitializeData();

            // Link into the message bus of the application
            oMsgEventReceiver = new CMsgEventReceiver(this);
            oMsgEventReceiver.addMessageReceiver(AppMessages.STATUS_UPDATE, funcUpdateStatus);
            Appl.MsgBus.addReceiver(oMsgEventReceiver);

            // Currently only one device is in place...
            oOnAirDevice = new COnAirDevice(Data.Settings.OnAirLightUrl);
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
            ;
            string strProgName = Appl.getProgName();
            using (RegistryKey? oKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
            {
                if (oKey != null)
                {
                    try
                    {
                        if (bAutoStart) oKey.SetValue(strProgName, strProgPath);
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
        void funcUpdateStatus(object oSender, object oMsg, int nType)
        {
            if (oMsg is DeviceStatus)
            {
                string strMessage = "";
                DeviceStatus oStatus = (DeviceStatus)oMsg;
                string strBatPower = oStatus.bat.available ? $" / {oStatus.bat.volt:F2}V" : "";
                strMessage = string.Format("{0} : Cameras are {1}, Microphones are {2} - (WiFi {3}dB{4})",
                                                   oStatus.wifi.hostname,
                                                   oStatus.onair.isCamOn ? "ON" : "OFF",
                                                   oStatus.onair.isMicOn ? "ON" : "OFF",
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
            // Restore the last windows information
            Location = Properties.Settings.Default.WindowPosition;
            Size = Properties.Settings.Default.WindowSize;

            TopMost = Data.Settings.AlwaysOnTop;
            if (Data.Settings.MinimizeToTray) this.WindowState = FormWindowState.Minimized;

            loadTrayIcon();

            updateOnAirStatus();
            m_oWebCamWatcher.startWatching(updateOnAirStatus);
            m_oMicrophoneWatcher.startWatching(updateOnAirStatus);
            m_oStatusTimer.Tick += new EventHandler(OnStatusTimer);
            m_oStatusTimer.Interval = 1000;
            m_oStatusTimer.Start();
            m_oUpdateTimer.Tick += new EventHandler(OnUpdateTimer);
            m_oUpdateTimer.Interval = 1000 * 60 * 10;
            m_oUpdateTimer.Start();

            oOnAirDevice.requestStatus();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            m_oWebCamWatcher.Dispose();
            m_oMicrophoneWatcher.Dispose();
            m_oStatusTimer.Stop();
            m_oStatusTimer.Dispose();
            m_oUpdateTimer.Stop();
            m_oUpdateTimer.Dispose();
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

        private void OnStatusTimer(object myObject, EventArgs myEventArgs)
        {
            // Every 10 seconds - ask the OnAirDevice...
            if (nStatusRequestCounter++ > 10)
            {
                oOnAirDevice.requestStatus();
                nStatusRequestCounter = 0;
            }
            bool bIsCamActiv = isLocalCameraInUse();
            bool bIsMicActiv = isLocalMicrophoneInUse();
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

        private void OnUpdateTimer(object myObject, EventArgs myEventArgs)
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
        /// TODO: Deregister this node from the AirLight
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
            // Initialize Tray Icon
            var oDefaultItem = new ToolStripMenuItem("Show", null, OnShowForm);
            oDefaultItem.Font = new Font(oDefaultItem.Font, FontStyle.Bold);
            m_oTrayIcon = new NotifyIcon()
            {
                Icon = Resources.CamOff,
                ContextMenuStrip = new ContextMenuStrip()
                {
                    Items = {
                        oDefaultItem,
                        new ToolStripMenuItem("Settings ...", null, OnShowSettingsDialog),
                        new ToolStripMenuItem("Exit", null, OnExit),
                    }
                },
                Visible = true,
                Text = "OnAirLight"
            };
            m_oTrayIcon.DoubleClick += OnShowForm;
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
            return m_oWebCamWatcher.getActiveNodeCounter().Count() > 0;
        }
        private bool isLocalMicrophoneInUse()
        {
            return m_oMicrophoneWatcher.getActiveNodeCounter().Count() > 0;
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
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = oOnAirDevice.Address,
                    UseShellExecute = true
                };
                Process.Start(psi);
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
