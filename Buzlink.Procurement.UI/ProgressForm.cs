using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraSplashScreen;

namespace Buzlink.Procurement.UI.Common
{
    public partial class ProgressForm : DevExpress.XtraEditors.XtraForm
    {
        public delegate void Progress (int progress );
        public  Progress handler;
        public ProgressForm()
        {
            InitializeComponent();
            handler = setProgress;
        }

        public void SetClose(Task t)
        {
            t.ContinueWith(s => Close());
        }

        public void setProgress(int i)
        {
            
            if (marqueeProgressBarControl1.InvokeRequired)
                marqueeProgressBarControl1.Invoke(handler,i);
            else
            marqueeProgressBarControl1.Text = i.ToString();
        }  

    }
}