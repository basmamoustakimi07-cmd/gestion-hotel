using System;
using System.Windows.Forms;
using gestion_hotel.Gestion;

namespace gestion_hotel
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
            Application.Run(new Clients());
        }
    }
}
