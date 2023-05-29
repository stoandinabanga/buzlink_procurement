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
    public partial class StockOutMaster : DevExpress.XtraEditors.XtraForm
    {
        private STOCKOUTTYPE type;
        private int take = 50;
        private int page = 0;
        public StockOutMaster(STOCKOUTTYPE type)
        {
            InitializeComponent();
            this.type = type;
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateStockOut(type);
            DisplayForms.ViewFormFloat(frm);
        }

        
        private void bandedGridView1_Click(object sender, EventArgs e)
        {

        }

        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            try
            {
                if (bandedGridView1.RowCount == 0) return;
                var model = bandedGridView1.GetFocusedRow() as StockOutEntity;
                if (model == null) return;
                loadItems(model);
            }
            catch (Exception ex)
            {

            }
        }

        private void gridView2_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            try
            {
                if (bandedGridView1.RowCount == 0) return;
                var model = bandedGridView1.GetFocusedRow() as StockOutEntity;
                if (model == null) return;
                loadItems(model);
            }
            catch (Exception ex)
            {
 
            }
        }
        void enableControls(StockOutEntity model)
        {
            var app = AppSettingsManager.GetAppSettingsValue("APPROVAL", AppSettingRole.APPROVAL_STOCKOUT.DESCRIPTION);
            if (model == null) return;
            //approvalMenu.Visibility =  app   ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
            approvalMenu.Enabled = model.Status == "For Approval";
            cancelmenu.Enabled = model.Status == "For Approval";
            editMenu.Caption = model.Status == "For Approval" ? "Edit" : "View";
            if (!app) approvalMenu.Caption = "Lock";
        }
        void loadItems(StockOutEntity model)
        {
            try
            {
              
                if (model == null) return;
                enableControls(model);
                using (var command = new UCommand())
                {
                    var controller = new StockOutController(command);
                    model.Items = new BindingList<StockOutDetailEntity>(controller.FindDetail(model.Id));
                }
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
            var model = bandedGridView1.GetFocusedRow() as StockOutEntity;
            if (model == null) return;
            if (!Msg.ContinueCancelling()) return;
            using (var command = new UCommand())
            {
                var controller = new StockOutController(command);
                controller.Cancel(model);
                command.Commit();
            }
            enableControls(model);
        }
        private void barButtonItem4_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page = 0;
            loadData();
        }

        void loadData()
        {
            try
            {
                using (var command = new UCommand())
                {
                    gridControl1.DataSource = new StockOutController(command).FindPage($"StockOutType='{(int)type}' and branchId='{branchComponent1.BranchId}' and Date(TransDate) between '{filterComponent1.FromDate.ToMysqlDate()}' and '{filterComponent1.ToDate.ToMysqlDate()}'", page, take, "TransDate desc");
                }
            }
            catch (Exception)
            {
            }
        }
        private void StockOutMaster_Load(object sender, EventArgs e)
        {
            branchComponent1.Datasource = globalInfo.user().Branches;
            branchComponent1.BranchId = globalInfo.user().Branch.Id;
            loadData();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as StockOutEntity;
                if (model == null) return;
                int handler = bandedGridView1.FocusedRowHandle;
                var frm = new CreateStockOut(type, model, model.Status == "For Approval" ? ENTRY_TYPE.EDIT : ENTRY_TYPE.VIEW);
                DisplayForms.ViewFormFloat(frm);
                loadData();
                bandedGridView1.FocusedRowHandle=handler;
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
                var model = bandedGridView1.GetFocusedRow() as StockOutEntity;
                if (model == null) return;
                loadItems(model);
                var rpt = new StockoutRpt();
                rpt.DataSource = new List<StockOutEntity>() { model };
                Printer.PrintReport(rpt);

            }
            catch (Exception ex)
            {
            }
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

        private void approvalMenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var app = AppSettingsManager.GetAppSettingsValue("APPROVAL", AppSettingRole.APPROVAL_STOCKOUT.DESCRIPTION);
            if (app) Approve();
            else Lock();
        }
        void Approve()
        {
            try
            {
                var pr = bandedGridView1.GetFocusedRow() as StockOutEntity;
                if (pr == null) return;
                int handler = bandedGridView1.FocusedRowHandle;
                var canApproved = CommonFunctions.CanSigned(SignatoryTypes.StockOut, pr.BranchId);
                if (!canApproved)
                {
                    Msg.Critical("You are not allowed to approve");
                    return;
                }
                loadItems(pr);
                var frm = new CreateStockOut(type, pr, ENTRY_TYPE.APPROVAL);
                DisplayForms.ViewFormFloat(frm);
                loadData();
                bandedGridView1.FocusedRowHandle = handler;
            }
            catch (Exception)
            {
            }
        }
        void Lock()
        {
            var pr = bandedGridView1.GetFocusedRow() as StockOutEntity;
            if (pr == null) return;
            if (!Msg.ContinueLocking()) return;
            using (var command = new UCommand())
            {
                var controller = new StockOutController(command);
                pr.Status = "Locked";
                controller.Lock(pr);
                command.Commit();
            }
            enableControls(pr);
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            ExcelExporter.Export(gridControl1, "stockout");
        }
    }
}