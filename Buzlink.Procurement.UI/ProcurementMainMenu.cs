using Auth.Business;
using Auth.Domain;
using AuthUI;
using AuthUI.Security;
using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.UI.UI.Common;
using CommonUI;
using DevExpress.XtraBars;
using System;
using System.Collections.Generic; 
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; 

namespace Buzlink.Procurement.UI 
{
    public partial class ProcurementMainMenu : DevExpress.XtraEditors.XtraForm
    {
        public delegate void progressHandler(int i);
        private progressHandler handler;
        private Login login;
        private CompanySetup companySetup;

        private void UpdateProgressBar(int i)
        {
            try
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
            catch (Exception ex)
            {
            }
        } 

        public ProcurementMainMenu()
        {
            InitializeComponent();
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SetSkinStyle(Properties.Settings.Default.theme);
            string str = Properties.Settings.Default.theme;
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SkinName = str;
          
            using (var command=new UCommand())
            {
                var companies= new CompanyController(command).FindAll();
                if (companies.Count() == 0)
                {
                    companySetup = new CompanySetup();
                    companySetup.OnCompanyCreated += companySetup_OnCompanyCreated; ;
                    DisplayForms.ViewFormDialog(companySetup, this);
                    return;
                }
            }

            login = new Login();
            login.OnLogin += Login_OnLogin;
            DisplayForms.ViewFormDialog(login);
        }

        private void  companySetup_OnCompanyCreated(bool success, BranchEntity company)
        {
            if (!success) Application.Exit(new CancelEventArgs(false));
            if (company != null)
            {
                login = new Login();
                login.OnLogin += Login_OnLogin; 
                DisplayForms.ViewFormDialog(login);
            }
        }

        private void Login_OnLogin(bool success, User user)
        {
            try
            {
                if (!success ||  user==null) Application.Exit(new CancelEventArgs(false));
                ProcurementModelCreators.CreateEntities(globalInfo.ProcurementContext());
                AuthModelCreators.CreateEntities(globalInfo.CommonContext());
                ProcurementDataSeeder.Seed(globalInfo.ProcurementContext());
                new ProcurementDataManager().InitializedAll(globalInfo.ProcurementContext());
                new AuthDataManager().InitializedAll(globalInfo.CommonContext());
                userlabel.Caption = user?.FullName ?? "";
                branchLabel.Caption = user?.Branch?.Description;
                login.Hide();

            }
            catch (Exception ex)
            {
            }
        }
         

        private void ProcurementMainMenu_Load(object sender, EventArgs e)
        {
            handler = UpdateProgressBar;
            Task.Factory.StartNew(() =>
            {
                new TaskRunnder(handler).Looper();
            });
            DisplayForms.ViewForm(new TileMenu()); 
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
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem16_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new  SuppliersMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem17_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new BranchesMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem18_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new ProjectMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new PRMaster();
            DisplayForms.ViewForm(frm);
        }
   

        private void barButtonItem10_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new  PRMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem11_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new CanvassMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem12_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new PurchaseOrderMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem4_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockInMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem13_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockInMaster( );
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem14_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockOutMaster(STOCKOUTTYPE.CONSUMPTION);
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem22_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new IncomingStocks();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem15_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new OutgoingStocks();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem21_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new ItemForReorder();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new CanvassMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new PurchaseOrderMaster();
            DisplayForms.ViewForm(frm);
        }

    

        private void barButtonItem24_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockOutMaster(STOCKOUTTYPE.CONSUMPTION);
            DisplayForms.ViewForm(frm);
        }

        private void xtraTabbedMdiManager1_BeginFloating(object sender, DevExpress.XtraTabbedMdi.FloatingCancelEventArgs e)
        {
            var frm = e.ChildForm;
            if (frm.Name == "TileMenu") e.Cancel = true; 
        }

        private void xtraTabbedMdiManager1_PageAdded(object sender, DevExpress.XtraTabbedMdi.MdiTabPageEventArgs e)
        {
           if(e.Page.MdiChild.Name == "TileMenu")
            e.Page.Pinned = true;
        }

        private void barButtonItem25_ItemClick(object sender, ItemClickEventArgs e)
        {
            //var frm = new WarehouseMaster();
            //DisplayForms.ViewForm(frm);
            var frm = new WarehousesMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem9_ItemClick(object sender, ItemClickEventArgs e)
        {
            using (var command=new UCommand())
            {
                var controller = new AppSettingsController(command);
                var appsettings = controller.FindAll(globalInfo.user().Branch.CompanyId).ToList();
                var frm = new  AppSettingsFrm(appsettings);
                DisplayForms.ViewForm(frm);
            }
        }

        private void barButtonItem26_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new UserMaster();
            DisplayForms.ViewForm(frm);
        }

        private void ProcurementMainMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                DisplayForms.ViewFormDialog(login);
            }
        }

        private void barButtonItem29_ItemClick(object sender, ItemClickEventArgs e)
        {
            DisplayForms.ViewFormFloat(new CompanySetup());
        }

        private void barButtonItem28_ItemClick(object sender, ItemClickEventArgs e)
        {
            DisplayForms.ViewForm(new MRFMaster());
        }

        private void barButtonItem27_ItemClick(object sender, ItemClickEventArgs e)
        {
            DisplayForms.ViewForm(new MRFMaster());
        }


        private void barButtonItem20_ItemClick(object sender, ItemClickEventArgs e)
        {
            DisplayForms.ViewForm(new  InventoryReport());
        }

        private void barButtonItem33_ItemClick(object sender, ItemClickEventArgs e)
        {
            DisplayForms.ViewForm(new AdjustmentsMaster());
        }

        private void barButtonItem19_ItemClick(object sender, ItemClickEventArgs e)
        {
            DisplayForms.ViewFormDialog(new Connection("proc"));
        }

        private void barButtonItem32_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void barButtonItem32_ItemClick_1(object sender, ItemClickEventArgs e)
        {
            var frm = new StockOutMaster(STOCKOUTTYPE.WASTAGE);
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem34_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockOutMaster(STOCKOUTTYPE.EXPIRED);
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem38_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockOutMaster(STOCKOUTTYPE.RETURNTOSUPPLIER);
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem35_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new ReceiveTransferMaster( );
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem36_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new ReceiveTransferMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem37_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockTransferRequestMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem39_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockTransferRequestMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem40_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockTransferMaster();
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem30_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockOutMaster(STOCKOUTTYPE.WASTAGE);
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem31_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockOutMaster(STOCKOUTTYPE.EXPIRED);
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem41_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockTransferMaster( );
            DisplayForms.ViewForm(frm);
        }

        private void barButtonItem42_ItemClick(object sender, ItemClickEventArgs e)
        {
            var frm = new StockOutMaster(STOCKOUTTYPE.RETURNTOSUPPLIER);
            DisplayForms.ViewForm(frm);
        }
    }
}