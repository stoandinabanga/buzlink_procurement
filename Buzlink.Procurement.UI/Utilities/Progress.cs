using DevExpress.XtraSplashScreen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI.Utilities
{
   public class Progress
    {
       public static IOverlaySplashScreenHandle ShowProgressPanel(Control control)
        {
            return SplashScreenManager.ShowOverlayForm(control);
        }
        public static void CloseProgressPanel(IOverlaySplashScreenHandle handle)
        {
            if (handle != null)
                SplashScreenManager.CloseOverlayForm(handle);
            handle = null;
        }
    }
}
