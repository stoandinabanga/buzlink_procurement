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
        public PRMaster()
        {
            InitializeComponent();  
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
            using (var command=new UCommand())
            {
                gridControl1.DataSource = new PurchaseRequestController(command).FindAll();
            }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var pr = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
                loadItems(pr);
                var frm = new CreatePR(pr);
                DisplayForms.ViewFormFloat(frm);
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
                var rpt = new PRRpt();
                rpt.DataSource = new List<PurchaseRequestEntity>() { model };
                Printer.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
        }
    }
}