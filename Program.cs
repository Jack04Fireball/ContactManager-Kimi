using System;
using System.Windows.Forms;
using ContactManager.Forms;

namespace ContactManager
{
    /// <summary>
    /// Hauptprogramm des ContactManager.
    /// Startet die Windows Forms Anwendung und zeigt das Hauptfenster.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Haupteinstiegspunkt der Anwendung.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            Application.Run(new MainForm());
        }
    }
}
