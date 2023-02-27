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
    public partial class WarehouseMaster : DevExpress.XtraEditors.XtraForm
    {
        private WarehouseEntity selectedModel;
        private WarehouseController controller;
        public WarehouseMaster() 
        {
            InitializeComponent();
            controller = new WarehouseController(new UCommand());
        }

        private void barButtonItem2_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateWarehouse();
            DisplayForms.ViewFormDialog(frm);
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateWarehouse( selectedModel);
            DisplayForms.ViewFormDialog(frm);
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            loadWarehouses();
        }

        void loadWarehouses() {
            controller = new WarehouseController(new UCommand());
            var models = controller.FindAll<WarehouseEntity>("");
            gridControl1.DataSource = models;
        }

        private void WarehousesMaster_Load(object sender, EventArgs e)
        {
            loadWarehouses();
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            try
            {
                selectedModel = gridView1.GetFocusedRow() as WarehouseEntity;
            }
            catch (Exception ex)
            {
            }
        } 
    }
}