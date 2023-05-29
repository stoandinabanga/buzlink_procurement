using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI
{
    public partial class BrowseTransferRequest : DevExpress.XtraEditors.XtraForm
    {
        public delegate void FindMRFHandler(StockTransferRequestEntity MRF);
        public event FindMRFHandler OnFindMRF;
        public BrowseTransferRequest()
        {
            InitializeComponent();
        }
        void LoadPerBranch()
        {
            using (var command=new UCommand())
            {
                var controller = new  StockTransferRequestController(command);
                gridControl1.DataSource = controller.FindStockForTransfer(branchComponent1.BranchId);
            }
        }
        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SelectCommand();
        }

        void SelectCommand()
        {
           var data = gridView1.GetFocusedRow() as  StockTransferRequestEntity;
           if(data.Items.Count==0)
            {
                Msg.Critical("Select item first");
                return;
            }
            if (gridView1.RowCount == 0)  return;
            else OnFindMRF?.Invoke(data);
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SelectCommand();
        }

        private void BrowseMRF_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter) SelectCommand();
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LoadPerBranch();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LoadPerBranch();
        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            SelectCommand();
        }

        private void gridView1_Click(object sender, EventArgs e)
        {
        }

        void loadDetail()
        {
            if (gridView1.RowCount == 0) return;
            var model = gridView1.GetFocusedRow() as   StockTransferRequestEntity;
            using (var command=new UCommand())
            {
                var controller = new StockTransferRequestController(command);
                model.Items =    new  BindingList<StockTransferRequestDetailEntity>(controller.FindForPRORStockOutDetail(model.Id));
            }
        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            loadDetail();
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            loadDetail();
        }

        private void BrowseMRF_Load(object sender, EventArgs e)
        {
            branchComponent1.Datasource = globalInfo.user().Branches;
            branchComponent1.BranchId = globalInfo.user().Branch.Id;
        }
    }
}