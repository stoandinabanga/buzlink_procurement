using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DataManager;
using DevExpress.XtraEditors;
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
    public partial class PRMaster : DevExpress.XtraEditors.XtraForm
    {
        private int take = 50;
        private int page = 0;
        private int handler = 0;
        public PRMaster()
        {
            InitializeComponent();  
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreatePR();
            DisplayForms.ViewFormFloat(frm);
            loadData();
        }
 

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page = 0;
            loadData();
        }
        void loadData()
        {
            using (var command=new UCommand())
            {
                gridControl1.DataSource = new PurchaseRequestController(command).FindPage($" branchId='{branchComponent1.BranchId}' and Date(TransDate) between '{filterComponent1.FromDate.ToMysqlDate()}' and '{filterComponent1.ToDate.ToMysqlDate()}'", page, take, "TransDate desc");
            }
        }
        void enableControls(PurchaseRequestEntity model)
        {
            var app = AppSettingsManager.GetAppSettingsValue("APPROVAL","PR");
            if (model == null) return;
            //approvalMenu.Visibility =  app   ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
            approvalMenu.Enabled = model.Status == "For Approval";
            cancelMenu.Enabled = model.Status == "For Approval";
            editMenu.Caption = model.Status == "For Approval" ? "Edit" : "View";
            if (!app) approvalMenu.Caption = "Lock";
        }
        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var pr = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
                handler = bandedGridView1.FocusedRowHandle;
                loadItems(pr);
                var frm = new CreatePR(pr, pr.Status == "For Approval" ? ENTRY_TYPE.EDIT : ENTRY_TYPE.VIEW);
                DisplayForms.ViewFormFloat(frm);
                loadData();
                bandedGridView1.FocusedRowHandle = handler;
            }
            catch (Exception ex)
            {
            }
        }

        private void bandedGridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            var pr = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
            loadItems(pr);
        }

        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            var pr = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
            loadItems(pr);
        }

       void  loadItems(PurchaseRequestEntity prmodel)
        {
            if (prmodel == null) return;
            enableControls(prmodel);
            using (var command = new UCommand()) 
            {
                var  controller = new PurchaseRequestController(command);
                prmodel.Items= new BindingList<PurchaseRequestDetailEntity>(controller.FindDetail(prmodel.Id));
            }
        }

        private void PRMaster_Load(object sender, EventArgs e)
        {
            gridView2.BestFitColumns();
            gridView2.OptionsView.ColumnAutoWidth = false;
            branchComponent1.Datasource = globalInfo.user().Branches;
            loadData();
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            print();
        }
        void print()
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as  PurchaseRequestEntity;
                loadItems(model);
                var rpt = new PRRpt();
                rpt.DataSource = new List<PurchaseRequestEntity>() { model };
                Printer.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            cancel();
        }
        void cancel()
        {
            var model = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
            if (model == null) return;
            if (!Msg.ContinueCancelling()) return;
            using (var command = new UCommand())
            {
                model.Status = "Cancelled";
                Transaction.ValidateAndSaveEntity(new PurchaseRequestController(command), model);
                command.Commit();
            }
            enableControls(model);
        }

        private void approvalMenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var app = AppSettingsManager.GetAppSettingsValue("APPROVAL", "PR");
            if (app) Approve();
            else Lock();
            loadData();
        }
        void Approve()
        {
            try
            {
                var pr = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
                var canApproved = CommonFunctions.CanSigned(SignatoryTypes.PR, pr.BranchId);
                if (!canApproved)
                {
                    Msg.Critical("You are not allowed to approve");
                    return;
                }
                loadItems(pr);
                var frm = new CreatePR(pr, ENTRY_TYPE.APPROVAL);
                DisplayForms.ViewFormFloat(frm);
            }
            catch (Exception)
            {
            }
        }
        void Lock()
        {
            var pr = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
            if (pr == null) return;
            if (!Msg.ContinueLocking()) return;
            using (var command = new UCommand())
            {
                pr.Status = "Locked";
                Transaction.ValidateAndSaveEntity(new PurchaseRequestController(command), pr);
                command.Commit();
            }
            enableControls(pr);
        }

        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page -= take;
            if (page < 0) page = 0;
            loadData();
            barHeaderItem1.Caption = (page + 1).ToString();
        }

        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page += take;
            if (page < 0) page = 0;
            loadData();
            if (bandedGridView1.RowCount < take)
            {
                page -= take;
            }
            barHeaderItem1.Caption = (page + 1).ToString();
        }

        private void bandedGridView1_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
               try
            {
                if (e.Column.FieldName != "Status" || e.RowHandle<0) return;
                var status = e.CellValue;
                switch (status)
                {
                    case "Approved":
                        e.Appearance.ForeColor = Color.Green;
                        break;
                    case "Cancelled":
                        e.Appearance.ForeColor = Color.IndianRed;
                        break;
                    case "Declined":
                        e.Appearance.ForeColor = Color.Red;
                        break;
                    default:
                        break;
                }
            }
            catch (Exception)
            {
            }
        }
    }
}