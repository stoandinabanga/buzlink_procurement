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
    public partial class CreateStockTransfer : DevExpress.XtraEditors.XtraForm
    {

        private StockTransferEntity model;
        private DynamicUoMRepoManager uomManager;
        private BrowseTransferRequest MRF_WINDOW;
        private ENTRY_TYPE type;
        public CreateStockTransfer()
        {
            InitializeComponent();
            Clear();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
        }
        public CreateStockTransfer( StockTransferEntity model,ENTRY_TYPE type)
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            Clear();
            this.type = type;
            this.model = model;
            gridControl1.DataSource =  new BindingList<StockTransferDetailEntity>(model.Items);
            EnableControls();
            IsLock(!string.IsNullOrWhiteSpace(model.RequestId));
            requestReference.Text = model.RequestReference;
            fromBranch.EditValue = model.FromBranchId;
            toBranch.EditValue = model.ToBranchId;
            fromBranch.Enabled = false;
            toBranch.Enabled = false;
            reference.Text = model.Reference;
            transDate.DateTime = model.TransDate;
            remarks.Text = model.Remarks;

            prepareComponent.setData(model.PreparedBy, model.PreparedPosition, model.PreparedDate, model.PreparedById);
            approveComponent.setData(model.ApprovedBy, model.ApprovedPosition, model.ApprovedDate, model.ApprovedById);
            var user = globalInfo.user();
            if(type==ENTRY_TYPE.APPROVAL)
                approveComponent.setData(user.FullName,user.Position,DateTime.Today,user.Id);
             
        }
        private void UomManager_UoMSelectedItemChangedEvent(Domain.PackingEntity packing, Domain.PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as StockTransferDetailEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
                detail.Converted = UnitConverter.ToBase(detail.Qty, packing.Qty);
                detail.Price =  packing.Cost;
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
                type = ENTRY_TYPE.CREATE;
                EnableControls();
                model = new StockTransferEntity();
                gridControl1.DataSource = model.Items;
                IsLock(false);
                fromBranch.Enabled = true;
                toBranch.Enabled = true;
                gridBand4.Visible = false;
                transDate.DateTime = DateTime.Today;
                requestReference.Text = "";
                remarks.Text = "";
                var user = globalInfo.user();
                prepareComponent.setData(user.FullName, user.Position, DateTime.Today, user.Id);
                approveComponent.clear();
                approveComponent.Visible = false;
                repoItemCode.DataSource = globalInfo.Items();
                repoItemDescription.DataSource = globalInfo.Items();
                fromBranch.Properties.DataSource = globalInfo.user().Branches;
                toBranch.Properties.DataSource = globalInfo.Branches();
                fromBranch.EditValue = globalInfo.user().Branch.Id;
                toBranch.EditValue = globalInfo.user().Branch.Id;
                using (var command = new UCommand())
                {
                    var controller = new StockTransferController(command);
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
                var detail = bandedGridView1.GetFocusedRow() as StockTransferDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.UoM = repo.UoM;
                detail.BaseUoM = repo.UoM;
                detail.ConversionFactor = 1;
                detail.Converted = 1;
                detail.Price = repo.Cost;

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
                var detail = bandedGridView1.GetFocusedRow() as StockTransferDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.UoM = repo.UoM;
                detail.BaseUoM = repo.UoM;
                detail.ConversionFactor = 1;
                detail.Converted = 1;
                detail.Price =  repo.Cost;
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
                if (type == ENTRY_TYPE.VIEW || type == ENTRY_TYPE.APPROVAL) return;
                if( fromBranch.EditValue == toBranch.EditValue)
                {
                    Msg.Critical("Destination branch cannot be thesame with the source.");
                    return;
                }
                if (!Msg.ContinueSaving()) return;
                model.TransDate = transDate.DateTime;
                model.Reference = reference.Text;
                model.Remarks = remarks.Text;
                model.FromBranchId = fromBranch.EditValue.ToStringObject();
                model.ToBranchId = toBranch.EditValue.ToStringObject();
                model.PreparedBy = globalInfo.user().FullName;
                model.PreparedPosition = globalInfo.user().Position;
                model.PreparedDate = prepareComponent.Date;
                model.PreparedById = globalInfo.user().Id;
                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new StockTransferController(command), model);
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
            MRF_WINDOW = new BrowseTransferRequest();
            MRF_WINDOW.OnFindMRF += BrowseMRF_OnFindMRF;
            DisplayForms.ViewFormDialog(MRF_WINDOW);
        }

        private void BrowseMRF_OnFindMRF(StockTransferRequestEntity request)
        {
            try
            {
                MRF_WINDOW.Close();
                Clear();
                IsLock(true);
                gridBand4.Visible =  true;
                fromBranch.EditValue = request.ToBranchId;
                toBranch.EditValue = request.BranchId;
                fromBranch.Enabled = false;
                toBranch.Enabled = false;
                remarks.Text = request.Remarks;
                requestReference.Text = request.Reference;
                model.RequestId = request.Id;
                model.RequestReference = request.Reference;
                model.FromBranchId = request.ToBranchId;
                model.ToBranchId = request.BranchId;
                model.Remarks = request.Remarks;
                foreach (var item in request.Items)
                {
                    model.Items.Add(new  StockTransferDetailEntity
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

        void updateTotal(StockTransferDetailEntity detail)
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
                if (e.Column.FieldName == nameof(StockTransferDetailEntity.UoM))
                {
                    string ItemId = (string)view.GetRowCellValue(e.RowHandle,  nameof(StockTransferDetailEntity.ItemId));
                    if (string.IsNullOrWhiteSpace(ItemId)) return;
                    e.RepositoryItem = uomManager.FindRepo(ItemId);
                }
                else if (e.Column.FieldName == nameof(StockTransferDetailEntity.Qty))
                {
                    var detail = view.GetFocusedRow() as StockTransferDetailEntity;
                    if (detail == null) return;
                    detail.Converted = UnitConverter.ToBase(detail.Qty, detail.ConversionFactor);
                    updateTotal(detail);
                }
            }
            catch (Exception ex)
            {
            }
        }

         
        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Decline();
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Approve();
        }

        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            cancel();
        }

        void Approve()
        {
            if (model == null) return;
            if (model.Status != "For Approval" && type != ENTRY_TYPE.APPROVAL)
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
                var controller = new  StockTransferController(command);
                controller.Approve(model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();

        }

        void Decline()
        {
            if (model == null) return;
            if (model.Status != "For Approval" && type != ENTRY_TYPE.APPROVAL)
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
                var controller = new StockTransferController(command);
                controller.Declined(model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();
        }
        void cancel()
        {
            if (model == null) return;
            if (model.Status != "Active") return;
            if (!Msg.ContinueCancelling()) return;
            using (var command = new UCommand())
            {
                var controller = new  StockTransferController(command);
                controller.Cancel(model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();
        }
        void EnableControls()
        {
            approveComponent.Visible = type == ENTRY_TYPE.VIEW || type == ENTRY_TYPE.APPROVAL;
            switch (type)
            {
                case ENTRY_TYPE.CREATE:
                    approvemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    declinemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    browsemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    cancelmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.EDIT:
                    approvemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    declinemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    browsemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    cancelmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.VIEW:
                    approvemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    declinemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    browsemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    cancelmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.APPROVAL:
                    approvemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    declinemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    browsemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    cancelmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    break;
                default:
                    break;
            }
        }

    }
}