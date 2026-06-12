using CefSharp;
using System;
using System.Linq;
using System.Windows.Forms;
using CefSharp.WinForms;
using System.Data.SQLite;
using Swift_Bill.Data;
namespace Swift_Bill
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Batteries.Init();
            //var settings = new CefSharp.WinForms.CefSettings();
            //settings.CefCommandLineArgs.Add("disable-gpu", "1");
            //settings.CefCommandLineArgs.Add("allow-file-access-from-files", "1");
            //settings.CefCommandLineArgs.Add("disable-web-security", "1");


            //// 🔥 THIS ENABLES LEGACY BINDING GLOBALLY
            ////CefSharpSettings.LegacyJavascriptBindingEnabled = true;

            //Cef.Initialize(settings);
            DbInitializer.Initialize();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
            //Cef.Shutdown();
        }
    }
}