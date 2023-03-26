using Buzlink.Procurement.Business;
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
    public partial class InventoryReport : DevExpress.XtraEditors.XtraForm
    {
        public InventoryReport()
        {
            InitializeComponent();
        }


      
        private void InventoryReport_Load(object sender, EventArgs e)
        {
            LoadInitialData();
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            LoadInventory();
        }

        void LoadInventory()
        {
            using (var command=new UCommand())
            {
                var controller = new InventoryController(command);
                if(string.IsNullOrWhiteSpace(branch.EditValue.ToStringObject()) || checkEdit1.Checked)
                {
                    gridControl1.DataSource = controller.FindAll();
                }
                else if(!string.IsNullOrWhiteSpace(branch.EditValue.ToStringObject()))
                {
                    gridControl1.DataSource = controller.FindByBranch(branch.EditValue.ToStringObject());
                }
                else
                {
                    Msg.Inform("Select Branch first.");
                }
            }
        }
        void LoadInitialData()
        {
            using (var command = new UCommand())
            {
                branch.Properties.DataSource = DataManager.globalInfo.Branches;
                branch.EditValue = globalInfo.user().Branch.BranchId;
                //branch.Enabled = true;
            }
        }


    }
}