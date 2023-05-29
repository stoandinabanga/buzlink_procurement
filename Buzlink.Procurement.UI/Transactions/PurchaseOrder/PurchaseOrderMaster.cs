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
    public partial class PurchaseOrderMaster : DevExpress.XtraEditors.XtraForm
    {

        private int take = 50;
        private int page = 0;
        public PurchaseOrderMaster()
        {
            InitializeComponent();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreatePurchaseOrder();
            DisplayForms.ViewFormFloat(frm);
            loadData();
        }

        void loadData() 
        {
            using (var command=new UCommand())
            {
                var Controller = new PurchaseOrderController(command);
                gridControl1.DataSource = Controller.FindPage($" branchId='{branchComponent1.BranchId}' and Date(TransDate) between '{filterComponent1.FromDate.ToMysqlDate()}' and '{filterComponent1.ToDate.ToMysqlDate()}'", page, take, "TransDate desc");
            }
        }
        void LoadItems()
        {
            var model = bandedGridView1.GetFocusedRow() as PurchaseOrderEntity;
            enableControls(model);
            using (var command = new UCommand())
            {
                var Controller = new PurchaseOrderController(command);
                model.Items =  new BindingList<PurchaseOrderDetailEntity>(Controller.FindDetail(model.Id));
            }
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page = 0;
            loadData();
        }

        private void bandedGridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            LoadItems();
        }

        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            LoadItems();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var handler = bandedGridView1.FocusedRowHandle;
                var pr = bandedGridView1.GetFocusedRow() as PurchaseOrderEntity;
                LoadItems();
                var frm = new CreatePurchaseOrder(pr, pr.Status == "For Approval" ? ENTRY_TYPE.EDIT : ENTRY_TYPE.VIEW);
                DisplayForms.ViewFormFloat(frm);
                loadData();
                bandedGridView1.FocusedRowHandle = handler;
            }
            catch (Exception ex)
            {
            } 
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            print();
        }
        void print()
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as PurchaseOrderEntity;
                LoadItems();
                var rpt = new PORpt();
                rpt.DataSource = new List<PurchaseOrderEntity>() { model };
                Printer.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
    }
        void enableControls(PurchaseOrderEntity model)
        {
            var app = AppSettingsManager.GetAppSettingsValue("APPROVAL", "PO");
            if (model == null) return;
            //approvalMenu.Visibility =  app   ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
            approvalMenu.Enabled = model.Status == "For Approval";
            cancelmenu.Enabled = model.Status == "For Approval";
            closepomenu.Enabled = model.Status == "Approved" || model.Status=="Locked" || model.Status=="Active";
            editmenu.Caption = model.Status == "For Approval" ? "Edit" : "View";
            if (!app) approvalMenu.Caption = "Lock";
        }
        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as PurchaseOrderEntity;
                if(model.Status=="Approved" || model.Status=="Locked" || model.Status=="Active")
                {
                    if (!Msg.MessageWhat("Are you sure you want to close this PO?")) return;
                    using (var command = new UCommand())
                    {
                        var controller = new PurchaseOrderController(command);
                        model.IsOpen = false;
                        Transaction.ValidateAndSaveEntity(controller, model);
                        command.Commit();
                    }
                    enableControls(model);

                }
                else Msg.Critical($"Cannot Close po with status {model.Status}");
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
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

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            cancel();
        }
        void cancel()
        {
            var pr = bandedGridView1.GetFocusedRow() as PurchaseOrderEntity;
            if (pr == null) return;
            if (!Msg.ContinueCancelling()) return;
            using (var command = new UCommand())
            {
                var controller=new   PurchaseOrderController(command);
                pr.Status = "Cancelled";
                Transaction.ValidateAndSaveEntity(controller, pr);
                command.Commit();
            }
            enableControls(pr);
        }

        private void PurchaseOrderMaster_Load(object sender, EventArgs e)
        {
            branchComponent1.Datasource = globalInfo.user().Branches;
            branchComponent1.BranchId = globalInfo.user().Branch.Id;
            loadData();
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

        private void approvalMenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var handler = bandedGridView1.FocusedRowHandle;
            var app = AppSettingsManager.GetAppSettingsValue("APPROVAL", "PO");
            if (app) Approve();
            else Lock();
           bandedGridView1.FocusedRowHandle = handler;

        }
        void Approve()
        {
            try
            {
                var pr = bandedGridView1.GetFocusedRow() as PurchaseOrderEntity;
                if (pr == null) return;
                int handler = bandedGridView1.FocusedRowHandle;
                var canApproved = CommonFunctions.CanSigned(SignatoryTypes.PO, pr.BranchId);
                if (!canApproved)
                {
                    Msg.Critical("You are not allowed to approve");
                    return;
                }
                LoadItems();
                var frm = new CreatePurchaseOrder(pr, ENTRY_TYPE.APPROVAL);
                DisplayForms.ViewFormFloat(frm);
                loadData();
                enableControls(pr);
                bandedGridView1.FocusedRowHandle = handler;
            }
            catch (Exception)
            {
            }
        }
        void Lock()
        {
            var pr = bandedGridView1.GetFocusedRow() as PurchaseOrderEntity;
            if (pr == null) return;
            if (!Msg.ContinueLocking()) return;
            using (var command = new UCommand())
            {
                pr.Status = "Locked";
                Transaction.ValidateAndSaveEntity(new PurchaseOrderController(command), pr);
                command.Commit();
            }
            enableControls(pr);
        }

        private void exportmenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            ExcelExporter.Export(gridControl1, "PO");
        }
    }
}