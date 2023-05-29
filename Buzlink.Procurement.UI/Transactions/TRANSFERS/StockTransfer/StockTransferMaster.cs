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
    public partial class StockTransferMaster   : DevExpress.XtraEditors.XtraForm
    {
        private int take = 50;
        private int page = 0;
        public StockTransferMaster( )
        {
            InitializeComponent();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateStockTransfer();
            DisplayForms.ViewFormFloat(frm);
            loadData();
        }
        void FindDetail(StockTransferEntity model)
        {
            try
            {
                using (var command = new UCommand())
                {
                    var controller = new StockTransferController(command);
                    model.Items = new BindingList<StockTransferDetailEntity>(controller.FindDetail(model.Id));
                }
            }
            catch (Exception ex)
            {
            }

        }
        private void bandedGridView1_Click(object sender, EventArgs e)
        {

        }

        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            try
            {
                if (bandedGridView1.RowCount == 0) return;
                var model = bandedGridView1.GetFocusedRow() as StockTransferEntity;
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
                var model = bandedGridView1.GetFocusedRow() as StockTransferEntity;
                if (model == null) return;
                loadItems(model);
            }
            catch (Exception ex)
            {
 
            }
        }
        void loadItems(StockTransferEntity model)
        {
            try
            {
                if (model == null) return;
                enableControls(model);
                using (var command = new UCommand())
                {
                    var controller = new StockTransferController(command);
                    model.Items = new BindingList<StockTransferDetailEntity>(controller.FindDetail(model.Id));
                }
            }
            catch (Exception ex)
            {
            }
        }

        void enableControls(StockTransferEntity model)
        {
            var app = AppSettingsManager.GetAppSettingsValue("APPROVAL", AppSettingRole.APPROVAL_STOCK_TRANSFER.DESCRIPTION);
            if (model == null) return;
            //approvalMenu.Visibility =  app   ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
            approvalMenu.Enabled = model.Status == "For Approval";
            cancelmenu.Enabled = model.Status == "For Approval";
            editMenu.Caption = model.Status == "For Approval" ? "Edit" : "View";
            if (!app) approvalMenu.Caption = "Lock";
        }

        void cancel()
        {
            var model = bandedGridView1.GetFocusedRow() as StockTransferEntity;
            if (model == null) return;
            if (!Msg.ContinueCancelling()) return;
            using (var command = new UCommand())
            {
                var controller = new StockTransferController(command);
                controller.Cancel(model);
                command.Commit();
            }
            enableControls(model);
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            cancel();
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
                    gridControl1.DataSource = new StockTransferController(command).FindPage($"{nameof(StockTransferEntity.FromBranchId)}='{branchComponent1.BranchId}' and Date(TransDate) between '{filterComponent1.FromDate.ToMysqlDate()}' and '{filterComponent1.ToDate.ToMysqlDate()}'", page, take, "TransDate desc");
                }
            }
            catch (Exception)
            {
            }
        }
        private void StockOutMaster_Load(object sender, EventArgs e)
        {
            branchComponent1.Datasource = globalInfo.user().Branches;
            loadData();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as StockTransferEntity;
                if (model == null) return;
                loadItems(model);
                int handler = bandedGridView1.FocusedRowHandle;
                var frm = new CreateStockTransfer(model, model.Status == "For Approval" ? ENTRY_TYPE.EDIT : ENTRY_TYPE.VIEW);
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
                var model = bandedGridView1.GetFocusedRow() as StockTransferEntity;
                if (model == null) return;
                loadItems(model);
                var rpt = new StockTransferRpt();
                rpt.DataSource = new List<StockTransferEntity>() { model };
                Printer.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
        }
        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var app = AppSettingsManager.GetAppSettingsValue("APPROVAL", AppSettingRole.APPROVAL_STOCK_TRANSFER.DESCRIPTION);
            if (app) Approve();
            else Lock();
        }
        void Approve()
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as StockTransferEntity;
                if (model == null) return;
                int handler = bandedGridView1.FocusedRowHandle;
                var canApproved = CommonFunctions.CanSigned(SignatoryTypes.StockTransfer, model.FromBranchId);
                if (!canApproved)
                {
                    Msg.Critical("You are not allowed to approve");
                    return;
                }
                loadItems(model);
                var frm = new CreateStockTransfer(model, ENTRY_TYPE.APPROVAL);
                DisplayForms.ViewFormFloat(frm);
                loadData();
                bandedGridView1.FocusedRowHandle=handler;
            }
            catch (Exception)
            {
            }
        }
        void Lock()
        {
            var pr = bandedGridView1.GetFocusedRow() as StockTransferEntity;
            if (pr == null) return;
            if (!Msg.ContinueLocking()) return;
            using (var command = new UCommand())
            {
                var controller = new StockTransferController(command);
                controller.Lock(pr);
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

        private void branchComponent1_OnBrachSelection(BranchEntity branch, bool all)
        {

        }
    }
}