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
    public partial class SuppliersMaster : DevExpress.XtraEditors.XtraForm
    {
        private SupplierController loader;
        private int pageindex = 0, limit = 60;
        public SuppliersMaster()
        {
            InitializeComponent();
            loader = new SupplierController(new UCommand());
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateSupplier();
            DisplayForms.ViewFormFloat(frm);
        }

        void searchTopWhere(bool all = false)
        {
            string fn = "";
            if (barEditItem1.EditValue != null)
                fn = barEditItem1.EditValue.ToString();

            if (all)
            {
                var res = loader.FindAll<SupplierEntity>("");
                gridControl1.DataSource = res;
            }
            else if (string.IsNullOrWhiteSpace(fn))
            {
                var res = loader.Where<ItemMasterEntity>(pageindex - 1, limit);
                gridControl1.DataSource = res;
            }
            else
            {
                var res = loader.Where<ItemMasterEntity>(pageindex - 1, limit, $" description like '%{fn.RSQ()}%' or code like '%{fn.RSQ()}%'", "");
                gridControl1.DataSource = res;
            }
        }


        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            searchTopWhere(false);
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItem12_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            searchTopWhere(true);
        }
    }
}