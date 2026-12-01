using System.Globalization;

namespace OnAirNotifier.Data
{
    /// <summary>
    /// UI language handling.
    /// The texts are in Properties\Strings.resx (English, neutral) and Strings.[lang].resx.
    /// </summary>
    internal static class Localization
    {
        /// <summary>
        /// Languages with a translation (two letter ISO codes)
        /// </summary>
        public static readonly string[] SupportedLanguages = { "de", "en", "es", "fr", "it" };

        /// <summary>
        /// UI culture of the system, captured before the application changes it
        /// </summary>
        public static readonly CultureInfo SystemUICulture = CultureInfo.CurrentUICulture;

        /// <summary>
        /// Activate the UI language.
        /// </summary>
        /// <param name="strLanguage">two letter code, or empty for the system language</param>
        public static void apply(string? strLanguage)
        {
            CultureInfo oCulture = SystemUICulture;
            if (!string.IsNullOrWhiteSpace(strLanguage))
            {
                try
                {
                    oCulture = CultureInfo.GetCultureInfo(strLanguage.Trim());
                }
                catch (CultureNotFoundException)
                {
                    oCulture = SystemUICulture;
                }
            }
            // Also for threads started later (async continuations, timers)
            CultureInfo.DefaultThreadCurrentUICulture = oCulture;
            Thread.CurrentThread.CurrentUICulture = oCulture;
        }

        /// <summary>
        /// Name of the language in the language itself, e.g. "Deutsch", "Français"
        /// </summary>
        public static string getNativeName(string strLanguage)
        {
            string strName = CultureInfo.GetCultureInfo(strLanguage).NativeName;
            return strName.Length > 0 ? char.ToUpper(strName[0], CultureInfo.GetCultureInfo(strLanguage)) + strName.Substring(1) : strLanguage;
        }

        /// <summary>
        /// The language that is used when "system default" is selected.
        /// Falls back to English, if the system language has no translation.
        /// </summary>
        public static string getSystemLanguage()
        {
            string strSystem = SystemUICulture.TwoLetterISOLanguageName;
            return SupportedLanguages.Contains(strSystem) ? strSystem : "en";
        }
    }
}
