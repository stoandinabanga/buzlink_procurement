using Auth.Business;
using Auth.Domain;
using Buzlink.Common.Domain;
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
    public partial class CreatePR : DevExpress.XtraEditors.XtraForm
    {
        private PurchaseRequestEntity model;
        private DynamicUoMRepoManager uomManager; 
        private BrowseMRF MRF_WINDOW;
        private ENTRY_TYPE type;
        public CreatePR()
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            clear(); 
        }
     
        public CreatePR(PurchaseRequestEntity model,ENTRY_TYPE type)
        {
            try
            {
                InitializeComponent();
                uomManager = new DynamicUoMRepoManager();
                uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
                clear();
                this.type = type;
                EnableControls();
                branch.Enabled = false;
                this.model = model; 
                IsLock(!string.IsNullOrWhiteSpace(model.MRFId));
                Remarks.ReadOnly = type == ENTRY_TYPE.APPROVAL;
                transDate.DateTime = model.TransDate;
                reference.Text = model.Reference;
                branch.EditValue = model.BranchId;
                Mrf.Text = model.MRFReference;
                Remarks.Text = model.Remarks;
                gridControl1.DataSource = new BindingList<PurchaseRequestDetailEntity>(model.Items);
                prepareComponent.setData(model.PreparedBy, model.PreparedPosition, model.PreparedDate, model.PreparedById);
                approvedComponent.setData(model.ApprovedBy, model.ApprovedPosition, model.ApprovedDate, model.ApprovedById);
                var user = globalInfo.user();
                if (type == ENTRY_TYPE.APPROVAL)
                    approvedComponent.setData(user.FullName, user.Position, DateTime.Today, user.Id);
                
            }
            catch (Exception ex)
            {
            }
        }
        void IsLock(bool locked)
        { 
            bandedGridView1.OptionsView.NewItemRowPosition = locked ? NewItemRowPosition.None : NewItemRowPosition.Bottom;
            colItemCode.OptionsColumn.ReadOnly = locked;
            colItemDescription.OptionsColumn.ReadOnly = locked;
            colMRFQty.OptionsColumn.ReadOnly = locked;
            colMRFUoM.OptionsColumn.ReadOnly = locked;
            colUoM.OptionsColumn.ReadOnly =false;
            colItemCode.OptionsColumn.AllowEdit = !locked;
            colItemDescription.OptionsColumn.AllowEdit = !locked;
            colMRFQty.OptionsColumn.AllowEdit = !locked;
            colMRFUoM.OptionsColumn.AllowEdit = !locked;
            colUoM.OptionsColumn.AllowEdit = true;
            gridBand2.Visible = locked; 
            branch.ReadOnly = locked; 
        }
        void EnableControls()
        {
            approvedComponent.Visible = type == ENTRY_TYPE.VIEW || type == ENTRY_TYPE.APPROVAL;
            switch (type)
            {
                case ENTRY_TYPE.CREATE:
                    mrfmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    approvemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    declinemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    break;
                case ENTRY_TYPE.EDIT:
                    mrfmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    approvemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    declinemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.VIEW:
                    mrfmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    approvemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    declinemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    break;
                case ENTRY_TYPE.APPROVAL:
                    mrfmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    approvemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    declinemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                   
                    break;
                default:
                    break;
            }
        }

        private void Frm_OnFindMRF(MaterialRequestEntity MRF )
        {
            MRF_WINDOW.Close();
            clear();
            IsLock(true);
            Mrf.EditValue = MRF.Reference;
            branch.EditValue = MRF.BranchId;
            Remarks.Text = MRF.Remarks;

            model.MRFId = MRF.Id;
            model.MRFReference = MRF.Reference;
            model.BranchId = MRF.BranchId;
            model.Remarks = MRF.Remarks;

            foreach (var item in MRF.Items)
            {
                model.Items.Add(new PurchaseRequestDetailEntity
                {
                    ItemId=item.ItemId,
                    ItemCode = item.ItemCode,
                    ItemName = item.ItemName,
                    UoM = item.UoM,
                    MRFQty = item.Qty,
                    MRFUoM = item.UoM, 
                    Qty = item.Qty, 
                    Price=item.Price,
                    Total=item.Total,
                    ConversionFactor = item.ConversionFactor,
                    Converted = item.Converted,
                    BaseUoM = item.BaseUoM
                });
            }
            bandedGridView1.RefreshData();
        }
        void BrowseMRF()
        {
            MRF_WINDOW = new BrowseMRF();
            MRF_WINDOW.OnFindMRF += Frm_OnFindMRF;
            DisplayForms.ViewFormDialog(MRF_WINDOW);
        }

        private void UomManager_UoMSelectedItemChangedEvent(PackingEntity packing, PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as PurchaseRequestDetailEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
                detail.Converted = UnitConverter.ToBase(detail.Qty, packing.Qty);

                updateTotal(detail);
            }
            catch (Exception ex)
            {
            }
        }
 

        void updateTotal(PurchaseRequestDetailEntity detail)
        {
            try
            {
                if (detail == null) return;
                detail.Total = 0;
                if (string.IsNullOrWhiteSpace(detail.UoM)) return;
                detail.Total = detail.Price * (decimal)detail.Converted;
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }
        void save() {
            try
            {
                bandedGridView1.EndEdit();
                if (type == ENTRY_TYPE.APPROVAL || type == ENTRY_TYPE.VIEW) return;
                if (!Msg.ContinueSaving()) return;
                model.Reference = reference.Text;
                model.TransDate = transDate.DateTime;
                model.BranchId = (string)branch.EditValue;
                model.Remarks = Remarks.Text;
                
                model.PreparedBy = globalInfo.user().FullName;
                model.PreparedPosition = globalInfo.user().Position;
                model.PreparedDate = DateTime.Today;
                model.PreparedById = globalInfo.user().Id;

                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new PurchaseRequestController(command), model);
                    if (command.Commit()) Close(); 
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }
        void clear() {
            type = ENTRY_TYPE.CREATE;
            branch.Enabled = true;
            EnableControls();
            model = new PurchaseRequestEntity();
            IsLock(false);
            gridControl1.DataSource = new BindingList<PurchaseRequestDetailEntity>(model.Items);
            branch.EditValue = "";
            Mrf.EditValue = "";
            reference.EditValue = generateReference();
            transDate.DateTime = DateTime.Today;
            Remarks.Text = "";
            var user = globalInfo.user();
            prepareComponent.setData(user.FullName, user.Position, DateTime.Today, user.Id);
            repoItemCode.DataSource =  globalInfo.Items();
            repoItemDescription.DataSource = globalInfo.Items();
            branch.Properties.DataSource = globalInfo.user().Branches;
            branch.EditValue = user.Branch.Id;
        }
        string generateReference() {
            return "PR23-00001";
        }
        private void Mrf_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            BrowseMRF(); 
        }
        private void barButtonItem12_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BrowseMRF();
        }
        private void bandedGridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                if (e.Column.FieldName ==  nameof(PurchaseRequestDetailEntity.UoM))
                {
                    string ItemId = (string)view.GetRowCellValue(e.RowHandle, nameof(PurchaseRequestDetailEntity.ItemId));
                    e.RepositoryItem = uomManager.FindRepo(ItemId);
                }
                else if (e.Column.FieldName == nameof(PurchaseRequestDetailEntity.Qty))
                {
                    var detail = view.GetFocusedRow() as PurchaseRequestDetailEntity;
                    if (detail == null) return;
                    detail.Converted = UnitConverter.ToBase(detail.Qty, detail.ConversionFactor );
                    updateTotal(detail);
                }
            }
            catch (Exception ex)
            {
            }
        }
        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            clear();
        }
        private void CreatePR_Load(object sender, EventArgs e)
        {

        }
        private void repoItemDescription_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var repo = (sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity;
                var detail = bandedGridView1.GetFocusedRow() as PurchaseRequestDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.UoM = repo.UoM;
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
                var detail = bandedGridView1.GetFocusedRow() as PurchaseRequestDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.UoM = repo.UoM;
                updateTotal(detail);
            }
            catch (Exception ex)
            {
            }
        }
        private void repositoryItemButtonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            bandedGridView1.DeleteSelectedRows();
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
            model.Status = "Approved";
            model.ApprovedBy = globalInfo.user().FullName;
            model.ApprovedPosition = globalInfo.user().Position;
            model.ApprovedDate = DateTime.Today;
            model.ApprovedById = globalInfo.user().Id;
            using (var command = new UCommand())
            {
                var controller = new PurchaseRequestController(command);
                controller.UpdateStatus(model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();
        }
        private void bandedGridView1_ValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
        {
            if (!gridBand2.Visible) return;
            GridView view = sender as GridView;
            var row = view.GetFocusedRow() as PurchaseRequestDetailEntity;
            double current = double.Parse(e.Value.ToString());
            if ((row.MRFQty <  current) && !string.IsNullOrWhiteSpace(model.MRFId))
            {
                e.ErrorText = "Qty cannot be greaterthan the requested quantity";
                e.Valid = false;
            }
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

            model.Status = "Declined";
            model.Reason = frmreason.reason;
            model.IsOpen = false;
            model.ApprovedBy = globalInfo.user().FullName;
            model.ApprovedPosition = globalInfo.user().Position;
            model.ApprovedDate = DateTime.Today;
            model.ApprovedById = globalInfo.user().Id;
            using (var command = new UCommand())
            {
                var controller = new PurchaseRequestController(command);
                controller.UpdateStatus(model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Decline();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            cancel();
        }
        void cancel()
        {
            if (model == null) return;
            if (!Msg.ContinueCancelling()) return;
            using (var command = new UCommand())
            {
                model.Status = "Cancelled";
                Transaction.ValidateAndSaveEntity(new PurchaseRequestController(command), model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();
        }

        private void approvemenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Approve();
        }
    }
}