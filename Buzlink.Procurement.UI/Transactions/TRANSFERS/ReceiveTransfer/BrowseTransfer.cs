using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using System;
using System.ComponentModel;
using System.Linq;

namespace Buzlink.Procurement.UI
{
    //TODO stored is not yet setup
    public partial class BrowseTransfer  : DevExpress.XtraEditors.XtraForm
    {
        public delegate void BrowseSelectionHandler( StockTransferEntity transfer);
        public event BrowseSelectionHandler OnBrowseSelection;
        public BrowseTransfer() 
        {
            InitializeComponent();
        } 
          
        void LoadData()
        {
            try
            {
                using (var command=new UCommand())
                {
                    var controller = new StockTransferController(command);
                    gridControl1.DataSource =  controller.FindForStockTransferReceiving( branchComponent1.BranchId);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LoadData();
        }

        private void branch_EditValueChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            selectItem();
        }

        void loadItem()
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as StockTransferEntity;
                using (var command = new UCommand())
                {
                    var controller = new StockTransferController(command);
                    model.Items = new  BindingList<StockTransferDetailEntity>(controller.FindForStockTransferReceivingDetail(model.Id)) ;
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
                var model = bandedGridView1.GetFocusedRow() as StockTransferEntity;
                if (model.Items.Count == 0)
                {
                    Msg.Critical("Select item first");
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
            LoadData();
        }

        private void BrowseTransfer_Load(object sender, EventArgs e)
        {
            branchComponent1.Datasource = globalInfo.user().Branches;
        }
    }
}