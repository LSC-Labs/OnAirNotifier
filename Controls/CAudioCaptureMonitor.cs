using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace OnAirNotifier.Controls
{
    /// <summary>
    /// Detects microphones in use via the Windows audio session API (WASAPI):
    /// a capture endpoint with an active audio session is recording.
    /// Newer Windows builds no longer write the usage timestamps into the
    /// CapabilityAccessManager registry tree, so the registry watcher alone does not work there.
    /// The state is polled (cheap, no device is opened).
    /// </summary>
    [SupportedOSPlatform("Windows")]
    internal sealed class CAudioCaptureMonitor : IDisposable
    {
        private const int CLSCTX_ALL = 0x17;
        private const uint DEVICE_STATE_ACTIVE = 0x1;
        private const int eCapture = 1;
        private const int AudioSessionStateActive = 1;

        private static readonly Guid IID_IAudioSessionManager2 = new Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F");

        private IMMDeviceEnumerator? m_oEnumerator;

        /// <summary>
        /// Is a capture device (microphone) recording in any process ?
        /// Throws, if WASAPI is not available.
        /// </summary>
        public bool isActive()
        {
            m_oEnumerator ??= (IMMDeviceEnumerator)new MMDeviceEnumerator();
            Marshal.ThrowExceptionForHR(m_oEnumerator.EnumAudioEndpoints(eCapture, DEVICE_STATE_ACTIVE, out IMMDeviceCollection oDevices));
            try
            {
                Marshal.ThrowExceptionForHR(oDevices.GetCount(out uint nDevices));
                for (uint i = 0; i < nDevices; i++)
                {
                    if (oDevices.Item(i, out IMMDevice oDevice) < 0) continue;
                    try
                    {
                        if (isDeviceActive(oDevice)) return true;
                    }
                    finally { Marshal.ReleaseComObject(oDevice); }
                }
            }
            finally { Marshal.ReleaseComObject(oDevices); }
            return false;
        }

        private static bool isDeviceActive(IMMDevice oDevice)
        {
            Guid oIid = IID_IAudioSessionManager2;
            if (oDevice.Activate(ref oIid, CLSCTX_ALL, IntPtr.Zero, out object oObject) < 0) return false;
            var oManager = (IAudioSessionManager2)oObject;
            try
            {
                if (oManager.GetSessionEnumerator(out IAudioSessionEnumerator oSessions) < 0) return false;
                try
                {
                    if (oSessions.GetCount(out int nSessions) < 0) return false;
                    for (int s = 0; s < nSessions; s++)
                    {
                        if (oSessions.GetSession(s, out IAudioSessionControl oSession) < 0) continue;
                        try
                        {
                            if (oSession.GetState(out int nState) >= 0 && nState == AudioSessionStateActive) return true;
                        }
                        finally { Marshal.ReleaseComObject(oSession); }
                    }
                }
                finally { Marshal.ReleaseComObject(oSessions); }
            }
            finally { Marshal.ReleaseComObject(oManager); }
            return false;
        }

        public void Dispose()
        {
            if (m_oEnumerator != null)
            {
                Marshal.ReleaseComObject(m_oEnumerator);
                m_oEnumerator = null;
            }
        }

        #region Core Audio interop (mmdeviceapi.h / audiopolicy.h)

        [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
        private class MMDeviceEnumerator { }

        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceEnumerator
        {
            [PreserveSig] int EnumAudioEndpoints(int dataFlow, uint dwStateMask, out IMMDeviceCollection ppDevices);
            // further methods not used
        }

        [ComImport, Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDeviceCollection
        {
            [PreserveSig] int GetCount(out uint pcDevices);
            [PreserveSig] int Item(uint nDevice, out IMMDevice ppDevice);
        }

        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IMMDevice
        {
            [PreserveSig] int Activate(ref Guid iid, int dwClsCtx, IntPtr pActivationParams, [MarshalAs(UnmanagedType.IUnknown)] out object ppInterface);
            // further methods not used
        }

        [ComImport, Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioSessionManager2
        {
            // IAudioSessionManager
            [PreserveSig] int GetAudioSessionControl(IntPtr AudioSessionGuid, uint StreamFlags, out IntPtr SessionControl);
            [PreserveSig] int GetSimpleAudioVolume(IntPtr AudioSessionGuid, uint StreamFlags, out IntPtr AudioVolume);
            // IAudioSessionManager2
            [PreserveSig] int GetSessionEnumerator(out IAudioSessionEnumerator SessionEnum);
            // further methods not used
        }

        [ComImport, Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioSessionEnumerator
        {
            [PreserveSig] int GetCount(out int SessionCount);
            [PreserveSig] int GetSession(int SessionCount, out IAudioSessionControl Session);
        }

        [ComImport, Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAudioSessionControl
        {
            [PreserveSig] int GetState(out int pRetVal);
            // further methods not used
        }

        #endregion
    }
}
