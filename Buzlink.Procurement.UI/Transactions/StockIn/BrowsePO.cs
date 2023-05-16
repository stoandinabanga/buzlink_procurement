using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using System;
using System.ComponentModel;
using System.Linq;

namespace Buzlink.Procurement.UI
{
    public partial class BrowsePO : DevExpress.XtraEditors.XtraForm
    {
        public delegate void BrowseSelectionHandler(PurchaseOrderEntity po);
        public event BrowseSelectionHandler OnBrowseSelection;
        public BrowsePO()
        {
            InitializeComponent();
        } 
          
        void FindPO()
        {
            try
            {
                using (var command=new UCommand())
                {
                    var controller = new PurchaseOrderController(command);
                    gridControl1.DataSource =  controller.FindForStockIn(branchComponent1.BranchId);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FindPO();
        }

        private void branch_EditValueChanged(object sender, EventArgs e)
        {
            FindPO();
        }

        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            FindPO();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            selectItem();
        }

        void loadItem()
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as PurchaseOrderEntity;
                using (var command = new UCommand())
                {
                    var controller = new PurchaseOrderController(command);
                    model.Items = new  BindingList<PurchaseOrderDetailEntity>(controller.FindForStockInDetail(branchComponent1.BranchId, model.Id)) ;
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
                var model = bandedGridView1.GetFocusedRow() as PurchaseOrderEntity;
                if (model.Items.Count == 0)
                {
                    Msg.Critical("Select PO first");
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
            FindPO();
        }

        private void BrowsePO_Load(object sender, EventArgs e)
        {
            branchComponent1.Datasource = globalInfo.user().Branches;
        }
    }
}