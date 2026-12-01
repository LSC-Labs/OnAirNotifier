using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Reflection;

namespace OnAirNotifier.Controls
{
    /// <summary>
    /// Result of a check for a new released version
    /// </summary>
    internal sealed class CUpdateCheckResult
    {
        public CUpdateCheckResult(Version oInstalled, Version oLatest, string strDownloadUrl)
        {
            Installed = oInstalled;
            Latest = oLatest;
            DownloadUrl = strDownloadUrl;
        }

        public Version Installed { get; }
        public Version Latest { get; }
        public string DownloadUrl { get; }
        public bool IsUpdateAvailable => Latest > Installed;
    }

    /// <summary>
    /// Checks the latest release of OnAir Notifier on GitHub
    /// (https://github.com/LSC-Labs/OnAirNotifier/releases).
    /// Drafts and pre-releases are not considered.
    /// </summary>
    internal static class CUpdateChecker
    {
        const string LATEST_RELEASE_API = "https://api.github.com/repos/LSC-Labs/OnAirNotifier/releases/latest";
        public const string RELEASES_PAGE = "https://github.com/LSC-Labs/OnAirNotifier/releases/latest";

        private static readonly HttpClient s_oClient = createClient();

        /// <summary>
        /// The application was installed via ClickOnce (publish with web download link).
        /// ClickOnce updates the application itself, so the own update check is not used.
        /// </summary>
        public static bool IsClickOnceDeployment => CClickOnce.IsNetworkDeployed;

        /// <summary>
        /// Version of the running program
        /// </summary>
        public static Version InstalledVersion
        {
            get { return normalize(Assembly.GetEntryAssembly()?.GetName().Version ?? new Version(0, 0)); }
        }

        /// <summary>
        /// Readable version: "1.0.10" (4th part only if set)
        /// </summary>
        public static string format(Version oVersion)
        {
            return oVersion.Revision > 0 ? oVersion.ToString(4) : oVersion.ToString(3);
        }

        /// <summary>
        /// Ask GitHub for the latest release.
        /// Throws an exception if GitHub cannot be reached or the answer is invalid.
        /// </summary>
        public static async Task<CUpdateCheckResult> checkAsync(CancellationToken oToken = default)
        {
            using var oResponse = await s_oClient.GetAsync(LATEST_RELEASE_API, oToken);
            oResponse.EnsureSuccessStatusCode();
            string strJson = await oResponse.Content.ReadAsStringAsync(oToken);

            JObject oRelease = JObject.Parse(strJson);
            string strTag = (string?)oRelease["tag_name"] ?? throw new InvalidDataException("Release without tag_name");
            string strUrl = (string?)oRelease["html_url"] ?? RELEASES_PAGE;
            if (!Version.TryParse(strTag.TrimStart('v', 'V'), out Version? oLatest))
            {
                throw new InvalidDataException($"Invalid version tag '{strTag}'");
            }
            return new CUpdateCheckResult(InstalledVersion, normalize(oLatest), strUrl);
        }

        /// <summary>
        /// Open a web page in the default browser
        /// </summary>
        public static void openInBrowser(string strUrl)
        {
            Process.Start(new ProcessStartInfo { FileName = strUrl, UseShellExecute = true });
        }

        /// <summary>
        /// "1.0.10" and "1.0.10.0" must compare as equal
        /// </summary>
        private static Version normalize(Version oVersion)
        {
            return new Version(oVersion.Major, oVersion.Minor, Math.Max(oVersion.Build, 0), Math.Max(oVersion.Revision, 0));
        }

        private static HttpClient createClient()
        {
            var oClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            // GitHub requires a User-Agent
            oClient.DefaultRequestHeaders.UserAgent.ParseAdd("OnAirNotifier/" + format(InstalledVersion));
            oClient.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
            return oClient;
        }
    }
}
