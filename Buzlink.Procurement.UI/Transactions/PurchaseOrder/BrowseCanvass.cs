using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using System;
using System.Linq;

namespace Buzlink.Procurement.UI
{
    public partial class BrowseCanvass : DevExpress.XtraEditors.XtraForm
    {
        public delegate void BrowseSelectionHandler(CanvassForPOMainModel Canvass);
        public event BrowseSelectionHandler OnBrowseSelection;
        public BrowseCanvass()
        {
            InitializeComponent();
        } 
          
        void FindOpenCanvass()
        {
            try
            {
                using (var command=new UCommand())
                {
                    var controller = new CanvassController(command);
                    gridControl1.DataSource =  controller.FindCanvassForPOMain( branchComponent1.BranchId);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FindOpenCanvass();
        }

        private void branch_EditValueChanged(object sender, EventArgs e)
        {
            FindOpenCanvass();
        }

        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            FindOpenCanvass();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            selectItem();
        }

        void loadItem()
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as  CanvassForPOMainModel;
                using (var command = new UCommand())
                {
                    var controller = new CanvassController(command);
                    model.Items = controller.FindCanvassDetailForCanvass(branchComponent1.BranchId, model.CanvassId,model.SupplierId) ;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void bandedGridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            loadItem();
        }

        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            loadItem();
        }

        void selectItem()
        {
            try
            {
                if (bandedGridView1.RowCount == 0) return; 
                var model = bandedGridView1.GetFocusedRow() as CanvassForPOMainModel;
                if (model.Items.Count == 0)
                {
                    Msg.Critical("Select PR first");
                    return;
                }
                OnBrowseSelection?.Invoke(model);
            }
            catch (Exception ex)
            {
            }
        }
        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            selectItem();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FindOpenCanvass();
        }

        private void BrowseCanvass_Load(object sender, EventArgs e)
        {
            branchComponent1.Datasource = globalInfo.user().Branches;
        }

        private void branchComponent1_Load(object sender, EventArgs e)
        {
            FindOpenCanvass();
        }
    }
}