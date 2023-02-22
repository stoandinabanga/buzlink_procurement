using DevExpress.XtraSplashScreen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI
{
   public  class DisplayForms
    {
        public static void ViewForm(Form frm ,Form parent= null)
        {
            frm.MdiParent =  Program.main;
            frm.KeyPreview = true;
            if ( parent!=null)
                frm.Show(parent);
            else
                frm.Show();

        }
        public static void ViewFormFloat(Form frm, Form parent = null)
        {
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.KeyPreview = true;
            if (parent== null)  parent = Program.main;
            frm.Show(parent);
        }
        public static DialogResult ViewFormDialog(Form frm, Form parent = null)
        {
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.KeyPreview = true;
            frm.MaximizeBox = false;
            frm.FormBorderStyle = FormBorderStyle.FixedDialog;
            if (parent == null) parent = Program.main;
            return frm.ShowDialog(parent);
        }
    }
}
