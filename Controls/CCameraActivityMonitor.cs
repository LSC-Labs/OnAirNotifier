using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace OnAirNotifier.Controls
{
    /// <summary>
    /// Detects cameras in use via the Media Foundation sensor activity monitor
    /// (MFCreateSensorActivityMonitor, Windows 10 1703+).
    /// Newer Windows builds no longer write the usage timestamps into the
    /// CapabilityAccessManager registry tree, so the registry watcher alone does not work there.
    /// The monitor reports each camera with the processes using it (and if they are streaming).
    /// </summary>
    [SupportedOSPlatform("Windows")]
    internal sealed class CCameraActivityMonitor : IDisposable
    {
        /// <summary>
        /// Fired (on a worker thread) when the "camera in use" state changes
        /// </summary>
        public event Action? ActivityChanged;

        private readonly object m_oLock = new object();
        // Symbolic link of the camera -> number of streaming processes
        private readonly Dictionary<string, int> m_oStreamingDevices = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private IMFSensorActivityMonitor? m_oMonitor;
        private ReportCallback? m_oCallback;
        private bool m_bLastActive;
        private bool m_bMFStarted;

        /// <summary>
        /// Start monitoring. Throws, if the sensor activity monitor is not available.
        /// </summary>
        public void start()
        {
            if (m_oMonitor != null) return;
            Marshal.ThrowExceptionForHR(MFStartup(MF_VERSION, MFSTARTUP_FULL));
            m_bMFStarted = true;
            m_oCallback = new ReportCallback(this);
            Marshal.ThrowExceptionForHR(MFCreateSensorActivityMonitor(m_oCallback, out IMFSensorActivityMonitor oMonitor));
            int hr = oMonitor.Start();
            if (hr < 0)
            {
                Marshal.ReleaseComObject(oMonitor);
                Marshal.ThrowExceptionForHR(hr);
            }
            m_oMonitor = oMonitor;
        }

        /// <summary>
        /// Is at least one camera streaming to a process ?
        /// </summary>
        public bool IsActive
        {
            get { lock (m_oLock) return m_oStreamingDevices.Count > 0; }
        }

        /// <summary>
        /// Symbolic links of the cameras currently streaming (for logging)
        /// </summary>
        public IReadOnlyCollection<string> ActiveDevices
        {
            get { lock (m_oLock) return m_oStreamingDevices.Keys.ToList(); }
        }

        public void Dispose()
        {
            if (m_oMonitor != null)
            {
                try { m_oMonitor.Stop(); } catch { /* shutting down */ }
                Marshal.ReleaseComObject(m_oMonitor);
                m_oMonitor = null;
            }
            m_oCallback = null;
            if (m_bMFStarted)
            {
                MFShutdown();
                m_bMFStarted = false;
            }
        }

        private void onReport(IMFSensorActivitiesReport oReport)
        {
            bool bActive;
            lock (m_oLock)
            {
                if (oReport.GetCount(out uint nDevices) < 0) return;
                for (uint i = 0; i < nDevices; i++)
                {
                    if (oReport.GetActivityReport(i, out IMFSensorActivityReport oDevice) < 0) continue;
                    try
                    {
                        string strDevice = getSymbolicLink(oDevice);
                        int nStreaming = 0;
                        if (oDevice.GetProcessCount(out uint nProcesses) >= 0)
                        {
                            for (uint p = 0; p < nProcesses; p++)
                            {
                                if (oDevice.GetProcessActivity(p, out IMFSensorProcessActivity oProcess) < 0) continue;
                                try
                                {
                                    if (oProcess.GetStreamingState(out int bStreaming) >= 0 && bStreaming != 0) nStreaming++;
                                }
                                finally { Marshal.ReleaseComObject(oProcess); }
                            }
                        }
                        if (nStreaming > 0) m_oStreamingDevices[strDevice] = nStreaming;
                        else m_oStreamingDevices.Remove(strDevice);
                    }
                    finally { Marshal.ReleaseComObject(oDevice); }
                }
                bActive = m_oStreamingDevices.Count > 0;
                if (bActive == m_bLastActive) return;
                m_bLastActive = bActive;
            }
            ActivityChanged?.Invoke();
        }

        private static string getSymbolicLink(IMFSensorActivityReport oDevice)
        {
            char[] aBuffer = new char[1024];
            if (oDevice.GetSymbolicLink(aBuffer, (uint)aBuffer.Length, out uint nWritten) < 0) return "";
            return new string(aBuffer, 0, (int)Math.Min(nWritten, (uint)aBuffer.Length)).TrimEnd('\0');
        }

        #region Media Foundation interop (mfidl.h)

        private const uint MF_VERSION = 0x00020070;   // MF_SDK_VERSION << 16 | MF_API_VERSION
        private const uint MFSTARTUP_FULL = 0;

        [DllImport("mfplat.dll", ExactSpelling = true)]
        private static extern int MFStartup(uint Version, uint dwFlags);

        [DllImport("mfplat.dll", ExactSpelling = true)]
        private static extern int MFShutdown();

        [DllImport("mfsensorgroup.dll", ExactSpelling = true)]
        private static extern int MFCreateSensorActivityMonitor(IMFSensorActivitiesReportCallback pCallback, out IMFSensorActivityMonitor ppActivityMonitor);

        [ComVisible(true)]
        private sealed class ReportCallback : IMFSensorActivitiesReportCallback
        {
            private readonly CCameraActivityMonitor m_oOwner;
            public ReportCallback(CCameraActivityMonitor oOwner) { m_oOwner = oOwner; }

            public int OnActivitiesReport(IMFSensorActivitiesReport oReport)
            {
                try
                {
                    m_oOwner.onReport(oReport);
                }
                catch
                {
                    // Never let an exception cross the COM boundary
                }
                return 0;
            }
        }

        [ComImport, Guid("D0CEF145-B3F4-4340-A2E5-7A5080CA05CB"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMFSensorActivityMonitor
        {
            [PreserveSig] int Start();
            [PreserveSig] int Stop();
        }

        [ComImport, Guid("DE5072EE-DBE3-46DC-8A87-B6F631194751"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMFSensorActivitiesReportCallback
        {
            [PreserveSig] int OnActivitiesReport(IMFSensorActivitiesReport sensorActivitiesReport);
        }

        [ComImport, Guid("683F7A5E-4A19-43CD-B1A9-DBF4AB3F7777"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMFSensorActivitiesReport
        {
            [PreserveSig] int GetCount(out uint pcCount);
            [PreserveSig] int GetActivityReport(uint Index, out IMFSensorActivityReport sensorActivityReport);
            [PreserveSig] int GetActivityReportByDeviceName([MarshalAs(UnmanagedType.LPWStr)] string SymbolicName, out IMFSensorActivityReport sensorActivityReport);
        }

        [ComImport, Guid("3E8C4BE1-A8C2-4528-90DE-2851BDE5FEAD"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMFSensorActivityReport
        {
            [PreserveSig] int GetFriendlyName([Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] char[] FriendlyName, uint cchFriendlyName, out uint pcchWritten);
            [PreserveSig] int GetSymbolicLink([Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] char[] SymbolicLink, uint cchSymbolicLink, out uint pcchWritten);
            [PreserveSig] int GetProcessCount(out uint pcCount);
            [PreserveSig] int GetProcessActivity(uint Index, out IMFSensorProcessActivity ppProcessActivity);
        }

        [ComImport, Guid("39DC7F4A-B141-4719-813C-A7F46162A2B8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMFSensorProcessActivity
        {
            [PreserveSig] int GetProcessId(out uint pPID);
            [PreserveSig] int GetStreamingState(out int pfStreaming);
            [PreserveSig] int GetStreamingMode(out int pMode);
            [PreserveSig] int GetReportTime(out long pft);
        }

        #endregion
    }
}
