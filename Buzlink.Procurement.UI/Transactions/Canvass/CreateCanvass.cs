using Auth.Business;
using Auth.Domain;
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
    public partial class CreateCanvass : DevExpress.XtraEditors.XtraForm
    {
        private CanvassEntity model;
        private List<CanvassSupplierDto> suppliers;
        private DynamicUoMRepoManager uomManager;
        private CanvassSupplierSelection BrowseSupplier;
        private BrowsePR PRWindow  ;
        private ENTRY_TYPE type;
        public CreateCanvass()
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent; ;
            clear();
        }
    
        private void UomManager_UoMSelectedItemChangedEvent(PackingEntity packing, PackingEntity basePacking, Repository.IEntity row)
        {
                try
                {
                    var detail = row as CanvassDetailEntity;
                    detail.BaseUoM = basePacking.UoM;
                    detail.ConversionFactor = packing.Qty;
                    detail.Converted = UnitConverter.ToBase(detail.Qty, packing.Qty);
                }
            catch (Exception ex)
            {
            }
        }
        void EnableControls()
        {
            approvedComponent.Visible = type == ENTRY_TYPE.VIEW || type == ENTRY_TYPE.APPROVAL;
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
        public CreateCanvass(CanvassEntity model,ENTRY_TYPE type)
        {
            try
            {
                InitializeComponent();
                clear();
                this.type = type;
                uomManager = new DynamicUoMRepoManager();
                uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent; ;
                this.model = model;
                EnableControls();
                IsLocked(!string.IsNullOrEmpty(model.PRId));
                GridControl3.DataSource = new BindingList<CanvassDetailEntity>(model.Items);
                if (model.IsAwarded)
                {
                    awardTab.PageVisible = true;
                    gridControl1.DataSource = new BindingList<CanvassDetailEntity>(model.Items);
                 
                }

                BandedGridView1.OptionsView.NewItemRowPosition = !string.IsNullOrEmpty(model.PRId) || type==ENTRY_TYPE.APPROVAL || type==ENTRY_TYPE.VIEW  ? NewItemRowPosition.None : NewItemRowPosition.Bottom;
                PPU1.OptionsColumn.ReadOnly = type == ENTRY_TYPE.APPROVAL || type == ENTRY_TYPE.VIEW;
                PPU2.OptionsColumn.ReadOnly = type == ENTRY_TYPE.APPROVAL || type == ENTRY_TYPE.VIEW;
                PPU3.OptionsColumn.ReadOnly = type == ENTRY_TYPE.VIEW || type == ENTRY_TYPE.VIEW;
                transDate.DateTime = model.TransDate;
                reference.Text = model.Reference;
                branch.EditValue = model.BranchId;
                branch.Enabled = false;
                remarks.Text = model.Remarks;
                prReference.Text = model.PRReference;
                mrftxt.Text = model.MRFReference;
                prepareComponent.setData(model.PreparedBy, model.PreparedPosition, model.PreparedDate, model.PreparedById);
                approvedComponent.setData(model.ApprovedBy, model.ApprovedPosition, model.ApprovedDate, model.ApprovedById);
                var user = globalInfo.user();
                if (type == ENTRY_TYPE.APPROVAL)
                    approvedComponent.setData(user.FullName, user.Position, DateTime.Today, user.Id);

                if (!string.IsNullOrWhiteSpace(model.Supplier1Id))
                {
                    suppliers.Add(new CanvassSupplierDto { SupplierId = model.Supplier1Id, SupplierName = model.Supplier1Name });
                }
                if (!string.IsNullOrWhiteSpace(model.Supplier2Id))
                {
                    suppliers.Add(new CanvassSupplierDto { SupplierId = model.Supplier2Id, SupplierName = model.Supplier2Name });
                }
                if (!string.IsNullOrWhiteSpace(model.Supplier3Id))
                {
                    suppliers.Add(new CanvassSupplierDto { SupplierId = model.Supplier3Id, SupplierName = model.Supplier3Name });
                }
                setSupplier();
                if (model.IsAwarded) setAwardedSupplier();
            }
            catch (Exception ex)
            {
            }
        }
        void setAwardedSupplier()
        {
            //model.Supplier1Id = suppliers.Count > 0 ? suppliers[0]?.SupplierId : "";
            //model.Supplier2Id = suppliers.Count > 1 ? suppliers[1]?.SupplierId : "";
            //model.Supplier3Id = suppliers.Count > 2 ? suppliers[2]?.SupplierId : "";
            //model.Supplier1Name = suppliers.Count > 0 ? suppliers[0]?.SupplierName : "";
            //model.Supplier2Name = suppliers.Count > 1 ? suppliers[1]?.SupplierName : "";
            //model.Supplier3Name = suppliers.Count > 2 ? suppliers[2]?.SupplierName : "";
           
            gridBand5.Caption = model.Supplier1Name;
            gridBand6.Caption = model.Supplier2Name;
            gridBand7.Caption = model.Supplier3Name;
            gridBand5.Tag = model.Supplier1Id;
            gridBand6.Tag = model.Supplier2Id;
            gridBand7.Tag = model.Supplier3Id;
            gridBand5.Visible = suppliers.Count > 0;
            gridBand6.Visible = suppliers.Count > 1;
            gridBand7.Visible = suppliers.Count > 2;
            bandedGridView2.RefreshData();
        }

        void InitData()
        {
            branch.Properties.DataSource = globalInfo.user().Branches;
            branch.EditValue = globalInfo.user().Branch.Id;
        }
         
        void clear()
        {
            type = ENTRY_TYPE.CREATE;
            EnableControls();
            suppliers = new List<CanvassSupplierDto>();
            model = new CanvassEntity();
            GridControl3.DataSource = new BindingList<CanvassDetailEntity>(model.Items);
            awardTab.PageVisible = false;
            gridBand1.Visible = false;
            gridBand2.Visible = false;
            gridBand3.Visible = false;

            gridBand1.Caption = "";
            gridBand2.Caption = "";
            gridBand3.Caption = "";

            gridBand1.Tag = "";
            gridBand2.Tag = "";
            gridBand3.Tag = "";  
            InitData(); 
            branch.Enabled = true;
            branch.EditValue = "";
            prReference.Text = "";
            mrftxt.Text = "";
            reference.EditValue = generateReference();
            transDate.DateTime = DateTime.Today;
            remarks.Text = "";
            var user = globalInfo.user();
            prepareComponent.setData(user.FullName, user.Position, DateTime.Today, user.Id);
            approvedComponent.Visible = false;
            repoItemCode.DataSource = globalInfo.Items();
            repoItemDescription.DataSource = globalInfo.Items();
            branch.Properties.DataSource = globalInfo.Branches();
            IsLocked(false);
            BandedGridView1.OptionsView.NewItemRowPosition = NewItemRowPosition.Bottom;
            ItemCode.OptionsColumn.ReadOnly = false;
            ItemCode.OptionsColumn.AllowEdit = true;
            ItemName.OptionsColumn.ReadOnly = false;
            ItemName.OptionsColumn.AllowEdit = true;
            Qty.OptionsColumn.ReadOnly = false;
            Qty.OptionsColumn.AllowEdit = true;
            Unit.OptionsColumn.ReadOnly = false;
            Unit.OptionsColumn.AllowEdit = true;
            ItemCode.AppearanceCell.BackColor = Color.Transparent;
            ItemName.AppearanceCell.BackColor = Color.Transparent;
            Qty.AppearanceCell.BackColor = Color.Transparent;
            Unit.AppearanceCell.BackColor = Color.Transparent;
        }
        

        void setModelForSaving()
        {
            model.Reference = reference.Text;
            model.TransDate = transDate.DateTime;
            model.BranchId = (string)branch.EditValue;
            model.Remarks = remarks.Text;

            model.Supplier1Id = gridBand1.Tag.ToStringObject();
            model.Supplier1Name = gridBand1.Caption;
            model.Supplier2Id = gridBand2.Tag.ToStringObject();
            model.Supplier2Name = gridBand2.Caption;
            model.Supplier3Id = gridBand3.Tag.ToStringObject();
            model.Supplier3Name = gridBand3.Caption;

            model.PreparedBy = globalInfo.user().FullName;
            model.PreparedPosition = globalInfo.user().Position;
            model.PreparedDate = DateTime.Today;
            model.PreparedById = globalInfo.user().Id;
            
            foreach (var item in model.Items)
            {
                item.PPU1 = string.IsNullOrWhiteSpace(model.Supplier1Id) ? 0 : item.PPU1;
                item.Total1 = string.IsNullOrWhiteSpace(model.Supplier1Id) ? 0 : item.Total1;
                item.Supplier1Awarded = string.IsNullOrWhiteSpace(model.Supplier1Id) ? 0 : item.Supplier1Awarded;
                item.Supplier1Remarks = string.IsNullOrWhiteSpace(model.Supplier1Id) ? "" : item.Supplier1Remarks;

                item.PPU2 = string.IsNullOrWhiteSpace(model.Supplier2Id) ? 0 : item.PPU2;
                item.Total2 = string.IsNullOrWhiteSpace(model.Supplier2Id) ? 0 : item.Total2;
                item.Supplier2Awarded = string.IsNullOrWhiteSpace(model.Supplier2Id) ? 0 : item.Supplier2Awarded;
                item.Supplier2Remarks = string.IsNullOrWhiteSpace(model.Supplier2Id) ? "" : item.Supplier2Remarks;

                item.PPU3 = string.IsNullOrWhiteSpace(model.Supplier3Id) ? 0 : item.PPU3;
                item.Total3 = string.IsNullOrWhiteSpace(model.Supplier3Id) ? 0 : item.Total3;
                item.Supplier3Awarded = string.IsNullOrWhiteSpace(model.Supplier3Id) ? 0 : item.Supplier3Awarded;
                item.Supplier3Remarks = string.IsNullOrWhiteSpace(model.Supplier3Id) ? "" : item.Supplier3Remarks;
            }
        }
        void save()
        {
            try
            {
                if (type == ENTRY_TYPE.APPROVAL || type == ENTRY_TYPE.VIEW) return;
                BandedGridView1.EndEdit();
                if (!Msg.ContinueSaving()) return;
                if (suppliers.Count==0)
                {
                    Msg.Critical("You must select atleast 1 supplier");
                    return;
                }
                setModelForSaving();
                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new CanvassController(command), model);
                    if (command.Commit())  Close();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }
        string generateReference()
        {
            using (var command=new UCommand())
            {
                var controller = new CanvassController(command);
                return controller.GetReference();
            }
        }

        private void CreateCanvass_Load(object sender, EventArgs e)
        {
            InitData();
        }

        void FindPurchaseRequest()
        {

            PRWindow = new BrowsePR();
            PRWindow.OnBrowseSelection += PRWindow_OnBrowseSelection;
            DisplayForms.ViewFormDialog(PRWindow); 
        }

        void IsLocked(bool locked)
        {
            PPU1.OptionsColumn.ReadOnly = locked;
            PPU2.OptionsColumn.ReadOnly = locked;
            PPU3.OptionsColumn.ReadOnly = locked;
            remarks1.OptionsColumn.ReadOnly = locked;
            remarks2.OptionsColumn.ReadOnly = locked;
            remarks3.OptionsColumn.ReadOnly = locked;

            var dsSource = GridControl3.DataSource as BindingList<CanvassDetailEntity>;
            if (suppliers.Count == 0) return;
            if (dsSource.Count == 0) return;

            PPU1.OptionsColumn.ReadOnly = string.IsNullOrWhiteSpace(model.Supplier1Id);
            remarks1.OptionsColumn.ReadOnly = PPU1.OptionsColumn.ReadOnly;
            PPU2.OptionsColumn.ReadOnly = string.IsNullOrWhiteSpace(model.Supplier2Id);
            remarks2.OptionsColumn.ReadOnly = PPU2.OptionsColumn.ReadOnly;
            PPU3.OptionsColumn.ReadOnly = string.IsNullOrWhiteSpace(model.Supplier3Id);
            remarks3.OptionsColumn.ReadOnly = PPU3.OptionsColumn.ReadOnly;
            
        }
        private void PRWindow_OnBrowseSelection(PurchaseRequestEntity PR)
        {
            try
            {
                PRWindow.Close();
                var currentSuppliers = suppliers;
                clear(); 
                suppliers = currentSuppliers;
                if (PR.Items.Count == 0) return;
                prReference.Text = PR.Reference;
                mrftxt.Text = PR.MRFReference;
                branch.EditValue = PR.BranchId;
                remarks.Text = PR.Remarks;
                branch.Enabled = false;
                model.BranchId = PR.BranchId;
                model.PRId = PR.Id;
                model.PRReference = PR.Reference;
                model.MRFId = PR.MRFId;
                model.MRFReference = PR.MRFReference;
                model.Remarks = PR.Remarks;
                remarks.Text = model.Remarks;
                PR.Items.ToList().ForEach(item =>
                {
                    model.Items.Add(new CanvassDetailEntity
                    {
                        ItemId = item.ItemId,
                        ItemCode = item.ItemCode,
                        ItemName = item.ItemName,
                        Qty = item.Qty,
                        UoM = item.UoM,
                        BaseUoM = item.BaseUoM,
                        ConversionFactor = item.ConversionFactor,
                        Converted = item.Converted,
                    });
                }); 
                setSupplier();
                IsLocked(true);

                BandedGridView1.OptionsView.NewItemRowPosition = NewItemRowPosition.None;
                ItemCode.OptionsColumn.ReadOnly = true;
                ItemCode.OptionsColumn.AllowEdit = false;
                ItemName.OptionsColumn.ReadOnly = true;
                ItemName.OptionsColumn.AllowEdit = false;
                Qty.OptionsColumn.ReadOnly = true;
                Qty.OptionsColumn.AllowEdit = false;
                Unit.OptionsColumn.ReadOnly = true;
                Unit.OptionsColumn.AllowEdit = false;
                ItemCode.AppearanceCell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
                ItemName.AppearanceCell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
                Qty.AppearanceCell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
                Unit.AppearanceCell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));

                BandedGridView1.RefreshData();
            }
            catch (Exception ex)
            {
            }
        }

        private void prReference_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            FindPurchaseRequest();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            BrowseSupplier  = new CanvassSupplierSelection(suppliers);
            BrowseSupplier.OnSupplierSelection += BrowseSupplier_OnSupplierSelection;
            DisplayForms.ViewFormDialog(BrowseSupplier);
        }

        private void BrowseSupplier_OnSupplierSelection(List<CanvassSupplierDto> suppliers)
        {
            this.suppliers = suppliers;
            BrowseSupplier.Close(); 
            setSupplier();
        }

        void setSupplier()
        {
            if (suppliers.Count == 0) return; 
            model.Supplier1Id= suppliers.Count > 0 ? suppliers[0]?.SupplierId : "";
            model.Supplier2Id= suppliers.Count > 1 ? suppliers[1]?.SupplierId : "";
            model.Supplier3Id= suppliers.Count > 2 ? suppliers[2]?.SupplierId : "";
            model.Supplier1Name = suppliers.Count > 0 ? suppliers[0]?.SupplierName : "";
            model.Supplier2Name = suppliers.Count > 1 ? suppliers[1]?.SupplierName : "";
            model.Supplier3Name = suppliers.Count > 2 ? suppliers[2]?.SupplierName : "";
            gridBand1.Caption = model.Supplier1Name;
            gridBand2.Caption = model.Supplier2Name;
            gridBand3.Caption = model.Supplier3Name;
            gridBand1.Tag = model.Supplier1Id;
            gridBand2.Tag = model.Supplier2Id;
            gridBand3.Tag = model.Supplier3Id;
            gridBand1.Visible = suppliers.Count > 0;
            gridBand2.Visible = suppliers.Count > 1;
            gridBand3.Visible = suppliers.Count > 2;
            var dsSource = GridControl3.DataSource as BindingList<CanvassDetailEntity>;
            foreach (var item in dsSource)
            {
                if (model.Supplier1Id != item.Supplier1Id)
                {
                    item.PPU1 = 0;
                    item.Total1 = 0;
                    item.Supplier1Awarded = 0;
                    item.Supplier1Remarks = "";
                }
                if (model.Supplier2Id != item.Supplier2Id)
                {
                    item.PPU2 = 0;
                    item.Total2 = 0;
                    item.Supplier2Awarded = 0;
                    item.Supplier2Remarks = "";
                }
                if (model.Supplier3Id != item.Supplier3Id)
                {
                    item.PPU3 = 0;
                    item.Total3 = 0;
                    item.Supplier3Awarded = 0;
                    item.Supplier3Remarks = "";
                }

                item.Supplier1Id = model.Supplier1Id;
                item.Supplier2Id = model.Supplier2Id;
                item.Supplier3Id = model.Supplier3Id;
                item.Supplier1Name = model.Supplier1Name;
                item.Supplier2Name = model.Supplier2Name;
                item.Supplier3Name = model.Supplier3Name;
            }
            IsLocked(true);
            BandedGridView1.RefreshData();
        }
        private void BandedGridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            try
            {
                var model = BandedGridView1.GetRow(e.RowHandle) as CanvassDetailEntity;
                if (e.Column.FieldName == nameof(CanvassDetailEntity.PPU1)  || e.Column.FieldName == nameof(CanvassDetailEntity.Qty)) model.Total1 =(decimal) model.Qty * model.PPU1;
                if (e.Column.FieldName == nameof(CanvassDetailEntity.PPU2)  || e.Column.FieldName == nameof(CanvassDetailEntity.Qty)) model.Total2 =(decimal) model.Qty * model.PPU2;
                if (e.Column.FieldName == nameof(CanvassDetailEntity.PPU3)  || e.Column.FieldName == nameof(CanvassDetailEntity.Qty)) model.Total3 =(decimal) model.Qty * model.PPU3;
            }
            catch (Exception ex)
            {
            }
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
                var controller = new  CanvassController(command);
                controller.UpdateStatus(model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();
        }
        

        private void prReference_Click(object sender, EventArgs e)
        {
            FindPurchaseRequest();
        }

        private void panelControl1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void BandedGridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {

            try
            {
                GridView view = sender as GridView;
                if (e.Column.FieldName == nameof(CanvassDetailEntity.UoM))
                {
                    string ItemId = (string)view.GetRowCellValue(e.RowHandle, nameof(CanvassDetailEntity.ItemId));
                    e.RepositoryItem = uomManager.FindRepo(ItemId);
                }
                else if (e.Column.FieldName == nameof(CanvassDetailEntity.Qty))
                {
                    var detail = view.GetFocusedRow() as CanvassDetailEntity;
                    if (detail == null) return;
                    detail.Converted = UnitConverter.ToBase(detail.Qty, detail.ConversionFactor);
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
                var detail = BandedGridView1.GetFocusedRow() as CanvassDetailEntity;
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
                var detail = BandedGridView1.GetFocusedRow() as CanvassDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.UoM = repo.UoM;
            }
            catch (Exception ex)
            {
            }
        }
        void cancel()
        {
            if (!Msg.ContinueCancelling()) return;
            using (var command = new UCommand())
            {
                var controller = new CanvassController(command);
                model.Status = "Cancelled";
                Transaction.ValidateAndSaveEntity(controller,  model);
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
                var controller = new CanvassController(command);
                controller.UpdateStatus(model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();
        }

        private void bandedGridView2_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            try
            {
                if (e.Column.FieldName == "Supplier1Awarded" && (double)e.CellValue > 0)
                {
                    e.Appearance.BackColor = Color.FromArgb(31, 166, 187);
                    e.Appearance.ForeColor = Color.White;
                    e.Appearance.Font = new Font(e.Appearance.Font.FontFamily, e.Appearance.Font.Size, FontStyle.Bold);
                }
                else if (e.Column.FieldName == "Supplier2Awarded" && (double)e.CellValue > 0)
                {
                    e.Appearance.BackColor = Color.FromArgb(31, 166, 187);
                    e.Appearance.ForeColor = Color.White;
                }

                else if (e.Column.FieldName == "Supplier3Awarded" && (double)e.CellValue > 0)
                {
                    e.Appearance.BackColor = Color.FromArgb(31, 166, 187);
                    e.Appearance.ForeColor = Color.White;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void declinemenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void newMenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            clear();
        }

        private void CancelMenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            cancel();
        }

        private void declinemenu_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Decline();
        }

        private void approvemenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Approve();
        }

        private void saveMenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FindPurchaseRequest();
        }
    }
}