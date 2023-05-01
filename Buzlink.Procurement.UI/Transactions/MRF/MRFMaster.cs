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
    public partial class MRFMaster : DevExpress.XtraEditors.XtraForm
    {
        public MRFMaster()
        {
            InitializeComponent();
        }
        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateMRF();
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
                gridControl1.DataSource = new  MaterialRequestController(command).FindAll();
            }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var pr = bandedGridView1.GetFocusedRow() as  MaterialRequestEntity;
                loadItems(pr);
                var frm = new CreateMRF(pr,ENTRY_TYPE.EDIT);
                DisplayForms.ViewFormFloat(frm);
            }
            catch (Exception ex)
            {
            }
        }

        private void bandedGridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            var pr = bandedGridView1.GetFocusedRow() as MaterialRequestEntity;
            loadItems(pr);
        }

        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            var pr = bandedGridView1.GetFocusedRow() as MaterialRequestEntity;
            loadItems(pr);
        } 

       void  loadItems(MaterialRequestEntity prmodel)
        { 
            enableControls(prmodel);
            using (var command = new UCommand()) 
            {
                var  controller = new MaterialRequestController(command);
                prmodel.Items = new BindingList<MaterialRequestDetailEntity>(controller.FindDetail(prmodel.Id));
            }
        }

        void enableControls(MaterialRequestEntity model)
        {
            if (model == null) return;
            approvalMenu.Enabled = !(model.Status == "Approved" );
            barButtonItem5.Enabled = !(model.Status == "Approved" );
            editMenu.Caption = model.Status == "Approved" ? "View" : "Edit";
        }
        private void PRMaster_Load(object sender, EventArgs e)
        {
            gridView2.BestFitColumns();
            gridView2.OptionsView.ColumnAutoWidth = false;
        }
        private void gridControl1_Click(object sender, EventArgs e)
        {
        }

        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var pr = bandedGridView1.GetFocusedRow() as MaterialRequestEntity;
                loadItems(pr);
                var frm = new CreateMRF(pr, ENTRY_TYPE.APPROVAL);
                DisplayForms.ViewFormFloat(frm);
            }
            catch (Exception ex)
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
                var model = bandedGridView1.GetFocusedRow() as MaterialRequestEntity;
                var rpt = new MRFRpt();
                rpt.DataSource = new List<MaterialRequestEntity>() { model };
                Printer.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            ExcelExporter.Export(gridControl1,"MRF");
        }
    }
}