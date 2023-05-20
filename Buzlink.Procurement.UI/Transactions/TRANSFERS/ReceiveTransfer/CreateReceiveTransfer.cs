using Buzlink.Common.Domain;
using Buzlink.Extensions;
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
    public partial class CreateReceiveTransfer  : DevExpress.XtraEditors.XtraForm
    {
        private BrowsePO POFORM;
        private BrowseTransfer  transferForm ;
        private ENTRY_TYPE type;

        private StockTransferReceivingEntity model;
        private DynamicUoMRepoManager uomManager;

        public CreateReceiveTransfer()
        {
            InitializeComponent();
            clear();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
        }
        public CreateReceiveTransfer(StockTransferReceivingEntity model,ENTRY_TYPE type)
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            clear();
            this.model = model;
            //var type = directOption.Checked ? STOCKINTYPE.DIRECT : pooptions.Checked ? STOCKINTYPE.PO : STOCKINTYPE.TRANSFER;

            gridControl1.DataSource = model.Items;
            branch.EditValue = model.BranchId;
            branch.Enabled = false;
            TransactionReference.Text = model.TransferReference;
            reference.Text = model.Reference;
            transDate.DateTime = model.TransDate;
            remarks.Text = model.Remarks;
            prepareComponent.setData(model.PreparedBy, model.PreparedPosition, model.PreparedDate, model.PreparedById);
        }

        private void UomManager_UoMSelectedItemChangedEvent(Domain.PackingEntity packing, Domain.PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as StockInDetailEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
                detail.Converted = UnitConverter.ToBase(detail.ReceivedQty, packing.Qty);
                updateTotal(detail);
            }
            catch (Exception ex)
            {
            }
        }

        void updateTotal(StockInDetailEntity detail   )
        {
            try
            {
                if (detail == null) return;
                detail.Total = 0;
                if (string.IsNullOrWhiteSpace(detail.ReceivedUoM)) return;
                if (detail.ReceivedUoM == detail.UoM || detail.BalanceQty==0)
                {
                    detail.Total = detail.Price * (decimal)detail.ReceivedQty;
                }
                else
                {
                    detail.Total = detail.Price * (decimal)detail.Converted;
                }

                //for Direct StockIn or Not base Qty
                //if (!isBase || detail.BalanceQty == 0) detail.Total = detail.Price * (decimal)detail.ReceivedQty;
                //if (detail.BalanceQty != 0)
                //{
                //    if (isBase) detail.Total = detail.Price * (decimal)detail.ReceivedQty;
                //}
                //else 
                //{
                //    detail.Total = detail.Price * (decimal)detail.ReceivedQty;
                //}

            }
            catch (Exception ex)
            {
            }
        }
         

        void optionSelected()
        {
            model.TransferRequestId = "";
            model.TransferRequestReference = "";
            model.TransferId = "";
            model.TransferReference = "";
            TransactionReference.Text = "";
            bool isDirect = false;
            gridBand1.Visible = !isDirect;
            gridBand1.OptionsBand.ShowInCustomizationForm=!isDirect;
            colqty.OptionsColumn.ShowInCustomizationForm = !isDirect;
            coluom.OptionsColumn.ShowInCustomizationForm = !isDirect;
            browsemenu.Visibility = isDirect ? DevExpress.XtraBars.BarItemVisibility.Never : DevExpress.XtraBars.BarItemVisibility.Always;
            xcol.Visible = isDirect;
            branch.Enabled = isDirect;
            bandedGridView1.OptionsView.NewItemRowPosition = isDirect ?  DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom : DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None;
            gridBand1.Visible = !isDirect; 
            TransactionReference.Enabled = isDirect;  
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
        }

        void clear()
        { 
            try
            {
                //new DataManager().InitializedAll();
                model = new  StockTransferReceivingEntity();
                gridControl1.DataSource = model.Items;
                optionSelected();
                transDate.DateTime = DateTime.Today;
                branch.EditValue = "";
                branch.Enabled =  true;
                total.OptionsColumn.ReadOnly = true;
                total.OptionsColumn.AllowEdit = false;
                colqty.OptionsColumn.ReadOnly = true;
                colqty.OptionsColumn.AllowEdit = false;
                coluom.OptionsColumn.ReadOnly = true;
                coluom.OptionsColumn.AllowEdit = false;
                TransactionReference.Text = "";
                remarks.Text = "";
                var user = globalInfo.user();
                prepareComponent.setData(user.FullName, user.Position, DateTime.Today, user.Id);
                repoItemCode.DataSource = globalInfo.Items();
                repoItemDescription.DataSource = globalInfo.Items();
                branch.Properties.DataSource = globalInfo.user().Branches; 
                branch.EditValue = globalInfo.user().Branch.Id;
                fromBranch.Properties.DataSource = globalInfo.Branches();
                using (var command = new UCommand())
                {
                    var controller = new StockInController(command);
                    reference.EditValue = controller.GetReference();
                }
            }
            catch (Exception ex)
            {
            }
        }

        bool validateRR()
        {
            //model.Items.RemoveAll(x=>x.ReceivedQty==0);
            if (model.Items.Count==0)
            {
                Msg.Critical("No items to receive");
                return false; 
            }
            var totalQty = model.Items.Sum(x => x.ReceivedQty);
            if (totalQty==0)
            {
                Msg.Critical("Cannot proceed zero quantity.");
                return false;
            }
            //if ( pooptions.Checked &&  string.IsNullOrWhiteSpace(supplier.EditValue.ToStringObject()))
            //{
            //    Msg.Critical("Supplier is required");
            //    return false;
            //}

            //var IsSupplierRequire =  DataManager.globalInfo.AppSettings.FirstOrDefault(x => x.group == "Other" && x.Description == "StockInSupplier")?.value ?? false;
            //if (IsSupplierRequire && directOption.Checked  && string.IsNullOrWhiteSpace(supplier.EditValue.ToStringObject()))
            //{
            //    Msg.Critical("Supplier is required");
            //    return false;
            //}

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
                if (model.Status == "Locked" || model.Status == "Cancelled") return;
                if (type == ENTRY_TYPE.VIEW || type == ENTRY_TYPE.APPROVAL) return;
                bandedGridView1.EndEdit();
                if (!validateRR()) return;
                if (!Msg.ContinueSaving()) return;
               
                model.TransDate = transDate.DateTime;
                model.Reference = reference.Text;
                model.Remarks = remarks.Text;
                model.BranchId = branch.EditValue.ToStringObject() ;
                model.PreparedBy = globalInfo.user().FullName;
                model.PreparedPosition = globalInfo.user().Position;
                model.PreparedDate = prepareComponent.Date;
                model.PreparedById = globalInfo.user().Id;
                 
                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new StockInController(command), model);
                    if (command.Commit()) clear();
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
            transferForm = new BrowseTransfer();
            transferForm.OnBrowseSelection += POFORM_OnBrowseSelection;
            DisplayForms.ViewFormDialog(transferForm);
        }


        private void POFORM_OnBrowseSelection(StockTransferEntity  transfer)
        {
            try
            {
                clear();
                POFORM.Close();
                remarks.Text = transfer.Remarks;
                TransactionReference.Text = transfer.Reference;
                branch.EditValue = transfer.ToBranchId;
                branch.Enabled = false;
                fromBranch.Enabled = false;
                fromBranch.EditValue = transfer.FromBranchId;
                model.Remarks = transfer.Remarks;
                model.TransferRequestId = transfer.RequestId;
                model.TransferRequestReference = transfer.RequestReference;
                model.TransferReference = transfer.Id;
                model.TransferId = transfer.Reference;
                model.BranchId = transfer.ToBranchId;
                model.FromBranchId = transfer.FromBranchId;

                foreach (var item in transfer.Items)
                {
                    model.Items.Add(new  StockTransferReceivingDetailEntity
                    {
                        ItemId = item.ItemId,
                        ItemCode = item.ItemCode,
                        ItemName = item.ItemName,
                        BalanceQty = item.Qty,
                        UoM = item.UoM,
                        Price = item.Price,
                        Total = item.Total,
                        ReceivedQty = item.Qty,
                        ReceivedUoM = item.UoM,
                        BaseUoM = item.BaseUoM,
                        ConversionFactor = item.ConversionFactor,
                        Converted = item.Converted,
                    });
                }

                bandedGridView1.RefreshData();
            }
            catch (Exception ex)
            { 
            }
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

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            clear();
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
                var detail = bandedGridView1.GetFocusedRow() as StockInDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.ReceivedUoM = repo.UoM;
                detail.BaseUoM = repo.UoM;
                detail.ConversionFactor = 1;
                detail.Converted = 1;

                updateTotal(detail);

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

                    updateTotal(detail);
                }
            }
            catch (Exception ex)
            {
            }
        } 

    } 
}