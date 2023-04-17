using DevExpress.XtraEditors;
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
            frm.KeyPreview = true;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProcurementMainMenu));
            (frm as XtraForm).IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("ProcurementMainMenu.IconOptions.Image")));
            //if (parent == null) parent = Program.main;
            frm.MdiParent = Program.main;
            if ( parent!=null)
                frm.Show(parent);
            else
            {
                frm.Show();
            }
        }
        public static void ViewFormFloat(Form frm, Form parent = null)
        {
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.KeyPreview = true;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProcurementMainMenu));
            (frm as XtraForm).IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("ProcurementMainMenu.IconOptions.Image")));
            if (parent== null)  parent = Program.main;
            frm.Show(parent);
        }
        public static DialogResult ViewFormDialog(Form frm, Form parent = null)
        {
            try
            {
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.KeyPreview = true;
                frm.MaximizeBox = false;
                System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProcurementMainMenu));
                (frm as XtraForm).IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("ProcurementMainMenu.IconOptions.Image")));
                frm.FormBorderStyle = FormBorderStyle.FixedDialog;
                if (parent == null) parent = Program.main;
                return frm.ShowDialog(parent);
            }
            catch (Exception ex)
            {
                return DialogResult.Cancel;
            }
        }
    }
}
