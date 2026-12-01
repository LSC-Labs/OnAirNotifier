using PLibNet.Application;
using System.Reflection;

namespace OnAirNotifier.Controls
{
    /// <summary>
    /// Information about a ClickOnce installation (publish with web download link).
    /// In .NET 7 and later the ClickOnce launcher passes the deployment properties as
    /// environment variables "ClickOnce_..." to the application.
    /// </summary>
    internal static class CClickOnce
    {
        private static readonly Lazy<bool> s_bIsNetworkDeployed = new Lazy<bool>(detectNetworkDeployed);

        /// <summary>
        /// The application was installed via ClickOnce.
        /// ClickOnce updates the application itself (when started via its shortcut).
        /// </summary>
        public static bool IsNetworkDeployed => s_bIsNetworkDeployed.Value;

        private static bool detectNetworkDeployed()
        {
            // Set by the ClickOnce launcher
            if (string.Equals(Environment.GetEnvironmentVariable("ClickOnce_IsNetworkDeployed"), "true", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            // Started directly from the ClickOnce application cache, without the launcher: %LOCALAPPDATA%\Apps\2.0\...
            string strClickOnceCache = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Apps", "2.0") + Path.DirectorySeparatorChar;
            return AppContext.BaseDirectory.StartsWith(strClickOnceCache, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Find the start menu shortcut (.appref-ms) of this ClickOnce installation.
        /// Starting the application via this shortcut lets ClickOnce check for updates;
        /// starting the .exe in the application cache directly does not.
        /// </summary>
        /// <returns>path of the shortcut, or null if not found</returns>
        public static string? findStartMenuShortcut()
        {
            try
            {
                string strPrograms = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                if (!Directory.Exists(strPrograms)) return null;
                var tShortcuts = Directory.EnumerateFiles(strPrograms, "*.appref-ms", SearchOption.AllDirectories).ToList();

                // 1. The shortcut that points to our deployment (known when started via the launcher)
                string? strUpdateLocation = Environment.GetEnvironmentVariable("ClickOnce_UpdateLocation")
                                         ?? Environment.GetEnvironmentVariable("ClickOnce_ActivationUri");
                if (!string.IsNullOrWhiteSpace(strUpdateLocation))
                {
                    string strUnescaped = Uri.UnescapeDataString(strUpdateLocation);
                    foreach (string strShortcut in tShortcuts)
                    {
                        string strContent = File.ReadAllText(strShortcut);
                        if (strContent.Contains(strUpdateLocation, StringComparison.OrdinalIgnoreCase) ||
                            Uri.UnescapeDataString(strContent).Contains(strUnescaped, StringComparison.OrdinalIgnoreCase))
                        {
                            return strShortcut;
                        }
                    }
                }

                // 2. The shortcut named like the application (default ClickOnce product name)
                string strAppName = Assembly.GetEntryAssembly()?.GetName().Name ?? "OnAirNotifier";
                return tShortcuts.FirstOrDefault(strShortcut =>
                    string.Equals(Path.GetFileNameWithoutExtension(strShortcut), strAppName, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                Appl.Log.logException(ex, "Searching the ClickOnce start menu shortcut");
                return null;
            }
        }
    }
}
