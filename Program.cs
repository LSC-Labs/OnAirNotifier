
using OnAirNotifier.Models;
using PLibNet.Application;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;


namespace OnAirNotifier
{ 
    
    internal static class Program
    {
//        static Mutex oMutex = new Mutex(true, "{8F6F0222-B9A1-45fd-A7CE-72F04E6BDE8F}");

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] tArgs)
        {
            if (Appl.checkIsOnlyInstance(true))
            {
                // setup the application runtime (Config/Settings/Arguments/Logs)
#if DEBUG
                Appl.init(tArgs,"C:\\temp\\OnAirNotifier.log");
#else
                Appl.init(tArgs);
#endif
                Appl.Log.logInfo("Starting application OnAirNotifier");

                // UI language (system language, unless one was selected in the settings)
                Data.Localization.apply(Data.Settings.Language);

                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                ApplicationConfiguration.Initialize();
                Application.Run(new MainForm());
                
                // Shutdown...
                Appl.terminate();

            } else
            {
                // Application is already running...
            }
        }
    }
}