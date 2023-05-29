using Buzlink.Common.Domain;
using Buzlink.Extensions;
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
    public partial class ReceiveTransferMaster  : DevExpress.XtraEditors.XtraForm
    {
        private int take = 50;
        private int page = 0;

        public ReceiveTransferMaster()
        {
            InitializeComponent();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateTransferReceving();
            DisplayForms.ViewFormFloat(frm);
            loadData();
        }
        void loadItems(StockTransferReceivingEntity model)
        {
            try
            {
                if (model == null) return;
                enableControls(model);
                using (var command=new UCommand())
                {
                    var controller = new StockTransferReceivingController(command);
                    model.Items =  new BindingList<StockTransferReceivingDetailEntity>(controller.FindDetail(model.Id));
                }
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
                var model = bandedGridView1.GetFocusedRow() as StockTransferReceivingEntity;
                if (model == null) return;
                loadItems(model); 
            }
            catch (Exception ex)
            {
            } 
        }

        
 
      
        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            try
            {
                if (bandedGridView1.RowCount == 0) return;
                loadItems(bandedGridView1.GetFocusedRow() as StockTransferReceivingEntity);
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var pr = bandedGridView1.GetFocusedRow() as StockTransferReceivingEntity;
                if (pr == null) return;
                int handler = bandedGridView1.FocusedRowHandle;
                loadItems(pr);
                var frm = new CreateTransferReceving(pr, pr.Status == "Active" ? ENTRY_TYPE.EDIT : ENTRY_TYPE.VIEW);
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
                var model = bandedGridView1.GetFocusedRow() as StockTransferReceivingEntity;
                var rpt = new StockTransferRRRpt();
                rpt.DataSource = new List<StockTransferReceivingEntity>() { model };
                Printer.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
        }
        void loadData()
        {
            try
            {
                using (var command = new UCommand())
                {
                    gridControl1.DataSource = new StockTransferReceivingController(command).FindPage($"branchId='{branchComponent1.BranchId}' and Date(TransDate) between '{filterComponent1.FromDate.ToMysqlDate()}' and '{filterComponent1.ToDate.ToMysqlDate()}'", page, take, "TransDate desc");
                }
            }
            catch (Exception)
            {
            }
        }
        private void ReceiveTransferMaster_Load(object sender, EventArgs e)
        {
            branchComponent1.Datasource = globalInfo.user().Branches;
            branchComponent1.BranchId = globalInfo.user().Branch.Id;
            loadData();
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

        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page -= take;
            if (page < 0) page = 0;
            loadData();
            barHeaderItem1.Caption = (page + 1).ToString();
        }

        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Lock();
        }
        void Lock()
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as StockTransferReceivingEntity;
                if (model == null) return;
                if (model.Status != "Active") return;
                if (!Msg.ContinueLocking()) return;
                using (var command = new UCommand())
                {
                    var controller = new StockTransferReceivingController(command);
                    controller.Lock(model);
                    command.Commit();
                }
                enableControls(model);
            }
            catch (Exception)
            {
            }
        }
 
        void enableControls(StockTransferReceivingEntity model)
        {
            
            if (model == null) return;
            cancelMenu.Enabled = model.Status == "Active";
            lockmenu.Enabled = model.Status == "Active";
            editMenu.Caption = model.Status == "Active" ? "Edit" : "View";
        }

        private void cancelMenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            cancel();
        }
        void cancel()
        {
            var model = bandedGridView1.GetFocusedRow() as  StockTransferReceivingEntity;
            if (model == null) return;
            if (model.Status != "Active") return;
            if (!Msg.ContinueCancelling()) return;
            using (var command = new UCommand())
            {
                var controller = new StockTransferReceivingController(command);
                controller.Cancel(model);
                command.Commit();
            }
            enableControls(model);
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            ExcelExporter.Export(gridControl1, "transfer_receipt");
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page = 0;
            loadData();
        }

        private void bandedGridView1_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            try
            {
                if (e.Column.FieldName != "Status" || e.RowHandle < 0) return;
                var status = e.CellValue;
                switch (status)
                {
                    case "Active":
                        e.Appearance.ForeColor = Color.Orange;
                        break;
                    case "Locked":
                        e.Appearance.ForeColor = Color.Green;
                        break; 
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