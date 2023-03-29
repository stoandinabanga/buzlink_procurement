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
    public partial class CreateAdjustment : DevExpress.XtraEditors.XtraForm
    {
        private StockAdjustmentEntity model;
        public CreateAdjustment()
        {
            InitializeComponent();
            clear();
        }
          public CreateAdjustment(StockAdjustmentEntity model)
        {
            InitializeComponent();
            clear();
            this.model = model;

            barButtonItem5.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            barButtonItem1.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;

            branch.EditValue = model.BranchId;
            codeLk .EditValue = model.ItemId;
            ItemNameLk .EditValue = model.ItemId;
            spinEdit1.EditValue = model.Qty;
            UoMLk.EditValue = model.UoM;
            remarks.Text = model.Remarks;


        }

        double GetCurrentSystemInventory(string ItemId )
        {
            using (var command=new UCommand())
            {
              return new InventoryController(command).GetCurrentInventory(ItemId);
            }
        }

        void clear()
        {
            try
            {
                model = new StockAdjustmentEntity();
                codeLk.Properties.DataSource = globalInfo.Items();
                ItemNameLk.Properties.DataSource = globalInfo.Items();
                branch.Properties.DataSource = globalInfo.Branches();
                branch.EditValue = globalInfo.user().Branch.BranchId;
                remarks.Text = "";
                branch.Enabled = true;

                using (var command = new UCommand())
                {
                    reference.Text = new StockAdjustmentController(command).GetReference();
                    transDate.DateTime = command.repository.GetServerDate();
                }
                barButtonItem5.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                barButtonItem1.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            }
            catch (Exception ex)
            {
            }
        }
        bool validation()
        {
           if (string.IsNullOrWhiteSpace(branch.EditValue.ToStringObject()))
            {
                Msg.Critical("Select branch");
                return false;
            }


            else if (string.IsNullOrWhiteSpace(codeLk.Text))
            {
                Msg.Critical("Select Item First");
                return false;
            }
            else if (string.IsNullOrWhiteSpace(ItemNameLk.Text))
            {
                Msg.Critical("Select Item First");
                return false;
            }
            else if (spinEdit1.Value == 0)
            {
                Msg.Critical("Invalid quantity");
                return false;
            }
            else if (string.IsNullOrWhiteSpace(UoMLk.Text))
            {
                Msg.Critical("Invalid Unit");
                return false;
            }

            else if (string.IsNullOrWhiteSpace(remarks.Text))
            {
                Msg.Critical("Enter Remarks");
                return false;
            }

            return true;
        }

        void save()
        {
            if (!validation()) return;
            if (!Msg.ContinueSaving()) return;
            model.TransDate = transDate.DateTime;
            model.Reference = reference.Text;
            model.BranchId = branch.EditValue.ToStringObject();
            model.BranchName = branch.Text;
            model.ItemCode = codeLk.Text;
            model.ItemName = ItemNameLk.Text;
            model.ItemId = codeLk.EditValue.ToStringObject();
            model.Qty = (double)spinEdit1.Value;
            model.UoM = UoMLk.Text;


            using (var command=new UCommand())
            {
                Transaction.ValidateAndSaveEntity(new StockAdjustmentController(command), model);
                if (command.Commit()) clear();
            }

        }
        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }

        private void CreateAdjustment_Load(object sender, EventArgs e)
        {
            
        }

        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            ReloadData();
        }

        void ReloadData()
        {
            using (var command = new UCommand())
            {
                new ItemMasterManager(command).Load();
                new BranchManager(command).Load();
            }
        }

        private void spinEdit1_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(UoMLk.Text)) return;
                model.Converted = UnitConverter.ToBase((double)spinEdit1.Value, model.ConversionFactor);
            }
            catch (Exception ex)
            {
            }
        }

        void loadPacking(ItemMasterEntity item)
        {
            using (var command=new UCommand())
            {
                var packings = new PackingController(command).FindDetail(item.Id);
                UoMLk.Properties.DataSource = packings;

            }
        }

        private void codeLk_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (!codeLk.IsEditorActive) return;
                ItemNameLk.EditValue = codeLk.EditValue;
                loadPacking((sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity);
               var inventory= GetCurrentSystemInventory(ItemNameLk.EditValue.ToStringObject());
            }
            catch (Exception ex)
            {
            }
        }

        private void ItemNameLk_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (!ItemNameLk.IsEditorActive) return;
                codeLk.EditValue = ItemNameLk.EditValue;
                loadPacking((sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity);
                var inventory = GetCurrentSystemInventory(ItemNameLk.EditValue.ToStringObject());
            }
            catch (Exception ex)
            {
            }
        }

        private void UoMLk_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(UoMLk.Text)) return;
                var packControl = (sender as LookUpEdit);
                var pack = packControl.GetSelectedDataRow() as PackingEntity;

                model.ConversionFactor = pack.Qty;
                model.Converted = UnitConverter.ToBase((double)spinEdit1.Value, pack.Qty);
                var ds =  packControl.Properties.DataSource as List<PackingEntity> ;
                model.BaseUoM = ds?.FirstOrDefault(x=>x.isBase==true)?.UoM ?? "";
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            clear();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            if (!Msg.ContinueCancelling()) return;
            using (var command=new UCommand())
            {
                model.Status = "Cancelled";
                command.repository.Update(model);
                command.Commit();
            }
        }
    }
}