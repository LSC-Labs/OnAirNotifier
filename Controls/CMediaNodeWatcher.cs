using Microsoft.Win32;
using System.Management;
using System.Reflection.Metadata;
using System.Runtime.Versioning;
using System.Security.Principal;


namespace OnAirNotifier.Controls
{
    /// <summary>
    /// Monitors a user registry tree, defined in the constructor (Windows only)
    /// Defined via default ROOT, and the userid to avoid context conflicts
    /// </summary>
    internal class CMediaNodeWatcher : IDisposable
    {

        public delegate void WatchEventHandler();

        const string MGMT_ROOT = @"\\.\root\default";
        const string TIMESTAMP_NAME = "LastUsedTimeStop";

        string m_strBaseKeyName;
        private ManagementScope             m_oMgmtScope;
        private EventQuery                  m_oEventQuery;
        private ManagementEventWatcher      m_oMgmtEventWatcher;
        private EventArrivedEventHandler?   m_oEventHandler;
        private bool m_bDisposed;

        [SupportedOSPlatform("Windows")]
        public CMediaNodeWatcher(string strRegPath)
        {
            m_strBaseKeyName = strRegPath;
            string strKeyPath;
            var oMyIdentity = WindowsIdentity.GetCurrent().User;
            strKeyPath = oMyIdentity != null ? oMyIdentity.ToString() : "S-1-0-0";
            
            strKeyPath += @"\" + m_strBaseKeyName;
            strKeyPath = strKeyPath.Replace(@"\", @"\\");
            m_oMgmtScope = new ManagementScope(MGMT_ROOT);
            m_oEventQuery = new EventQuery(@"SELECT * FROM RegistryTreeChangeEvent WHERE Hive='HKEY_USERS' AND RootPath='" + strKeyPath + "'");
            m_oMgmtEventWatcher = new ManagementEventWatcher(m_oMgmtScope, m_oEventQuery);
        }

        #region Start / Stop and Status of Watching
        /// <summary>
        /// Is the watcher already active an in place
        /// </summary>
        /// <returns></returns>
        public bool isWatching()
        {
            return (m_oEventHandler != null);
        }

        /// <summary>
        /// Start watching...
        /// If already in place, an exception will be thrown
        /// </summary>
        /// <param name="pHandler"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void startWatching(WatchEventHandler pHandler)
        {
            ObjectDisposedException.ThrowIf(m_bDisposed, this);
            if (isWatching())
            {
                throw new InvalidOperationException("Already watching.");
            }
            m_oEventHandler = new EventArrivedEventHandler((s, e) => pHandler());
            m_oMgmtEventWatcher.EventArrived += m_oEventHandler;
            try
            {
                m_oMgmtEventWatcher.Start();
            }
            catch
            {
                m_oMgmtEventWatcher.EventArrived -= m_oEventHandler;
                m_oEventHandler = null;
                throw;
            }
        }

        /// <summary>
        /// Stop Watching
        /// If no watching is in place, an exception will be thrown
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        public void stopWatching()
        {
            if (!isWatching())
            {
                throw new InvalidOperationException("Not watching.");
            }
            try
            {
                m_oMgmtEventWatcher.Stop();
            }
            finally
            {
                m_oMgmtEventWatcher.EventArrived -= m_oEventHandler;
                m_oEventHandler = null;
            }
        }

        public void Dispose()
        {
            if (m_bDisposed)
            {
                return;
            }

            try
            {
                if (isWatching())
                {
                    m_oMgmtEventWatcher.Stop();
                }
            }
            finally
            {
                if (m_oEventHandler != null)
                {
                    m_oMgmtEventWatcher.EventArrived -= m_oEventHandler;
                    m_oEventHandler = null;
                }
                m_oMgmtEventWatcher.Dispose();
                m_bDisposed = true;
            }
        }

        #endregion

        public IEnumerable<string> getActiveNodeCounter()
        {
            var answer = new List<string>();
            using (var baseKey = Registry.CurrentUser.OpenSubKey(m_strBaseKeyName))
            {
                if (baseKey != null)
                {
                    foreach (var subKeyName in baseKey.GetSubKeyNames())
                    {
                        using (var subKey = baseKey.OpenSubKey(subKeyName))
                        {
                            if (subKey != null)
                            {
                                if (subKeyName == "NonPackaged")
                                {
                                    foreach (var npSubKeyName in subKey.GetSubKeyNames())
                                    {
                                        using (var npSubKey = subKey.OpenSubKey(npSubKeyName))
                                        {
                                            if (npSubKey != null)
                                            {
                                                var npTimeStamp = npSubKey.GetValue(TIMESTAMP_NAME, -1L);
                                                if (isNodeActive(npTimeStamp))
                                                {
                                                    answer.Add(npSubKeyName);
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    var timeStamp = subKey.GetValue(TIMESTAMP_NAME, -1L);
                                    if (isNodeActive(timeStamp))
                                    {
                                        answer.Add(subKeyName);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return answer;
        }

        private static bool isNodeActive(object? value)
        {
            return value switch
            {
                int timeStamp => timeStamp == 0,
                long timeStamp => timeStamp == 0,
                _ => false
            };
        }
    }
}
