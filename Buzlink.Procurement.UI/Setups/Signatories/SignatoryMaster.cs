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
    public partial class SignatoryMaster : DevExpress.XtraEditors.XtraForm
    {
        public SignatoryMaster()
        {
            InitializeComponent();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var frm = new CreateSignatory();
                DisplayForms.ViewFormFloat(frm);
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (bandedGridView1.RowCount == 0) return;
                var model = bandedGridView1.GetFocusedRow() as SignatoryEntity;
                var frm = new CreateSignatory(model);
                DisplayForms.ViewFormFloat(frm);
            }
            catch (Exception ex)
            {
            }
        }

        void FindRecord()
        {
            using (var command=new UCommand())
            {
                 var controller = new SignatoryController(command);
                 gridControl2.DataSource = controller.FindAll();
            }
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FindRecord();
        }

        private void SuppliersMaster_Load(object sender, EventArgs e)
        {
            FindRecord();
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

        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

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
                var model = bandedGridView1.GetFocusedRow() as SignatoryEntity;
                using (var command = new UCommand())
                {
                    var controller = new SignatoryController(command);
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
            ExcelExporter.Export(gridControl2, "signatory");
        }
    }
}