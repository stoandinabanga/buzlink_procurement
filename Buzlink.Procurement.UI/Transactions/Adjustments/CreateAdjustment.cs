using Buzlink.Common.Domain;
using Buzlink.Extensions;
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
            ActualInvqty.EditValue = model.Qty;
            ActualUoMLk.EditValue = model.UoM;
            remarks.Text = model.Remarks;

        }

        double GetCurrentSystemInventory(string ItemId )
        {
            using (var command=new UCommand(true,false))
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
                branch.EditValue = globalInfo.user().Branch.Id;
                remarks.Text = "";
                branch.Enabled = true;
                barButtonItem5.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                barButtonItem1.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;

                using (var command = new UCommand())
                {
                    reference.Text = new StockAdjustmentController(command).GetReference();
                    transDate.DateTime = command.repository.GetServerDate();
                }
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
            else if (ActualInvqty.Value == 0)
            {
                Msg.Critical("Invalid quantity");
                return false;
            }
            else if (string.IsNullOrWhiteSpace(ActualUoMLk.Text))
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
            var itemModel = codeLk.GetSelectedDataRow() as ItemMasterEntity;
            var factor = ActualUoMLk.GetSelectedDataRow() as PackingEntity;
            var BaseQtyConverted = UnitConverter.ToBase((double)ActualInvqty.Value, factor.Qty);

            model.TransDate = transDate.DateTime;
            model.Reference = reference.Text;
            model.BranchId = branch.EditValue.ToStringObject();
            model.BranchName = branch.Text;
            model.IsActualInventory = ActualInv.Checked;
            model.ItemCode = itemModel.Code;
            model.ItemName = itemModel.Description;
            model.ItemId = itemModel.Id;
            model.Qty = (double)ActualInvqty.Value;
            model.UoM = ActualUoMLk.Text;
            model.ConvertedQty = BaseQtyConverted;
            model.ConvertedUoM = itemModel.UoM;

            if (QtyToAdjust.Checked)
            {
                model.ConversionFactor = factor.Qty;
                model.Converted = BaseQtyConverted;
                model.BaseUoM = itemModel.UoM;
                //model.VarianceQty = BaseQtyConverted-(double)systemCount.Value;
                //model.VarianceUoM = itemModel.UoM;
                model.VarianceQty = 0;
                model.VarianceUoM =  "";
            }
            else
            {
                //convert to base Unit
                //after getting the variance
                double variance =  BaseQtyConverted - (double) systemCount.Value;
                //var toUnit = UnitConverter.ToUnit(variance, factor.Qty);
                //model.ConvertedQty = toUnit;
                //model.ConvertedUoM = itemModel.UoM; 

                model.ConversionFactor = factor.Qty;
                model.Converted = variance;
                model.BaseUoM = itemModel.UoM;
                model.VarianceQty = variance;
                model.VarianceUoM = itemModel.UoM;
            }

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
                new BranchManager(command,globalInfo.user().Branch.CompanyId).Load();
            }
        }

        private void spinEdit1_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ActualUoMLk.Text)) return;
                model.Converted = UnitConverter.ToBase((double)ActualInvqty.Value, model.ConversionFactor);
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
                ActualUoMLk.Properties.DataSource = packings;
                var basePacking = packings.FirstOrDefault(x => x.isBase);
                ActualUoMLk.EditValue = basePacking.Id;
            }
        }

        void LoadSystemInventory(ItemMasterEntity item)
        {
            try
            { 
                
                var inventory = GetCurrentSystemInventory(item.Id);
                systemCount.Value =(decimal) inventory;
            }
            catch (Exception ex)
            {
            }
        }
        private void codeLk_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var model = codeLk.GetSelectedDataRow() as ItemMasterEntity;
                ItemNameLk.EditValue = model.Id;
                loadPacking(model);
                LoadSystemInventory(model);
            }
            catch (Exception ex)
            {
            }
        }

        private void ItemNameLk_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var model = ItemNameLk.GetSelectedDataRow() as ItemMasterEntity;
                codeLk.EditValue = model.Id;
                systemUoM.Text = model.UoM;
                loadPacking(model);
                LoadSystemInventory(model);
            }
            catch (Exception ex)
            {
            }
        }

        private void UoMLk_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ActualUoMLk.Text)) return;
                var packControl = (sender as LookUpEdit);
                var pack = packControl.GetSelectedDataRow() as PackingEntity;

                model.ConversionFactor = pack.Qty;
                model.Converted = UnitConverter.ToBase((double)ActualInvqty.Value, pack.Qty);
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