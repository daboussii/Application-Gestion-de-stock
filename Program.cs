using GestionDeStock.PL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GestionDeStock
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FRM_Menu());
        }
    }
}
