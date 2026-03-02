using System;
using System.Windows.Forms;

namespace DesktopClient
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the client application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Starts the Client UI
            Application.Run(new ClientForm());
        }
    }
}