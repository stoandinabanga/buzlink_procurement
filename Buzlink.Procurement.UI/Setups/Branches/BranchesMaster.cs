using Buzlink.Common.Domain.Entities;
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
            var frm = new CreateBranch(new BranchEntity());
            DisplayForms.ViewFormDialog(frm);
        }
    }
}