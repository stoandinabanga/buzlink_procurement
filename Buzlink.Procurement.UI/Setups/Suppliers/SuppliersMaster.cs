using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DataManager;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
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
        private int take = 50;
        private int page = 0;
        public delegate void OnAddOrUpdateHandler(SupplierEntity supplier);
        public event OnAddOrUpdateHandler OnAddOrUpdate;

        public SuppliersMaster()
        {
            InitializeComponent();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            create();
        }
        void create()
        {
            try
            {
                var frm = new CreateSupplier();
                frm.OnAddOrUpdate += Frm_OnAddOrUpdate;
                DisplayForms.ViewFormFloat(frm); 
            }
            catch (Exception ex)
            {
            }
        }

        private void Frm_OnAddOrUpdate(SupplierEntity supplier)
        {
            OnAddOrUpdate?.Invoke(supplier);
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Edit();
        }
        void Edit()
        {
            try
            {
               var model = bandedGridView1.GetFocusedRow() as SupplierEntity;
                var frm = new CreateSupplier(model, ENTRY_TYPE.EDIT);
                frm.OnAddOrUpdate += Frm_OnAddOrUpdate;
                DisplayForms.ViewFormFloat(frm);
                enableControls(model);
            }
            catch (Exception ex)
            {
            } 
        }

        void FinSuppliers()
        {
            using (var command=new UCommand())
            {
                 var controller = new SupplierController(command);
                 gridControl2.DataSource = controller.FindPage($"CompanyId='{globalInfo.user().Branch.CompanyId}'",page,take,"TradeName asc");
            }
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FinSuppliers();
        }

        private void SuppliersMaster_Load(object sender, EventArgs e)
        {
            FinSuppliers();
        }

        private void bandedGridView1_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {
          try
            {
                GridView  view  = sender as GridView;
                if (e.RowHandle < 0) return;
                var status = view.GetRowCellValue(e.RowHandle, "Status").ToString();
                if (status != "Active")
                {
                    e.Appearance.ForeColor = Color.OrangeRed;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Cancel();
        }
        void Cancel()
        {
            try
            {
                if (!Msg.ContinueCancelling()) return;
                var model = bandedGridView1.GetFocusedRow() as SupplierEntity;
                using (var command = new UCommand())
                {
                    var controller = new SupplierController(command);
                    model.Status = "Cancelled";
                    Transaction.ValidateAndSaveEntity(controller, model);
                    command.Commit();
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            ExcelExporter.Export(gridControl2,"Suppliers");
        }

        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page += take;
            if (page < 0) page = 0;
            FinSuppliers();
            if (bandedGridView1.RowCount < take)
            {
                page -= take;
            }
            barHeaderItem1.Caption = (page + 1).ToString();
        }

        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page -= take;
            if (page < 0) page = 0;
            FinSuppliers();
            barHeaderItem1.Caption = (page + 1).ToString();
        }
        void enableControls(SupplierEntity model)
        {
            if (model == null) return;
            approvalMenu.Visibility = model.Status == "For Approval"   ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
            cancelmenu.Enabled = model.Status == "For Approval";
            cancelmenu.Caption = model.Status == "Deactivated" ? "Activate" : "Deactivate";
            ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateSupplier));
            if (model.Status == "Deactivated")
            {
                cancelmenu.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonItem10.ImageOptions.SvgImage")));
            }
            else
            {
                cancelmenu.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("barButtonItem5.ImageOptions.SvgImage")));
            }
        }

        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as SupplierEntity;
                if (model.Status != "For Approval")
                {
                    Msg.Critical("Supplier is not for approval");
                    return;
                }
                var frm = new CreateSupplier(model, ENTRY_TYPE.APPROVAL);
                DisplayForms.ViewFormFloat(frm);
                enableControls(model);
            }
            catch (Exception ex)
            {
            }
        }

        private void bandedGridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as SupplierEntity;
                enableControls(model);
            }
            catch (Exception)
            {
            }
        }
    }
}