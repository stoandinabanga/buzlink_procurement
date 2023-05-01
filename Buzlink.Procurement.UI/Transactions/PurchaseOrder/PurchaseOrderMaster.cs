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
    public partial class PurchaseOrderMaster : DevExpress.XtraEditors.XtraForm
    {
        public PurchaseOrderMaster()
        {
            InitializeComponent();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreatePurchaseOrder();
            DisplayForms.ViewFormFloat(frm);
        }

        void FindData()
        {
            using (var command=new UCommand())
            {
                var Controller = new PurchaseOrderController(command);
                gridControl1.DataSource = Controller.FindAll();
            }
        }
        void LoadItems()
        {
            var model = bandedGridView1.GetFocusedRow() as PurchaseOrderEntity;

            using (var command = new UCommand())
            {
                var Controller = new PurchaseOrderController(command);
                model.Items =  new BindingList<PurchaseOrderDetailEntity>(Controller.FindDetail(model.Id));
            }
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FindData();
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
            var model = bandedGridView1.GetFocusedRow() as PurchaseOrderEntity;
            var frm = new CreatePurchaseOrder(model);
            DisplayForms.ViewFormFloat(frm);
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
                var rpt = new PORpt();
                rpt.DataSource = new List<PurchaseOrderEntity>() { model };
                Printer.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
    }

        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (!Msg.MessageWhat("Are you sure you want to close this PO?")) return;
                var model = bandedGridView1.GetFocusedRow() as PurchaseOrderEntity;
                using (var command=new UCommand())
                {
                    model.IsOpen = false;
                    new PurchaseOrderController(command).UpdateStatus(model);
                    command.Commit();
                } 
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }
    }
}