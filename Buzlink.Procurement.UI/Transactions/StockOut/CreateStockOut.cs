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

        public CreateStockOut()
        {
            InitializeComponent();
            Clear();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
        }
        public CreateStockOut(StockOutEntity model)
        {
            InitializeComponent();
            Clear();
            this.model = model;
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
        }

        private void UomManager_UoMSelectedItemChangedEvent(Domain.PackingEntity packing, Domain.PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as StockOutDetailEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
                detail.Converted = UnitConverter.ToBase(detail.Qty, packing.Qty);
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
                preparedDate.DateTime = DateTime.Today;
                transDate.DateTime = DateTime.Today;
                branch.EditValue = "";
                mrftxt.EditValue = "";
                remarks.Text = "";
                preparedname.Text = globalInfo.user.FullName;
                preparedPosition.Text = globalInfo.user.Position;
                approvername.Properties.DataSource = globalInfo.Users;
                repoItemCode.DataSource = globalInfo.Items;
                repoItemDescription.DataSource = globalInfo.Items;
                branch.Properties.DataSource = globalInfo.Branches;
                approvedDate.DateTime = DateTime.Today;
                approvername.Enabled = true;
                approverPosition.Enabled = true;
                optionSelected();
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



        private void checkEdit4_CheckedChanged(object sender, EventArgs e)
        {
            //TODO set branch to destination branch except current User Branch
            //else set to current User Branch
            optionSelected();
        }
        void optionSelected()
        {
            branch.Enabled = optiontransfer.Checked;
        }

        private void repoItemDescription_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var repo = (sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity;
                var detail = gridView1.GetFocusedRow() as StockOutDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.UoM = repo.UoM;
                detail.BaseUoM = repo.UoM;
                detail.ConversionFactor = 1;
                detail.Converted = 1;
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
                var detail = gridView1.GetFocusedRow() as StockOutDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.UoM = repo.UoM;
                detail.BaseUoM = repo.UoM;
                detail.ConversionFactor = 1;
                detail.Converted = 1;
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
            gridView1.DeleteSelectedRows();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Clear();
        }

        void save()
        {
            try
            {
                if (!Msg.ContinueSaving()) return;
                var type =optiontransfer.Checked ? STOCKOUTTYPE.TRANSFER :  optionconsumption.Checked ? STOCKOUTTYPE.CONSUMPTION : optionwastage.Checked ?  STOCKOUTTYPE.WASTAGE : STOCKOUTTYPE.EXPIRED;
                model.TransDate = transDate.DateTime;
                model.Reference = reference.Text;
                model.Remarks = remarks.Text;
                model.StockOutType = (int)type;
                model.BranchId = globalInfo.user.Branch.BranchId;
                model.TransferToBranchId = branch.EditValue.ToStringObject();

                model.PreparedBy = globalInfo.user.FullName;
                model.PreparedPosition = globalInfo.user.Position;
                model.PreparedDate = preparedDate.DateTime;
                model.PreparedById = globalInfo.user.Id;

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
            DisplayForms.ViewFormDialog(new BrowseMRF());
        }
        private void mrftxt_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            BrowseTransaction();
        }

        private void CreateStockOut_Load(object sender, EventArgs e)
        {

        }

        private void gridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                if (e.Column.FieldName == nameof(StockOutDetailEntity.UoM))
                {
                    string ItemId = (string)view.GetRowCellValue(e.RowHandle, "ItemId");
                    if (string.IsNullOrWhiteSpace(ItemId)) return;
                    e.RepositoryItem = uomManager.FindRepo(ItemId);
                }
                else if (e.Column.FieldName == nameof(StockOutDetailEntity.Qty))
                {
                    var detail = view.GetFocusedRow() as StockOutDetailEntity;
                    if (detail == null) return;
                    detail.Converted = UnitConverter.ToBase(detail.Qty, detail.ConversionFactor);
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
                if (model.Status != "For Approval")
                    Msg.Critical("Only for approval transaction can be cancelled");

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
    }
}