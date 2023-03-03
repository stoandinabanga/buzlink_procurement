using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI 
{
    public partial class BrowsePR : DevExpress.XtraEditors.XtraForm
    {
        internal PurchaseRequestEntity model;
        public BrowsePR()
        {
            InitializeComponent();
        }

        void LoadBranch()
        {
            using (var command=new UCommand())
            {
                branchEntityBindingSource.DataSource = new BranchController(command).FindAll();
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
                    string branchId = checkEdit1.Checked ? "%" :(string) branch.EditValue;
                    if (string.IsNullOrEmpty(branchId)) branchId = "%";
                    gridControl1.DataSource = new PurchaseRequestController(command).BrowseApprovedPR(branchId);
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

            DialogResult = DialogResult.OK;

        }

        void loadItem()
        {
            try
            {
                using (var command = new UCommand())
                {
                    model = bandedGridView1.GetFocusedRow() as PurchaseRequestEntity;
                    var controller = new PurchaseRequestController(command);
                    controller.LoadItems(model);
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

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FindPurchaseRequest();
        }
    }
}