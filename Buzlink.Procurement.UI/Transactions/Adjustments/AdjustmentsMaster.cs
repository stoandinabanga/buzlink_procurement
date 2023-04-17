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
        private int page=0;
        private int take = 50;
        public AdjustmentsMaster()
        {
            InitializeComponent();
        }

        void LoadInitialData()
        {
            using (var command = new UCommand())
            {
                branch.Properties.DataSource = DataManager.globalInfo.CompanyBranches;
                branch.EditValue = globalInfo.user().Branch.Id;
            }
        }

        private void AdjustmentsMaster_Load(object sender, EventArgs e)
        {
            LoadInitialData();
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
                var branchId = checkEdit1.Checked || string.IsNullOrWhiteSpace(branch.EditValue.ToString()) ? "%" : branch.EditValue.ToString();
                var data = new StockAdjustmentController(command).FindPage(page,take, branchId);
                gridControl2.DataSource = data;
                if (bandedGridView1.RowCount < take)
                {
                    page -= take;
                    barHeaderItem1.Caption = (int.Parse(barHeaderItem1.Caption) - 1).ToString();
                }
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

        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page -= take;
            barHeaderItem1.Caption =  ((int)(page / take) + 1).ToString();
            if (page < 0) {
                page = 0;
                barHeaderItem1.Caption = "1";
            }
            FindAll();
        }

        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page += take;
            barHeaderItem1.Caption = (int.Parse(barHeaderItem1.Caption) + 1).ToString();
            FindAll();
        }
    }
}