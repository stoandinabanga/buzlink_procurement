using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using System;
using System.ComponentModel;
using System.Linq;

namespace Buzlink.Procurement.UI
{
    public partial class BrowsePR : DevExpress.XtraEditors.XtraForm
    {
        public delegate void BrowseSelectionHandler(PurchaseRequestEntity PR );
        public event BrowseSelectionHandler OnBrowseSelection;
        public BrowsePR()
        {
            InitializeComponent();
        } 

        void LoadBranch()
        {
            using (var command=new UCommand())
            {
                branchEntityBindingSource.DataSource = new BranchController(command).FindAll(globalInfo.user().Branch.CompanyId);
            }
        }

        private void BrowsePR_Load(object sender, EventArgs e)
        {
            LoadBranch();
        }

        void FindPurchaseRequest()
        {
            try
            {
                using (var command=new UCommand())
                {
                    var controller = new PurchaseRequestController(command);
                    gridControl1.DataSource =  controller.FindPRForCanvass(globalInfo.user().Branch.BranchId);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FindPurchaseRequest();
        }

        private void branch_EditValueChanged(object sender, EventArgs e)
        {
            FindPurchaseRequest();
        }

        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            FindPurchaseRequest();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            selectItem();
        }

        void loadItem()
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
                using (var command = new UCommand())
                {
                    var controller = new PurchaseRequestController(command);
                    model.Items =  new BindingList<PurchaseRequestDetailEntity>(controller.FindPRForCanvassDetail(model.Id)) ;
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
                var model = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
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
            FindPurchaseRequest();
        }
    }
}