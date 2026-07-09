// ============================================================
//  Program.cs  —  Leader (Member 3)
//  Entry point. Do not modify unless you know what you're doing.
// ============================================================
using System;
using System.IO;
using System.Windows.Forms;

namespace JollibeeKiosk
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Catch and log any startup/UI thread crashes to a text file for debugging
            Application.ThreadException += (sender, e) =>
            {
                File.WriteAllText("crash.log", "ThreadException:\n" + e.Exception.ToString());
            };
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                File.WriteAllText("crash.log", "UnhandledException:\n" + e.ExceptionObject.ToString());
            };

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}

