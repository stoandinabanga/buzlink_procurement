using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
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
    public partial class CreateStockOut : DevExpress.XtraEditors.XtraForm
    {

        private StockOutEntity model;
        private DynamicUoMRepoManager uomManager;
        private BrowseMRF MRF_WINDOW;
        private STOCKOUTTYPE stockout_type;
        private ENTRY_TYPE etype;

        public CreateStockOut(STOCKOUTTYPE stockout_type)
        {
            InitializeComponent();
            this.stockout_type = stockout_type;
            Clear();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
        }
        public CreateStockOut(STOCKOUTTYPE stockout_type,StockOutEntity model,ENTRY_TYPE  entry_type)
        {
            InitializeComponent();
            this.stockout_type = stockout_type;
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            Clear();
            this.model = model;
            gridControl1.DataSource = new BindingList<StockOutDetailEntity>(model.Items);
            this.etype = entry_type;
            EnableControls();
            IsLock(!string.IsNullOrWhiteSpace(model.MRFId));
            switch (model.StockOutType)
            {
                case 0:
                    optionconsumption.Checked = true;
                    break;
                case 1:
                    optionwastage.Checked = true;
                    break;
                case 2:
                    optionexpired.Checked = true;
                    break;
                case 3:
                    optionReturn.Checked = true;
                    break;
                default:
                    optionconsumption.Checked = true;
                    break;
            }
            mrftxt.Text = model.MRF;
            branch.EditValue = model.BranchId; 
            branch.Enabled = false;
            reference.Text = model.Reference;
            transDate.DateTime = model.TransDate;
            remarks.Text = model.Remarks;
            preparecomponent.setData(model.PreparedBy, model.PreparedPosition, model.PreparedDate, model.PreparedById);
            approvecomponent.setData(model.ApprovedBy, model.ApprovedPosition, model.ApprovedDate, model.ApprovedById);
            var user = globalInfo.user();
            if (etype == ENTRY_TYPE.APPROVAL)
                approvecomponent.setData(user.FullName, user.Position, DateTime.Today, user.Id);
        }
        private void UomManager_UoMSelectedItemChangedEvent(Domain.PackingEntity packing, Domain.PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as StockOutDetailEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
                detail.Price = packing.Cost;
                detail.Converted = UnitConverter.ToBase(detail.Qty, packing.Qty);
                updateTotal(detail);
            }
            catch (Exception ex)
            {
            }
        }

        void Clear()
        {
            try
            {
                //new DataManager().InitializedAll();
                model = new StockOutEntity();
                gridControl1.DataSource = new BindingList<StockOutDetailEntity>(model.Items);
                IsLock(false);
                gridBand4.Visible = false;
                approvecomponent.Visible = false;
                approvecomponent.clear();
                var user = globalInfo.user();
                preparecomponent.setData(user.FullName, user.Position, DateTime.Today, user.Id);
                transDate.DateTime = DateTime.Today;
                mrftxt.EditValue = "";
                remarks.Text = "";
                repoItemCode.DataSource = globalInfo.Items();
                repoItemDescription.DataSource = globalInfo.Items();
                branch.Properties.DataSource = globalInfo.user().Branches; 
                branch.EditValue = globalInfo.user().Branch.Id;
                optionconsumption.Checked = stockout_type == STOCKOUTTYPE.CONSUMPTION;
                optionwastage.Checked = stockout_type == STOCKOUTTYPE.WASTAGE;
                optionexpired.Checked = stockout_type == STOCKOUTTYPE.EXPIRED;

                using (var command = new UCommand())
                {
                    var controller = new StockOutController(command);
                    reference.EditValue = controller.GetReference();
                }
            }
            catch (Exception ex)
            {
            }
        }
         

        private void repoItemDescription_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var repo = (sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity;
                var detail = bandedGridView1.GetFocusedRow() as StockOutDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.Price = repo.Cost;
                detail.UoM = repo.UoM;
                detail.BaseUoM = repo.UoM;
                detail.ConversionFactor = 1;
                detail.Converted = 1; 
                updateTotal(detail);
            }
            catch (Exception ex)
            {
            }
        }

        private void repoItemCode_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var repo = (sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity;
                var detail = bandedGridView1.GetFocusedRow() as StockOutDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.Price = repo.Cost;
                detail.UoM = repo.UoM;
                detail.BaseUoM = repo.UoM;
                detail.ConversionFactor = 1;
                detail.Converted = 1;
                updateTotal(detail);
            }
            catch (Exception ex)
            {
            }

        }

        private void barButtonItem17_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BrowseTransaction();
        }

        private void repositoryItemButtonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            bandedGridView1.DeleteSelectedRows();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Clear();
        }

        void save()
        {
            try
            {
                if (etype == ENTRY_TYPE.VIEW || etype == ENTRY_TYPE.APPROVAL) return;
                if (!Msg.ContinueSaving()) return;
                model.TransDate = transDate.DateTime;
                model.Reference = reference.Text;
                model.Remarks = remarks.Text;
                model.StockOutType = (int)stockout_type;
                model.BranchId = branch.EditValue.ToStringObject();
                model.PreparedBy = globalInfo.user().FullName;
                model.PreparedPosition = globalInfo.user().Position;
                model.PreparedDate = DateTime.Today;
                model.PreparedById = globalInfo.user().Id;

                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new StockOutController(command), model);
                    if (command.Commit()) Close();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }
         void BrowseTransaction()
        {
            MRF_WINDOW = new BrowseMRF();
            MRF_WINDOW.OnFindMRF += BrowseMRF_OnFindMRF;
            DisplayForms.ViewFormDialog(MRF_WINDOW);
        }

        private void BrowseMRF_OnFindMRF(MaterialRequestEntity MRF)
        {
            try
            {
                MRF_WINDOW.Close();
                Clear();
                IsLock(true);
                gridBand4.Visible =  true;

                branch.EditValue = MRF.BranchId;
                branch.Enabled = false;
                remarks.Text = MRF.Remarks;
                mrftxt.Text = MRF.Reference;


                model.MRFId = MRF.Id;
                model.MRF = MRF.Reference;
                model.BranchId = MRF.BranchId;
                model.Remarks = MRF.Remarks;

                foreach (var item in MRF.Items)
                {
                    model.Items.Add(new StockOutDetailEntity
                    {
                        ItemId = item.ItemId,
                        ItemCode = item.ItemCode,
                        ItemName = item.ItemName,
                        MRFQty=item.Qty,
                        MRFUoM=item.UoM,
                        UoM = item.UoM,
                        Qty = item.Qty,
                        Price = item.Price,
                        Total =(decimal)item.Qty * item.Price,
                        ConversionFactor = item.ConversionFactor,
                        Converted = item.Converted,
                        BaseUoM = item.BaseUoM
                    });
                }
                bandedGridView1.RefreshData();
            }
            catch (Exception ex)
            {
            }
        }

        void IsLock(bool locked)
        {
            bandedGridView1.OptionsView.NewItemRowPosition = locked ? NewItemRowPosition.None : NewItemRowPosition.Bottom;
            //colItemCode.OptionsColumn.ReadOnly = locked;
            //colItemDescription.OptionsColumn.ReadOnly = locked;
            //colMRFQty.OptionsColumn.ReadOnly = locked;
            //colMRFUoM.OptionsColumn.ReadOnly = locked;
            //colUoM.OptionsColumn.ReadOnly = false;
            //colItemCode.OptionsColumn.AllowEdit = !locked;
            //colItemDescription.OptionsColumn.AllowEdit = !locked;
            //colMRFQty.OptionsColumn.AllowEdit = !locked;
            //colMRFUoM.OptionsColumn.AllowEdit = !locked;
            //colUoM.OptionsColumn.AllowEdit = true;
            gridBand4.Visible = locked;
            //branch.ReadOnly = locked;
            //branch.Enabled = !locked;
        }


        private void mrftxt_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            BrowseTransaction();
        }

        private void CreateStockOut_Load(object sender, EventArgs e)
        {
        }

        void updateTotal(StockOutDetailEntity detail)
        {
            if (detail == null) return;
            //var qty = detail.MRFQty > 0 ? (decimal)detail.Converted : (decimal)detail.Qty;
            //detail.Total = detail.Price * qty;
            detail.Total = detail.Price * (decimal)detail.Qty;
        }

        private void gridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                if (e.Column.FieldName == nameof(StockOutDetailEntity.UoM))
                {
                    string ItemId = (string)view.GetRowCellValue(e.RowHandle,  nameof(StockOutDetailEntity.ItemId));
                    if (string.IsNullOrWhiteSpace(ItemId)) return;
                    e.RepositoryItem = uomManager.FindRepo(ItemId);
                }
                else if (e.Column.FieldName == nameof(StockOutDetailEntity.Qty))
                {
                    var detail = view.GetFocusedRow() as StockOutDetailEntity;
                    if (detail == null) return;
                    detail.Converted = UnitConverter.ToBase(detail.Qty, detail.ConversionFactor);
                    updateTotal(detail);
                }
            }
            catch (Exception ex)
            {
            }
        }

 
        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            cancel();
        }
        void cancel()
        {
            if (model == null) return;
            if (!Msg.ContinueCancelling()) return;
            using (var command = new UCommand())
            {
                var controller = new StockOutController(command);
                controller.Cancel(model);
                command.Commit();
            }
            etype = ENTRY_TYPE.VIEW;
            EnableControls();
        }
        void EnableControls()
        {
            approvecomponent.Visible = etype == ENTRY_TYPE.VIEW || etype == ENTRY_TYPE.APPROVAL;
            switch (etype)
            {
                case ENTRY_TYPE.CREATE:
                    barButtonItem10.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    barButtonItem11.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    cancelmennu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.EDIT:
                    barButtonItem10.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    barButtonItem11.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    cancelmennu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.VIEW:
                    barButtonItem10.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    barButtonItem11.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    cancelmennu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.APPROVAL:
                    barButtonItem10.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    barButtonItem11.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    cancelmennu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    break;
                default:
                    break;
            }
        }

        private void approvemenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Approve();
        }
        void Approve()
        {
            if (model == null) return;
            if (model.Status != "For Approval" && etype != ENTRY_TYPE.APPROVAL)
            {
                Msg.Critical("Transaction is not for approval");
                return;
            }
            if (!Msg.ContinueApproving()) return;
            model.ApprovedBy = globalInfo.user().FullName;
            model.ApprovedPosition = globalInfo.user().Position;
            model.ApprovedDate = DateTime.Today;
            model.ApprovedById = globalInfo.user().Id;
            using (var command = new UCommand())
            {
                var controller = new  StockOutController(command);
                controller.Approve(model);
                command.Commit();
            }
            etype = ENTRY_TYPE.VIEW;
            EnableControls();
        }

        void Decline()
        {
            if (model == null) return;
            if (model.Status != "For Approval" && etype != ENTRY_TYPE.APPROVAL)
            {
                Msg.Critical("Transaction is not for approval");
                return;
            }

            if (!Msg.ContinueDeclining()) return;
            var frmreason = new Reason();
            var result = DisplayForms.ViewFormDialog(frmreason);
            if (result != DialogResult.OK) return;
            model.Reason = frmreason.reason;
            model.ApprovedBy = globalInfo.user().FullName;
            model.ApprovedPosition = globalInfo.user().Position;
            model.ApprovedDate = DateTime.Today;
            model.ApprovedById = globalInfo.user().Id;
            using (var command = new UCommand())
            {
                var controller = new StockOutController(command);
                controller.Declined(model);
                command.Commit();
            }
            etype = ENTRY_TYPE.VIEW;
            EnableControls();
        }
        private void declinemenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Decline();
        }

        private void CreateStockOut_Load_1(object sender, EventArgs e)
        {

        }
    }
}