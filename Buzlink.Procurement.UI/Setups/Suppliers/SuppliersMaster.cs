using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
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
    public partial class SuppliersMaster : DevExpress.XtraEditors.XtraForm
    {
        public SuppliersMaster()
        {
            InitializeComponent();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            create();
        }
        void create()
        {
            try
            {
                var frm = new CreateSupplier();
                DisplayForms.ViewFormFloat(frm);
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Edit();
        }
        void Edit()
        {
            try
            {
                if (bandedGridView1.RowCount == 0) return;
                var model = bandedGridView1.GetFocusedRow() as SupplierEntity;
                var frm = new CreateSupplier(model);
                DisplayForms.ViewFormFloat(frm);
            }
            catch (Exception ex)
            {
            }
        }

        void FinSuppliers()
        {
            using (var command=new UCommand())
            {
                 var controller = new SupplierController(command);
                 gridControl2.DataSource = controller.FindAll();
            }
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FinSuppliers();
        }

        private void SuppliersMaster_Load(object sender, EventArgs e)
        {
            FinSuppliers();
        }

        private void bandedGridView1_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {
          try
            {
                GridView  view  = sender as GridView;
                if (e.RowHandle < 0) return;
                var status = view.GetRowCellValue(e.RowHandle, "Status").ToString();
                if (status != "Active")
                {
                    e.Appearance.ForeColor = Color.OrangeRed;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Cancel();
        }
        void Cancel()
        {
            try
            {
                if (!Msg.ContinueCancelling()) return;
                var model = bandedGridView1.GetFocusedRow() as SupplierEntity;
                using (var command = new UCommand())
                {
                    var controller = new SupplierController(command);
                    model.Status = "Cancelled";
                    Transaction.ValidateAndSaveEntity(controller, model);
                    command.Commit();
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            ExcelExporter.Export(gridControl2,"Suppliers");
        }
    }
}