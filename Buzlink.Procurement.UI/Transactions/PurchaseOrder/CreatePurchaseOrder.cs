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
    public partial class CreatePurchaseOrder : DevExpress.XtraEditors.XtraForm
    {
        private BrowseCanvass canvasForm;
        private PurchaseOrderEntity model;
        private DynamicUoMRepoManager uomManager;
        private ENTRY_TYPE type;
        public CreatePurchaseOrder()
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            clear();
        }

        public CreatePurchaseOrder(PurchaseOrderEntity model,ENTRY_TYPE type)
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            clear();
            this.type = type;
            EnableControls();
            this.model = model;
            IsLocked(!string.IsNullOrEmpty(model.CanvassId));
            PoGrid .DataSource = new BindingList<PurchaseOrderDetailEntity>(model.Items);
            gridView1.OptionsView.NewItemRowPosition = !string.IsNullOrEmpty(model.CanvassId) || type == ENTRY_TYPE.APPROVAL || type == ENTRY_TYPE.VIEW ? NewItemRowPosition.None : NewItemRowPosition.Bottom;

            branch.EditValue = model.BranchId;
            branch.Enabled = false;
            supplier.Enabled = false;

            supplier.EditValue = model.SupplierId;
            deliveryDate.DateTime = model.DeliveryDate;
            deliveryVia.Text = model.DeliveryVia;
            specialInstruction.Text = model.SpecialInstruction;
            termType.Text = model.TermName;
            TermDays.Value = model.TermDays;
            transDate.DateTime = model.TransDate;
            reference.Text = model.Reference;
            remarks.Text = model.Remarks;

            deliveryName.Text = model.DeliveryName1;
            deliveryAddress.Text = model.DeliveryAddress1;
            DeliveryContact.Text = model.DeliveryContact1;

            preparedComponent.setData(model.PreparedBy, model.PreparedPosition, model.PreparedDate, model.PreparedById);
            approveComponent.setData(model.ApprovedBy, model.ApprovedPosition, model.ApprovedDate, model.ApprovedById);
            var user = globalInfo.user();
            if (type == ENTRY_TYPE.APPROVAL)
                approveComponent.setData(user.FullName, user.Position, DateTime.Today, user.Id);

        }
        void EnableControls()
        {
            approveComponent.Visible = type == ENTRY_TYPE.VIEW || type == ENTRY_TYPE.APPROVAL;
            switch (type)
            {
                case ENTRY_TYPE.CREATE:
                    approvemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    declinemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    saveMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.EDIT:
                    approvemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    declinemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    saveMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.VIEW:
                    approvemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    declinemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    saveMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.APPROVAL:
                    approvemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    declinemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    saveMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    break;
                default:
                    break;
            }
        }
        private void UomManager_UoMSelectedItemChangedEvent(PackingEntity packing, PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as PurchaseOrderDetailEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
                detail.Converted = UnitConverter.ToBase(detail.Qty, packing.Qty);

            }
            catch (Exception ex)
            {
            }
        }

        void FindCanvass()
        {
            canvasForm = new BrowseCanvass();
            canvasForm.OnBrowseSelection += CanvasForm_OnBrowseSelection;
            DisplayForms.ViewFormDialog(canvasForm, this);
        }

        private void barButtonItem17_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FindCanvass();
        }

        private void CanvasForm_OnBrowseSelection(CanvassForPOMainModel Canvass)
        {
            try
            {
                canvasForm.Close();
                clear();
                if (Canvass.Items.Count == 0) return;
                canvassReference.Text = Canvass.Reference;
                supplier.EditValue = Canvass.SupplierId;
                branch.EditValue = Canvass.BranchId;
                branch.Enabled = false;
                remarks.Text = Canvass.Remarks;

                model.BranchId = Canvass.BranchId;
                model.MRFId = Canvass.MRFId;
                model.PRId = Canvass.PRId;
                model.CanvassId = Canvass.CanvassId;
                model.MRFReference = Canvass.MRFReference;
                model.PRReference = Canvass.PRReference;
                model.CanvassReference = Canvass.Reference;
                model.SupplierId = Canvass.SupplierId;
                model.SupplierName = Canvass.SupplierName;
                model.Remarks = Canvass.Remarks;

                Canvass.Items.ForEach(item =>
                {
                    model.Items.Add(new PurchaseOrderDetailEntity
                    {
                        ItemId = item.ItemId,
                        ItemCode = item.ItemCode,
                        ItemName = item.ItemName,
                        Qty = item.Qty,
                        UoM = item.UoM,
                        Price = item.Price,
                        Total = item.Total,
                        BaseUoM = item.BaseUoM,
                        ConversionFactor = item.ConversionFactor,
                        Converted = item.Converted,
                    });
                });

                IsLocked(true); 
                gridView1.RefreshData();
            }
            catch (Exception ex)
            {
            }
        }

        void IsLocked(bool locked)
        {
            gridView1.OptionsView.NewItemRowPosition = locked ?  DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None : DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            colItemCode.OptionsColumn.ReadOnly = locked;
            colItemCode.OptionsColumn.AllowEdit = !locked;
            colItemName.OptionsColumn.ReadOnly = locked;
            colItemName.OptionsColumn.AllowEdit = !locked;
            colQty.OptionsColumn.ReadOnly = locked;
            colQty.OptionsColumn.AllowEdit = !locked;
            colUoM.OptionsColumn.ReadOnly = locked;
            colUoM.OptionsColumn.AllowEdit = !locked;
            colPrice.OptionsColumn.ReadOnly = locked;
            colPrice.OptionsColumn.AllowEdit = !locked;
            
            colTotal.OptionsColumn.ReadOnly = true;
            colTotal.OptionsColumn.AllowEdit = false;
            supplier.ReadOnly = locked;
            colx.Visible = !locked;
        }
        void clear()
        {
            type = ENTRY_TYPE.CREATE;
            EnableControls();
            model = new PurchaseOrderEntity();
            PoGrid.DataSource = new BindingList<PurchaseOrderDetailEntity>(model.Items);
            InitData();  
            branch.Enabled = true;
            branch.EditValue = "";
            canvassReference.Text = "";
            transDate.DateTime = DateTime.Today;
            remarks.Text = "";
            specialInstruction.Text = "";
            deliveryVia.Text = "";
            deliveryDate.DateTime =  DateTime.MinValue;
            supplier.ItemIndex  = -1;
            var user = globalInfo.user();
            approveComponent.Visible = false;
            preparedComponent.setData(user.FullName, user.Position, DateTime.Today, user.Id);
            repoItemCode.DataSource = globalInfo.Items();
            repoItemDescription.DataSource = globalInfo.Items();
            supplier.Properties.DataSource = globalInfo.Suppliers(); 
            branch.Properties.DataSource = globalInfo.user().Branches;
            branch.EditValue = globalInfo.user().Branch.Id;
            IsLocked(false);
            //colTotal.AppearanceCell.BackColor = Color;
        }

        void InitData()
        {
            using (var command=new UCommand())
            {
                //var branchController = new BranchController(command, globalInfo.user().Branch.CompanyId);
                var supplierController  = new SupplierController(command);
                var controller   = new PurchaseOrderController(command);
                reference.EditValue = controller.GetReference();
                model.Reference = reference.Text;
            }
        }

        private void canvassReference_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            FindCanvass();
        }

        private void canvassReference_Click(object sender, EventArgs e)
        {
            FindCanvass();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            clear();
        }

        private void supplier_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var vendor = supplier.GetSelectedDataRow() as SupplierEntity;
                termType.Text = vendor?.TermType ??  "";
                TermDays.EditValue = vendor?.TermDays ?? 0;
                model.SupplierAddress = vendor?.Address;
                model.SupplierTIN = vendor?.TIN;
                model.SupplierContact = vendor?.ContactNo;
            }
            catch (Exception ex)
            {
            }

        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }

        void setPOInfo()
        {
            if (!string.IsNullOrWhiteSpace(model.CanvassId)) {
                model.SupplierId = supplier.EditValue.ToStringObject();
                model.BranchId = branch.EditValue.ToStringObject();

            }
            if (string.IsNullOrWhiteSpace(model.BranchId))
            {
                model.BranchId = branch.EditValue.ToStringObject();
                model.BranchName = branch.Text;
            }
            if (string.IsNullOrWhiteSpace(model.SupplierId))
            {
                model.SupplierId = supplier.EditValue.ToStringObject();
                model.SupplierName = supplier.Text;
            }

            model.TermName = termType.Text;
            model.TermDays = (int) TermDays.Value;
            model.Remarks = remarks.Text;
            model.TransDate = transDate.DateTime;
            model.DeliveryName1 = deliveryName.Text;
            model.DeliveryAddress1 = deliveryAddress.Text;
            model.DeliveryContact1 = DeliveryContact.Text;

            model.PreparedBy = globalInfo.user().FullName;
            model.PreparedPosition = globalInfo.user().Position;
            model.PreparedDate = DateTime.Today;
            model.PreparedById = globalInfo.user().Id;
        }

        bool validate()
        {
            if (model.Items.Count == 0)
            {
                Msg.Critical("Nothing to save");
                return false;
            }
            foreach (var item in model.Items)
            {
                if (item.Qty == 0)
                {
                    Msg.Critical($"Invalid quantity for item {item.ItemName}");
                    return false;
                }
                else if (item.UoM == "")
                {
                    Msg.Critical($"Invalid Unit for item {item.ItemName}");
                    return false;
                }
                else if (item.Price == 0)
                {
                    Msg.Critical($"Invalid price for item {item.ItemName}");
                    return false;
                }
            }
            return true;
        }
        void save()
        {
            try
            {
                if (type == ENTRY_TYPE.APPROVAL || type == ENTRY_TYPE.VIEW) return;
                setPOInfo();
                if (!validate()) return;
                if (!Msg.ContinueSaving()) return;
                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new PurchaseOrderController(command), model);
                    if (command.Commit()) Close();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }


        private void repoItemDescription_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var repo = (sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity;
                var detail = gridView1.GetFocusedRow() as PurchaseOrderDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.UoM = repo.UoM;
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
                var detail = gridView1.GetFocusedRow() as PurchaseOrderDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.UoM = repo.UoM;
            }
            catch (Exception ex)
            {
            }
        }

        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            try
            {
                var model = gridView1.GetRow(e.RowHandle) as PurchaseOrderDetailEntity;
                if (e.Column.FieldName == nameof(PurchaseOrderDetailEntity.Price) || e.Column.FieldName == nameof(PurchaseOrderDetailEntity.Qty)) model.Total = (decimal)model.Qty * model.Price;
            }
            catch (Exception ex)
            {
            }
        }

        private void gridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                if (e.Column.FieldName == nameof(PurchaseOrderDetailEntity.UoM))
                {
                    string ItemId = (string)view.GetRowCellValue(e.RowHandle, nameof(PurchaseOrderDetailEntity.ItemId));
                    e.RepositoryItem = uomManager.FindRepo(ItemId);
                }
                else if (e.Column.FieldName == nameof(PurchaseOrderDetailEntity.Qty))
                {
                    var detail = view.GetFocusedRow() as PurchaseOrderDetailEntity;
                    if (detail == null) return;
                    detail.Converted = UnitConverter.ToBase(detail.Qty, detail.ConversionFactor);
                }
            }
            catch (Exception ex)
            {
            }
        }

     
        private void repositoryItemButtonEdit2_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            gridView1.DeleteSelectedRows();
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Approve();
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
                var controller = new PurchaseOrderController(command);
                Transaction.ValidateAndSaveEntity(controller, model);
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
            model.Status = "Declined";
            model.Reason = frmreason.reason;
            model.ApprovedBy = globalInfo.user().FullName;
            model.ApprovedPosition = globalInfo.user().Position;
            model.ApprovedDate = DateTime.Today;
            model.ApprovedById = globalInfo.user().Id;
            using (var command = new UCommand())
            {
                var controller = new PurchaseOrderController(command);
                Transaction.ValidateAndSaveEntity( controller, model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();
        }

        private void branch_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var branchModel = branch.GetSelectedDataRow() as BranchEntity;
                if (branchModel == null) return;
                deliveryName.Text = branchModel.HeadName;
                deliveryAddress.Text = branchModel.Address;
                DeliveryContact.Text = branchModel.Contact;
            }
            catch (Exception ex)
            {
            }
        }

        private void CreatePurchaseOrder_Load(object sender, EventArgs e)
        {

        }

        private void declinemenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Decline();
        }

        private void CancelMenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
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
                Transaction.ValidateAndSaveEntity(new PurchaseOrderController(command), model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();
        }
    }
}