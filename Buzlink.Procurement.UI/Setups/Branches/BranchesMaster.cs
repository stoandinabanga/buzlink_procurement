using Buzlink.Common.Domain;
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
    public partial class BranchesMaster : DevExpress.XtraEditors.XtraForm
    {
        private BranchEntity selectedModel;
        public BranchesMaster()
        {
            InitializeComponent();
        }

        private void barButtonItem2_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateBranch();
            DisplayForms.ViewFormDialog(frm);
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateBranch( selectedModel);
            DisplayForms.ViewFormDialog(frm);
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            loadBranches();
        }

        void loadBranches() {
            using (var command=new UCommand())
            {
                treeList1.DataSource = new BranchController(command).FindByType( globalInfo.user().Branch.CompanyId,"Branch");
            }
        }

        private void BranchesMaster_Load(object sender, EventArgs e)
        {
            loadBranches();
        }

        private void treeList1_FocusedNodeChanged(object sender, DevExpress.XtraTreeList.FocusedNodeChangedEventArgs e)
        {
            try
            {
            
                selectedModel = treeList1.GetFocusedRow() as BranchEntity;
            }
            catch (Exception exc)
            {
            }
        }
    }
}