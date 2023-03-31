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
            bandedGridView1.CollapseAllDetails();
            var pr = bandedGridView1.GetFocusedRow() as CanvassEntity;
            loadItems(pr);
        }

        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            var pr = bandedGridView1.GetFocusedRow() as CanvassEntity;
            loadItems(pr);
        }
        void loadItems(CanvassEntity model)
        {
            using (var command = new UCommand())
            {

                var controller = new CanvassController(command);
                model = controller.FindDetails(model);

                if (model == null) return;

                IS1.Caption = model.Supplier1Name;
                IS2.Caption = model.Supplier2Name;
                IS3.Caption = model.Supplier3Name;
               
                AS1.Caption = model.Supplier1Name;
                AS2.Caption = model.Supplier2Name;
                AS3.Caption = model.Supplier3Name;

                IS1.Visible = !string.IsNullOrWhiteSpace(model.Supplier1Id);
                IS2.Visible = !string.IsNullOrWhiteSpace(model.Supplier2Id);
                IS3.Visible = !string.IsNullOrWhiteSpace(model.Supplier3Id);

                AS1.Visible = !string.IsNullOrWhiteSpace(model.Supplier1Id);
                AS2.Visible = !string.IsNullOrWhiteSpace(model.Supplier2Id);
                AS3.Visible = !string.IsNullOrWhiteSpace(model.Supplier3Id);

            }
        }

        private void bandedGridView3_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            try
            {
                if (e.Column.FieldName == "Supplier1Awarded" && (double)e.CellValue > 0)
                {
                    e.Appearance.BackColor = Color.FromArgb(31, 166, 187);
                    e.Appearance.ForeColor = Color.White;
                    e.Appearance.Font = new Font(e.Appearance.Font.FontFamily, e.Appearance.Font.Size, FontStyle.Bold);
                }
                else if (e.Column.FieldName == "Supplier2Awarded" && (double)e.CellValue > 0)
                {
                    e.Appearance.BackColor = Color.FromArgb(31, 166, 187);
                    e.Appearance.ForeColor = Color.White;
                }

                else if (e.Column.FieldName == "Supplier3Awarded" && (double)e.CellValue > 0)
                {
                    e.Appearance.BackColor = Color.FromArgb(31, 166, 187);
                    e.Appearance.ForeColor = Color.White;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void bandedGridView1_MasterRowExpanded(object sender, DevExpress.XtraGrid.Views.Grid.CustomMasterRowEventArgs e)
        {
        }

        private void bandedGridView1_MasterRowExpanding(object sender, DevExpress.XtraGrid.Views.Grid.MasterRowCanExpandEventArgs e)
        {
            bandedGridView1.CollapseAllDetails();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as CanvassEntity;
                var canvass = new CreateCanvass(model);
                DisplayForms.ViewFormFloat(canvass);
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (bandedGridView1.RowCount == 0) return;
            var model = bandedGridView1.GetFocusedRow() as CanvassEntity;
            if (model == null) return;
            if(DisplayForms.ViewFormDialog(new CanvassAwarding(model)) == DialogResult.OK)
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
                var model = bandedGridView1.GetFocusedRow() as CanvassEntity;
                var rpt = new CanvassRpt();
                rpt.DataSource = new List<CanvassEntity>() { model };
                Library.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem16_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            printQoute();
        }
        void printQoute()
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as CanvassEntity;
                var rpt = new CanvassBlankRpt();
                rpt.DataSource = new List<CanvassEntity>() { model };
                Library.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
        }
    }
}