using Buzlink.Common.Domain;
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
    public partial class BrowsePR : DevExpress.XtraEditors.XtraForm
    {
        private BranchController branchController = new BranchController(new UCommand());
        private PurchaseRequestController controller  = new PurchaseRequestController(new UCommand());
        public BrowsePR()
        {
            InitializeComponent();
        }

        private void BrowsePR_Load(object sender, EventArgs e)
        {
            dateEdit1.DateTime = DateTime.Today;
            branchEntityBindingSource.DataSource = branchController.FindAll<BranchEntity>("");
        }

        void FindPurchaseRequest()
        {
            gridControl1.DataSource = controller.Where<PurchaseRequestEntity>($"", "");


        }

    }
}