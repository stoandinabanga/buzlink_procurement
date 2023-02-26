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
    public partial class PRMaster : DevExpress.XtraEditors.XtraForm
    {
        private PurchaseRequestController controller;
        public PRMaster()
        {
            InitializeComponent();
            controller = new PurchaseRequestController(new UCommand());
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreatePR();
            DisplayForms.ViewFormFloat(frm);

        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            loadData();
        }
        void loadData()
        {
            controller = new PurchaseRequestController(new UCommand());
            gridControl1.DataSource = controller.FindAll<PurchaseRequestEntity>("");
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            controller = new PurchaseRequestController(new UCommand());
            var pr = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
            controller.LoadItems(pr);
            var frm = new CreatePR(pr);
            DisplayForms.ViewFormFloat(frm);
        }

        private void bandedGridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            controller = new PurchaseRequestController(new UCommand());
            var pr = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
            controller.LoadItems(pr);
        }

        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            controller = new PurchaseRequestController(new UCommand());
            var pr = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
            controller.LoadItems(pr);
        }

        private void PRMaster_Load(object sender, EventArgs e)
        {
            gridView2.BestFitColumns();
            gridView2.OptionsView.ColumnAutoWidth = false;
        }
    }
}