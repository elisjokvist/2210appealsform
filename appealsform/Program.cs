// Eli Sjokvist T00692047
// April 7 2026
// COMP 2210-01 Final Project
// Program entry class
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace appealsform
{
    internal static class Program
    {
        // main entry point for the application
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
