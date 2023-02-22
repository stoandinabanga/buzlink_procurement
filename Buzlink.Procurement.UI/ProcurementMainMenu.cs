using Buzlink.Common.Domain;
using Buzlink.Procurement.UI.UI.Common;
using DevExpress.XtraBars;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI 
{
    public partial class ProcurementMainMenu : DevExpress.XtraEditors.XtraForm
    {
        private Login login;
        public delegate void progressHandler(int i);
        private progressHandler handler;

        private void UpdateProgressBar(int i)
        {
            if (InvokeRequired)
            {
                progressHandler setva = (ii) =>
                {
                    barEditItem1.EditValue = ii;
                    barEditItem1.Refresh();
                    barEditItem1.Caption = ii.ToString();
                };
                Invoke(setva, new object[] { i });
            }
            else
            {
                barEditItem1.EditValue = i;
                barEditItem1.Refresh();
                barEditItem1.Caption = i.ToString();
            }
        }

        public ProcurementMainMenu()
        {
            InitializeComponent();
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(Properties.Settings.Default.theme);
            string str = Properties.Settings.Default.theme;
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SkinName = str;
            //BonusSkins.Register();
            //DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("The Bezier", "Office Colorful");

        }

        private void ProcurementMainMenu_Load(object sender, EventArgs e)
        {
            globalInfo.user = new User() { Id = 1, BranchId = 1, CompanyId = 1, FullName = "jhoncee" };
            Buzlink.HR.UI.Utilities.globalInfo.user = globalInfo.user;
            handler = UpdateProgressBar;
            Task.Factory.StartNew(() =>
            {
                new TaskRunnder(handler).Looper();
            });
        }

        private void ProcurementMainMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            string str = DevExpress.LookAndFeel.UserLookAndFeel.Default.ActiveSkinName;
            Properties.Settings.Default.theme = str;
            Properties.Settings.Default.Save();
        }
         

        private void barButtonItem6_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new ItemMasterUI();
            DisplayForms.ViewFormFloat(frm);
        }

        private void barButtonItem16_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new  SuppliersMaster();
            DisplayForms.ViewFormFloat(frm);
        }

        private void barButtonItem17_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new BranchesMaster();
            DisplayForms.ViewFormFloat(frm);
        }

        private void barButtonItem18_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new ProjectMaster();
            DisplayForms.ViewFormFloat(frm);
        }

        private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
        {
     
        }

        private void barButtonItem19_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new  Buzlink.HR.UI.DepartmentUI();
            DisplayForms.ViewFormFloat(frm);
        }
    }
}