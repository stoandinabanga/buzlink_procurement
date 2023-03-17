using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Buzlink.Procurement.UI
{
    public partial class CanvassAwarding  : DevExpress.XtraEditors.XtraForm
    {
        private CanvassEntity model;
        private List<CanvassSupplierDto> suppliers;
        private DynamicUoMRepoManager uomManager;
        private CanvassSupplierSelection BrowseSupplier;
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
        public CanvassAwarding(CanvassEntity model)
        {
            try
            {
                InitializeComponent();
                clear();

                uomManager = new DynamicUoMRepoManager();
                uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent; ;
                this.model = model;
                GridControl3.DataSource = new BindingList<CanvassDetailEntity>(model.Items);
                transDate.DateTime = model.TransDate;
                reference.Text = model.Reference;
                branch.EditValue = model.BranchId;
                branch.Enabled = false;
                remarks.Text = model.Remarks;
                prtxt.Text = model.PRReference;
                mrftxt.Text = model.MRFReference;
                preparedname.Text = model.PreparedBy;
                preparedPosition.Text = model.PreparedPosition;
                preparedDate.DateTime = model.PreparedDate;
                approvername.EditValue = model.ApprovedById;
                approverPosition.Text = model.ApprovedPosition;
                approvedDate.DateTime = model.ApprovedDate;
              
                if (model.Status == "Approved")
                {
                    approvername.Enabled = false;
                    approverPosition.Enabled = false;
                }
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

            }
            catch (Exception ex)
            {
            }
        }
        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //clear and browse PR
            clear();
        }
        void InitData()
        {
            branch.Properties.DataSource = globalInfo.Branches();
        }
        void clear()
        {
            InitData();
            suppliers = new List<CanvassSupplierDto>();
            model = new CanvassEntity();
            GridControl3.DataSource = new BindingList<CanvassDetailEntity>(model.Items);
            gridBand1.Visible = false;
            gridBand2.Visible = false;
            gridBand3.Visible = false;
            gridBand1.Caption = "";
            gridBand2.Caption = "";
            gridBand3.Caption = "";
            gridBand1.Tag = "";
            gridBand2.Tag = "";
            gridBand3.Tag = "";  
            branch.Enabled = true;
            branch.EditValue = "";
            prtxt.Text = "";
            mrftxt.Text = "";
            remarks.Text = "";
            preparedname.Text = globalInfo.user().FullName;
            preparedPosition.Text = globalInfo.user().Position;
            approvername.Properties.DataSource = globalInfo.user();
            repoItemCode.DataSource = globalInfo.Items();
            repoItemDescription.DataSource = globalInfo.Items();
            branch.Properties.DataSource = globalInfo.Branches();
            approvedDate.DateTime = DateTime.Today;
            approvername.Enabled = true;
            approverPosition.Enabled = true;
            IsLocked(); 

        }
        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }
        void setModelForSaving()
        {
            model.IsAwarded = true;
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
            model.PreparedDate = preparedDate.DateTime;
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
        bool validation()
        {
            foreach (var item in model.Items)
            {
                if (item.Qty < (item.Supplier1Awarded + item.Supplier2Awarded + item.Supplier3Awarded))
                {
                    Msg.Critical($"Awarded quantity is morethan the requested quantity for item  {item.ItemName}");
                    return false;
                }

                if (item.Qty > (item.Supplier1Awarded + item.Supplier2Awarded + item.Supplier3Awarded))
                {
                    var res=Msg.MessageWhat($"Awarded quantity is lesserthan the requested quantity for item {item.ItemName}, Do you want to continue?");
                    if (res) continue;
                    else  return false;
                }
            }
            return true;
        }
        void save()
        {
            try
            {
                BandedGridView1.EndEdit();
                if (!validation()) return; 
                if (!Msg.ContinueSaving()) return;
                setModelForSaving(); 
                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new CanvassController(command), model);
                    if (command.Commit())
                    {
                        DialogResult = System.Windows.Forms.DialogResult.OK;
                    }
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }
        private void CreateCanvass_Load(object sender, EventArgs e)
        {
            InitData();
        }
        void IsLocked()
        {
            colSupplier1Awarded.OptionsColumn.ReadOnly = string.IsNullOrWhiteSpace(model.Supplier1Id);
            colSupplier2Awarded.OptionsColumn.ReadOnly = string.IsNullOrWhiteSpace(model.Supplier2Id);
            colSupplier3Awarded.OptionsColumn.ReadOnly = string.IsNullOrWhiteSpace(model.Supplier3Id);
        }
     
        void setSupplier()
        {
            var dsSource = GridControl3.DataSource as BindingList<CanvassDetailEntity>;
            if (suppliers.Count == 0) return;
            if (dsSource.Count == 0) return;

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
            IsLocked();
            BandedGridView1.RefreshData();
        }
        private void BandedGridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            try
            {
                var model = BandedGridView1.GetRow(e.RowHandle) as CanvassDetailEntity;
                if (e.Column.FieldName == "Supplier1Awarded") model.AwardTotal1 =  model.PPU1 * (decimal)model.Supplier1Awarded;
                if (e.Column.FieldName == "Supplier2Awarded") model.AwardTotal2 =  model.PPU2 * (decimal)model.Supplier2Awarded;
                if (e.Column.FieldName == "Supplier3Awarded") model.AwardTotal3 = model.PPU3 * (decimal)model.Supplier3Awarded;
            }
            catch (Exception ex)
            {
            }
        }
        void UpDateStatus()
        {
            if (model == null) return;
            if (!Msg.ContinueApproving()) return;
            model.Status = "Approved";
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

        private void BandedGridView1_CellValueChanging(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            //try
            //{
            //    var model = BandedGridView1.GetRow(e.RowHandle) as CanvassDetailEntity;
            //    if (e.Column.FieldName == nameof(CanvassDetailEntity.Supplier1Awarded))  
            //    {
            //        if(model.Qty< model.Supplier1Awarded+ model.Supplier2Awarded + model.Supplier3Awarded +)
            //    }
            //    if (e.Column.FieldName == "Supplier2Awarded") model.AwardTotal2 = model.PPU2 * (decimal)model.Supplier2Awarded;
            //    if (e.Column.FieldName == "Supplier3Awarded") model.AwardTotal3 = model.PPU3 * (decimal)model.Supplier3Awarded;
            //}
            //catch (Exception ex)
            //{
            //}
        }
    }
}