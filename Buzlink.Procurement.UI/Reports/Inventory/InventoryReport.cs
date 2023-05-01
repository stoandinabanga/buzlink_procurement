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
    public partial class InventoryReport : DevExpress.XtraEditors.XtraForm
    {
        private int take = 50;
        private int currentPage;

        public InventoryReport()
        {
            InitializeComponent();
        }


      
        private void InventoryReport_Load(object sender, EventArgs e)
        {
            LoadInitialData();
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LoadInventory();
        }

        void LoadInventory()
        {
            using (var command=new UCommand())
            {
                var controller = new InventoryController(command);
                var branchId = string.IsNullOrWhiteSpace(branch.EditValue.ToStringObject()) || checkEdit1.Checked ?  "%" : branch.EditValue.ToStringObject();
                gridControl1.DataSource = controller.FindByBranch(branchId);
            }
        }
        void LoadInitialData()
        {
            using (var command = new UCommand())
            {
                branch.Properties.DataSource = DataManager.globalInfo.CompanyBranches;
                branch.EditValue = globalInfo.user().Branch.Id;
                //branch.Enabled = true;
            }
        }

        private void branch_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
        }

        void findStockCard( )
        {
            var detail = bandedGridView1.GetFocusedRow() as InventoryReportModel;
            var branchId = string.IsNullOrWhiteSpace(branch.EditValue.ToStringObject()) || checkEdit1.Checked ? "%" : branch.EditValue.ToStringObject();
            bandedGridView2.ViewCaption = $"{detail.Code} / {detail.Description}";
            bandedGridView2.OptionsView.ShowViewCaption = true;
            using (var command=new UCommand())
            {
                 gridControl2.DataSource= new InventoryController(command).FindStockCard(branchId, detail.ItemId, currentPage, take);
            }
        }

        private void bandedGridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            currentPage = 0;
            findStockCard();
        }

        private void barButtonItem13_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var model = bandedGridView1.GetFocusedRow() as InventoryReportModel;
            //DisplayForms.ViewFormFloat(new )
        }

        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            currentPage = 0;
            findStockCard();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            currentPage -= take;
            if (currentPage <= 0) currentPage = 0;
            findStockCard();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            currentPage += take;
            findStockCard();
            if (bandedGridView2.RowCount < take) currentPage -= take;
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            ExcelExporter.Export(gridControl2, "StockCard");
        }

        private void bandedGridView1_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            try
            {
                if ( e.RowHandle == -1) return;
                if (e.Column.FieldName != "ROP") return;
                var rop =(double) bandedGridView1.GetRowCellValue(e.RowHandle, "ROP");
                var Inventory  = (double) bandedGridView1.GetRowCellValue(e.RowHandle, "Stocks");
                if(Inventory<rop  && rop > 0)
                {
                    //e.Appearance.BackColor = Color.Orange;
                    e.Appearance.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            print();
        }
        void print()
        {
            var br = checkEdit1.Checked || string.IsNullOrWhiteSpace(branch.Text) ? "All Branches" : "Branch: " + branch.Text.ToUpper();
            var report = new InventoryReportRpt(DateTime.Today, br);
            report.DataSource = gridControl1.DataSource;
            Printer.PrintReport(report);
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //TODO Print StockCard

        }
    }
}