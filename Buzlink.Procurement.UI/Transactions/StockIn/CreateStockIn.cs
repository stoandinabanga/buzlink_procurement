using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.BandedGrid;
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
    public partial class CreateStockIn : DevExpress.XtraEditors.XtraForm
    {
        private StockInEntity model;
        private DynamicUoMRepoManager uomManager;

        public CreateStockIn()
        {
            InitializeComponent();
            Clear();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
        }
        public CreateStockIn(StockInEntity model)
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
                var detail = row as StockInDetailEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
                detail.Converted = UnitConverter.ToBase(detail.ReceivedQty, packing.Qty);
            }
            catch (Exception ex)
            {
            }
        }

        private void checkEdit3_CheckedChanged(object sender, EventArgs e)
        { 
        }

        private void directOption_CheckedChanged(object sender, EventArgs e)
        {
            optionSelected();
        }

        void optionSelected()
        {
            //model.Items.Clear();
            bool isDirect = directOption.Checked;
            gridBand1.Visible = !isDirect;
            gridBand1.OptionsBand.ShowInCustomizationForm=!isDirect;
            gridColumn3.OptionsColumn.ShowInCustomizationForm = !isDirect;
            gridColumn4.OptionsColumn.ShowInCustomizationForm = !isDirect;
            xcol.Visible = isDirect;
            //bandedGridView1.OptionsBehavior.ReadOnly = !isDirect;
            //bandedGridView1.OptionsBehavior.Editable = isDirect;
            for (int i = 0; i < bandedGridView1.Columns.Count-1; i++)
            {
                var currentCol = bandedGridView1.Columns[i];
                if (currentCol == colrrqty || currentCol == colrruom || currentCol == colremarks)
                {
                    currentCol.OptionsColumn.ReadOnly = false;
                    currentCol.OptionsColumn.AllowEdit = true;
                    continue;
                }

                currentCol.OptionsColumn.ReadOnly = !isDirect;
                currentCol.OptionsColumn.AllowEdit = isDirect;
            }

            if (isDirect)
            {
                bandedGridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
                poReference.Enabled = false;
                poReference.Text = "";
                model.typeId = "";
                model.typeReference = "";
                poReference.Text = model.typeReference;
            }
            else if (pooptions.Checked)
            {
                gridBand1.Caption = "PO";
                poNo.Text = "PO #";
                bandedGridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None;
            }
            else if(transferOption.Checked)
            {
                gridBand1.Caption = "Transfer";
                poNo.Text = "Transfer #";
                bandedGridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None;
            }
        }

        void Clear()
        { 
            try
            {
                //new DataManager().InitializedAll();
                model = new StockInEntity();
                gridControl1.DataSource = new BindingList<StockInDetailEntity>(model.Items);
                preparedDate.DateTime = DateTime.Today;
                transDate.DateTime = DateTime.Today;
                branch.EditValue = "";
                poReference.EditValue = "";
                remarks.Text = "";
                preparedname.Text = globalInfo.user.FullName;
                preparedPosition.Text = globalInfo.user.Position;
                approvername.Properties.DataSource = globalInfo.Users;
                repoItemCode.DataSource = globalInfo.Items;
                repoItemDescription.DataSource = globalInfo.Items;
                branch.Properties.DataSource = globalInfo.Branches;
                supplier.Properties.DataSource = globalInfo.Suppliers;
                approvedDate.DateTime = DateTime.Today;
                approvername.Enabled = true;
                approverPosition.Enabled = true;
                optionSelected();
                using (var command = new UCommand())
                {
                    var controller = new StockInController(command);
                    reference.EditValue = controller.getReference();
                }
            }
            catch (Exception ex)
            {
            }
        }

        bool validateRR()
        {
            if (directOption.Checked) return true; 
            if (model.Items.Count==0)
            {
                Msg.Critical("No items to receive");
                return false;
            }
            //foreach (var item in  model.Items)
            //{
            //    if(item.ReceivedQty> item.BalanceQty)
            //    {
            //        Msg.Critical("Received Quantity if morethan the balance Qty");
            //        return false;
            //    }
            //}
          return true;

        }
        void save()
        {
            try
            {
                if (!validateRR()) return;
                if (!Msg.ContinueSaving()) return;
                var type= directOption.Checked ? STOCKINTYPE.DIRECT : pooptions.Checked ? STOCKINTYPE.PO : STOCKINTYPE.TRANSFER;
                model.TransDate = transDate.DateTime;
                model.Reference = reference.Text;
                model.Remarks = remarks.Text;

                model.type = (int)type;
                model.BranchIdTo = branch.EditValue.ToStringObject() ;
                model.SupplierId = supplier.EditValue.ToStringObject();
                model.SupplierName = supplier.Text;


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
                    Transaction.ValidateAndSaveEntity(new StockInController(command), model);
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
        }
        private void barButtonItem17_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BrowseTransaction();
        }

        private void CreateStockIn_Load(object sender, EventArgs e)
        {
           
        }

        private void repositoryItemButtonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            bandedGridView1.DeleteSelectedRows();
        }

        private void transferOption_CheckedChanged(object sender, EventArgs e)
        {
            optionSelected();
            BrowseTransaction();
        }

        private void pooptions_CheckedChanged(object sender, EventArgs e)
        {
            optionSelected();
            BrowseTransaction();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Clear();
        }

        private void barButtonItem18_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BrowseTransaction();
        }

        private void repoItemDescription_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var repo = (sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity;
                var detail = bandedGridView1.GetFocusedRow() as  StockInDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.ReceivedUoM = repo.UoM;
                detail.BaseUoM = repo.UoM;
                detail.ConversionFactor =  1;
                detail.Converted =  1;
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
                var detail = bandedGridView1.GetFocusedRow() as StockInDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.ReceivedUoM = repo.UoM;
                detail.BaseUoM = repo.UoM;
                detail.ConversionFactor = 1;
                detail.Converted = 1;
            }
            catch (Exception ex)
            {
            }

        }

        private void bandedGridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            try
            {
                BandedGridView view = sender as BandedGridView;
                if (e.Column.FieldName == nameof(StockInDetailEntity.ReceivedUoM))
                {
                    string ItemId = (string)view.GetRowCellValue(e.RowHandle, "ItemId");
                    if (string.IsNullOrWhiteSpace(ItemId)) return;
                    e.RepositoryItem = uomManager.FindRepo(ItemId);
                }
                else if (e.Column.FieldName == nameof(StockInDetailEntity.ReceivedQty))
                {
                    var detail = view.GetFocusedRow() as StockInDetailEntity;
                    if (detail == null) return;
                    detail.Converted = UnitConverter.ToBase(detail.ReceivedQty, detail.ConversionFactor);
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

                 UpdateStatus(STOCKINSTATUS.Cancelled); 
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

            UpdateStatus(STOCKINSTATUS.Declined);
        }

        void Approve()
        {
            if (!Msg.ContinueApproving()) return;
            if (model.Status != "For Approval")
                Msg.Critical("Only for approval transaction can be approve");

                UpdateStatus(STOCKINSTATUS.Approved);
        }

        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Cancel();
        }

        void UpdateStatus(STOCKINSTATUS status )
        {
            try
            {
                if (model.Id == "") return;
                if (!Msg.ContinueApproving()) return;
                using (var command = new UCommand())
                {
                    var controller = new StockInController(command);
                    model.Status = Enum.GetName(typeof(STOCKINSTATUS),status) ;
                    controller.UpdateStatus(model);
                    command.Commit();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }
         
        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Approve();
        }

        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Decline();
        }
    } 
}