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
    public partial class CreateStockOut : DevExpress.XtraEditors.XtraForm
    {

        private StockOutEntity model;
        private DynamicUoMRepoManager uomManager;
        private BrowseMRF MRF_WINDOW;
        private STOCKOUTTYPE type;

        public CreateStockOut(STOCKOUTTYPE type)
        {
            InitializeComponent();
            this.type = type;
            Clear();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
        }
        public CreateStockOut(STOCKOUTTYPE type,StockOutEntity model)
        {
            InitializeComponent();
            this.type = type;
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            Clear();
            this.model = model;
            IsLock(!string.IsNullOrWhiteSpace(model.MRFId));
            switch (model.StockOutType)
            {
                case 0:
                    optiontransfer.Checked = true;
                    break;
                case 1:
                    optionconsumption.Checked = true;
                    break;
                case 2:
                    optionwastage.Checked = true;
                    break;
                case 3:
                    optionexpired.Checked = true;
                    break;
                default:
                    optiontransfer.Checked = true;
                    break;
            }
            mrftxt.Text = model.MRF;

            fromBranch.EditValue = model.FromBranchId;
            toBranch.EditValue = model.ToBranchId;
            fromBranch.Enabled = false;
            toBranch.Enabled = false;

            reference.Text = model.Reference;
            transDate.DateTime = model.TransDate;
            remarks.Text = model.Remarks;
            gridControl1.DataSource = new BindingList<StockOutDetailEntity>(model.Items);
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
        }
        private void UomManager_UoMSelectedItemChangedEvent(Domain.PackingEntity packing, Domain.PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as StockOutDetailEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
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
                preparedDate.DateTime = DateTime.Today;
                transDate.DateTime = DateTime.Today;
                mrftxt.EditValue = "";
                remarks.Text = "";
                approvedDate.DateTime = DateTime.Today;
                approvername.Enabled = true;
                approverPosition.Enabled = true;

                preparedname.Text = globalInfo.user().FullName;
                preparedPosition.Text = globalInfo.user().Position;
                approvername.Properties.DataSource = globalInfo.user();
                repoItemCode.DataSource = globalInfo.Items();
                repoItemDescription.DataSource = globalInfo.Items();
                fromBranch.Properties.DataSource = globalInfo.Branches();
                toBranch.Properties.DataSource = globalInfo.Branches();

                fromBranch.EditValue = globalInfo.user().Branch.BranchId;
                toBranch.EditValue = globalInfo.user().Branch.BranchId;

                labelControl12.Text = type == STOCKOUTTYPE.TRANSFER ? "From" : "Branch";
                labelControl4.Visible= type == STOCKOUTTYPE.TRANSFER ;
                toBranch.Visible= type == STOCKOUTTYPE.TRANSFER ;
            
                labelControl4.Text = optiontransfer.Checked ? "To Branch" : "Branch";
                optiontransfer.Checked = type == STOCKOUTTYPE.TRANSFER;
                optionconsumption.Checked = type == STOCKOUTTYPE.CONSUMPTION;
                optionwastage.Checked = type == STOCKOUTTYPE.WASTAGE;
                optionexpired.Checked = type == STOCKOUTTYPE.EXPIRED;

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
                if(type==STOCKOUTTYPE.TRANSFER && fromBranch.EditValue == toBranch.EditValue)
                {
                    Msg.Critical("Destination branch cannot be thesame with the source.");
                    return;
                }
                if (!Msg.ContinueSaving()) return;
                model.TransDate = transDate.DateTime;
                model.Reference = reference.Text;
                model.Remarks = remarks.Text;
                model.StockOutType = (int)type;
                model.FromBranchId = fromBranch.EditValue.ToStringObject();
                model.ToBranchId = toBranch.EditValue.ToStringObject();
                
                model.PreparedBy = globalInfo.user().FullName;
                model.PreparedPosition = globalInfo.user().Position;
                model.PreparedDate = preparedDate.DateTime;
                model.PreparedById = globalInfo.user().Id;

                if (approvername.ItemIndex > -1 && model.Status == "For Approval")
                {
                    model.ApprovedBy = approvername.Text;
                    model.ApprovedPosition = approverPosition.Text;
                    model.ApprovedDate = approvedDate.DateTime;
                    model.ApprovedById = (string)approvername.EditValue;
                }

                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new StockOutController(command), model);
                    if (command.Commit()) Clear();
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
            branch.ReadOnly = locked;
            branch.Enabled = !locked;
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


        void Cancel()
        {
            try
            {
                if (!Msg.ContinueCancelling()) return;
                if (model.Status != "For Approval") Msg.Critical("Only for approval transaction can be cancelled");
                UpdateStatus(STOCKOUTSTATUS.Cancelled);
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }

        void Decline()
        {
            if (!Msg.ContinueDeclining()) return;
            if (model.Status != "For Approval")
                Msg.Critical("Only for approval transaction can be decline");

            UpdateStatus(STOCKOUTSTATUS.Declined);
        }

        void Approve()
        {
            if (!Msg.ContinueApproving()) return;
            if (model.Status != "For Approval")
                Msg.Critical("Only for approval transaction can be approve");

            UpdateStatus(STOCKOUTSTATUS.Approved);
        }

        void UpdateStatus(STOCKOUTSTATUS status)
        {
            try
            {
                if (model.Id == "") return;
                if (!Msg.ContinueApproving()) return;
                using (var command = new UCommand())
                {
                    var controller = new StockOutController(command);
                    model.Status = Enum.GetName(typeof(STOCKOUTSTATUS), status);
                    controller.UpdateStatus(model);
                    command.Commit();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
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
            Cancel();
        }

        private void fromBranch_EditValueChanged(object sender, EventArgs e)
        {
            toBranch.EditValue = fromBranch.EditValue;
            toBranch.Enabled = type != STOCKOUTTYPE.TRANSFER;
        }
    }
}