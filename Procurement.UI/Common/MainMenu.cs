using System;
using System.Windows.Forms;
using Buzlink.HR.UI.Utilities;
using Buzlink.HR.UI.Migration;
using Buzlink.HR.UI.Security;
using User = Buzlink.HR.Domain.User;
using Buzlink.HR.UI.DTR;
using System.Threading.Tasks;
using Buzlink.HR.UI.UI.Common;
using Buzlink.HR.UI.UI.Transactions;
using Buzlink.HR.Domain;

namespace Buzlink.HR.UI
{
    public partial class MainMenu : DevExpress.XtraEditors.XtraForm
    {
        private Login login;
        public delegate void progressHandler(int i);
        private progressHandler handler;

       private void  UpdateProgressBar(int i)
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

        public MainMenu()
        {
            InitializeComponent();
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(Properties.Settings.Default.theme);
            string str = Properties.Settings.Default.theme;
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SkinName = str;
            //BonusSkins.Register();
            //DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle("The Bezier", "Office Colorful");

        }


        private void MainMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            string str = DevExpress.LookAndFeel.UserLookAndFeel.Default.ActiveSkinName;
            Properties.Settings.Default.theme = str;
            Properties.Settings.Default.Save();
        }
 
       
        

        private  void  Form1_Load(object sender, EventArgs e)
        {
            globalInfo.user = new User() { Id = 1, BranchId = 1, CompanyId = 1, FullName = "jhoncee" };
            handler = UpdateProgressBar;
            Task.Factory.StartNew(() =>
            {
                new TaskRunnder(handler).Looper();
            });
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var emp = new EmployeeMasterList();
            DisplayForms.ViewForm(emp);
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new PositionUI());
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new DepartmentUI());
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new SectionUI());
        } 

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new DeductionSetupUI());
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new AllowanceSetupUI());
        }
        private void MainMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.F2)
            {

            }
        }

        private void barButtonItem24_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new SSSTableSetupUI());
        }

        private void barButtonItem25_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new PHICTableSetupUI());
        }

        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new DeductionEntryUI());
        }
        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new AllowanceSetupUI());
        }

        private void barButtonItem47_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new Migrate_EmployeeUI());
        }

        private void barDockingMenuItem1_ListItemClick(object sender, DevExpress.XtraBars.ListItemClickEventArgs e)
        {

        }

        private void barButtonItem23_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void DeviceLogViewer(DeviceProfile profile, string msg)
        {
            //if (listBox1.InvokeRequired)
            //{
            //    SDKHelper.DeviceLoger de = new SDKHelper.DeviceLoger(DeviceLogViewer);
            //    listBox1.Invoke(de, profile, msg);
            //}
            //else
            //{
            //    listBox1.Items.Add(profile.DeviceName + " * " + msg);
            //    listBox1.Refresh();
            //}
        }
       
        private void barButtonItem42_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new DeviceProfiling());
        }

        private void barButtonItem40_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            handler = UpdateProgressBar;
            DisplayForms.ViewFormFloat(new DTRManager(handler));
        }

        private void barButtonItem44_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        { 
            DisplayForms.ViewFormFloat(new TravelOrdersEntryUI());
        }

        private void barButtonItem46_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new TravelOrdersList());
        }

        private void barButtonItem30_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new OvertimeUI());
        }

        private void barButtonItem31_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new OvertimeUI());
        }

        private void barButtonItem19_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new LeaveUI());

        }

        private void barButtonItem20_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new LeaveUI());
        }

        private void barButtonItem40_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new WorkScheduleUI());
        }

        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new DeductionEntryUI());
        }
    }
}
