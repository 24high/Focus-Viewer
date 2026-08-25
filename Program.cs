using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Focus_Browser
{
    internal static class Program
    {
        /// <summary>
        /// Der Haupteinstiegspunkt für die Anwendung.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            // Licensing first, before any window is created.
            string[] remaining;
            int? licensing = LicenseKit.Gate.HandleLicensingFlags(args, out remaining);
            if (licensing.HasValue) return licensing.Value;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var entitlement = LicenseKit.GuiGate.Run();
            if (!entitlement.MayRun) return 1;

            var form = new Form1();
            if (entitlement.Hint != null) form.Text += " \u2014 " + entitlement.Hint;
            Application.Run(form);
            return 0;
        }
    }
}
