using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buzlink.HR.UI.UI.Common
{
  public  class TaskRunnder
    {
        public MainMenu.progressHandler handler;
        public TaskRunnder(MainMenu.progressHandler handler)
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
