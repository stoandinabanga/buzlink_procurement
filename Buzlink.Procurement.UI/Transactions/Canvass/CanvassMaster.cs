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
    public partial class CanvassMaster : DevExpress.XtraEditors.XtraForm
    {
        public CanvassMaster()
        {
            InitializeComponent();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var canvass = new CreateCanvass();
            DisplayForms.ViewFormFloat(canvass);

        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            loadData();
        }

        void loadData()
        {
            using (var command = new UCommand())
            {
                gridControl1.DataSource = new CanvassController(command).FindAll();
            }
        }

        private void bandedGridView1_ColumnPositionChanged(object sender, EventArgs e)
        {
            //bandedGridView1.SaveGridLayout("canvass");
        }

        private void barButtonItem15_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //bandedGridView1.RestoreGridLayout("origcanvass");
            //"".RemoveRegistryDeleteSubKeyTree("origcanvass");
            //"".RemoveRegistryDeleteSubKeyTree("canvass");
        }

        private void CanvassMaster_Load(object sender, EventArgs e)
        {
            //bandedGridView1.SaveGridLayout("origcanvass");
            //bandedGridView1.RestoreGridLayout("canvass");
        }

        private void bandedGridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            var pr = bandedGridView1.GetFocusedRow() as CanvassEntity;
            loadItems(pr);
        }

        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            var pr = bandedGridView1.GetFocusedRow() as CanvassEntity;
            loadItems(pr);
        }
        void loadItems(CanvassEntity _model)
        {
            using (var command = new UCommand())
            {
                new CanvassController(command).LoadItems(_model);
            }
        }
    }
}