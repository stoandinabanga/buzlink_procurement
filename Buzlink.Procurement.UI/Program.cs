using Buzlink.Procurement.UI.Configure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI
{
    internal static class Program
    {
        internal static ProcurementMainMenu main;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]

        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            ContainerConfig.Configure();
            main = new ProcurementMainMenu();
            Application.Run(main);
        }
    }
}
