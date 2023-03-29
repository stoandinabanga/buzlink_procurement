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
    public partial class AdjustmentsMaster : DevExpress.XtraEditors.XtraForm
    {
        public AdjustmentsMaster()
        {
            InitializeComponent();
        }

        private void AdjustmentsMaster_Load(object sender, EventArgs e)
        {

        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DisplayForms.ViewFormDialog(new CreateAdjustment());
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FindAll();
        }

        void FindAll()
        {
            using (var command=new UCommand())
            {
                var data = new StockAdjustmentController(command).FindAll();
                gridControl2.DataSource = data;
            }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (bandedGridView1.RowCount == 0) return;
            var model = bandedGridView1.GetFocusedRow() as StockAdjustmentEntity;
            DisplayForms.ViewFormDialog(new CreateAdjustment(model));
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (bandedGridView1.RowCount == 0) return;
            var model = bandedGridView1.GetFocusedRow() as StockAdjustmentEntity;
            if (!Msg.ContinueCancelling()) return;
            using (var command = new UCommand())
            {
                model.Status = "Cancelled";
                command.repository.Update(model);
                command.Commit();
            }
        }

        private void bandedGridView1_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {


        }
    }
}