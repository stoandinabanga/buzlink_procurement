using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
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
        public StockTransferMaster( )
        {
            InitializeComponent();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateStockTransfer();
            DisplayForms.ViewFormFloat(frm);
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (var command = new UCommand())
            {
                var controller = new StockTransferController(command);
                gridControl1.DataSource = controller.FindAll();
            }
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

        void UpdateStatus(StockTransferEntity model, STOCKOUTSTATUS status)
        {
            try
            {
                if (model.Id == "") return;
                if (!Msg.ContinueApproving()) return;
                using (var command = new UCommand())
                {
                    var controller = new  StockTransferController(command);
                    model.Status = Enum.GetName(typeof(STOCKINSTATUS), status);
                    controller.UpdateStatus(model);
                    command.Commit();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }

        void Cancel()
        {
            try
            {
                if (bandedGridView1.RowCount == 0) return;
                var model = bandedGridView1.GetFocusedRow() as StockTransferEntity;
                if (!Msg.ContinueCancelling()) return;
                if (model.Status != "For Approval")
                    Msg.Critical("Only for approval transaction can be cancelled");
                UpdateStatus(model, STOCKOUTSTATUS.Cancelled);
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Cancel();
        }

        private void barButtonItem4_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (var command = new UCommand())
            {
                var controller = new StockTransferController(command);
                gridControl1.DataSource = controller.FindAll();
            }
        }

        private void StockOutMaster_Load(object sender, EventArgs e)
        {

        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as  StockTransferEntity;
                var frm = new CreateStockTransfer(model);
                DisplayForms.ViewFormFloat(frm);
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
                var rpt = new StockoutRpt();
                rpt.DataSource = new List<StockTransferEntity>() { model };
                Library.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
        }
    }
}