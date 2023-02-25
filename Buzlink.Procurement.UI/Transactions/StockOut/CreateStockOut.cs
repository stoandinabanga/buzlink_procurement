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
    public partial class CreateStockOut : DevExpress.XtraEditors.XtraForm
    {
        public CreateStockOut()
        {
            InitializeComponent();
        }

        private void checkEdit4_CheckedChanged(object sender, EventArgs e)
        {
            //TODO set branch to destination branch except current User Branch
            //else set to current User Branch
        }

        private void barButtonItem17_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
        }
    }
}