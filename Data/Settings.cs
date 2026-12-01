
using PLibNet;
using PLibNet.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnAirNotifier.Data
{
    internal class Settings
    {
        const string APP_SECTION = "App";
        static private bool getConfigValueAsBool(string strKey, bool bDefault)
        {
            bool bResult = bDefault;
            string strValue = Appl.getConfigValue(APP_SECTION, strKey) ?? (bDefault ? "1" : "0");
            return(Utils.isTrueString(strValue));
        }

        static public bool AlwaysOnTop
        {
            get { return (getConfigValueAsBool("AlwaysOnTop", false)); }
            set { Appl.UserConfig.setValue(APP_SECTION, "AlwaysOnTop", value ? "1" : "0"); }
        }

        static public bool AutoStart
        {
            get { return (getConfigValueAsBool("AutoStart", true )); }
            set { Appl.UserConfig.setValue(APP_SECTION, "AutoStart", value ? "1" : "0"); }
        }

        static public bool MinimizeToTray
        {
            get { return (getConfigValueAsBool("MinimizeToTray", false)); }
            set { Appl.UserConfig.setValue(APP_SECTION, "MinimizeToTray", value ? "1" : "0"); }
        }

        static public string OnAirLightUrl
        {
            get { return (Appl.getConfigValue(APP_SECTION, "OnAirLightUrl", "http://onairlight") ?? "");  }
            set { Appl.UserConfig.setValue(APP_SECTION, "OnAirLightUrl", value); }
        }

        /// <summary>
        /// UI language as two letter code ("de", "en", ...) - empty = system language
        /// </summary>
        static public string Language
        {
            get { return (Appl.getConfigValue(APP_SECTION, "Language", "") ?? ""); }
            set { Appl.UserConfig.setValue(APP_SECTION, "Language", value ?? ""); }
        }

        /// <summary>
        /// Check for a new released version on startup
        /// </summary>
        static public bool CheckForUpdates
        {
            get { return (getConfigValueAsBool("CheckForUpdates", true)); }
            set { Appl.UserConfig.setValue(APP_SECTION, "CheckForUpdates", value ? "1" : "0"); }
        }

            

    }
}
