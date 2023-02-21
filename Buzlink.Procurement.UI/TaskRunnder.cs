using Buzlink.Procurement.UI.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI.UI.Common
{
  public  class TaskRunnder
    {
        public ProcurementMainMenu.progressHandler handler;
        public TaskRunnder(ProcurementMainMenu.progressHandler handler)
        {
            this.handler = handler;
        }

       public void Looper()
        {
            for (int i = 0; i <= 100; i++)
            {
                handler(i);
            }
             handler(0);
        }
    }
}
