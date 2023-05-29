using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.BandedGrid;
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
    public partial class CreateTransferReceving: DevExpress.XtraEditors.XtraForm
    {
        private BrowseTransfer  transferForm ;
        private  StockTransferReceivingEntity model;
        private DynamicUoMRepoManager uomManager;
        private ENTRY_TYPE type;
        public CreateTransferReceving( )
        {
            InitializeComponent();
            clear();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
        }
        public CreateTransferReceving(StockTransferReceivingEntity model,ENTRY_TYPE type)
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            clear();
            this.type = type;
            EnableControls(); 
            TransactionReference.ReadOnly = true;
            branch.Enabled = false;
            fromBranch.Enabled = false;
            this.model = model;
            //var type = directOption.Checked ? STOCKINTYPE.DIRECT : pooptions.Checked ? STOCKINTYPE.PO : STOCKINTYPE.TRANSFER;
            gridControl1.DataSource = model.Items;
            branch.EditValue = model.BranchId; 
            TransactionReference.Text = model.TransferReference;
            reference.Text = model.Reference;
            transDate.DateTime = model.TransDate;
            remarks.Text = model.Remarks;
            preparedComponent.setData(model.PreparedBy, model.PreparedPosition, model.PreparedDate, model.PreparedById);

        }

        private void UomManager_UoMSelectedItemChangedEvent(Domain.PackingEntity packing, Domain.PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as StockTransferReceivingDetailEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
                detail.Price = packing.Cost;
                detail.Converted = UnitConverter.ToBase(detail.ReceivedQty, packing.Qty);
                updateTotal(detail);
            }
            catch (Exception ex)
            {
            }
        }

        void updateTotal(StockTransferReceivingDetailEntity detail   )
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

        private void checkEdit3_CheckedChanged(object sender, EventArgs e)
        { 
        }
       
        void optionSelected(bool isDirect)
        {
            TransactionReference.Text = "";
            gridBand1.Visible = !isDirect;
            gridBand1.OptionsBand.ShowInCustomizationForm=!isDirect;
            colqty.OptionsColumn.ShowInCustomizationForm = !isDirect;
            coluom.OptionsColumn.ShowInCustomizationForm = !isDirect;
            xcol.Visible = isDirect;
            branch.Enabled = isDirect;
            fromBranch.Enabled = isDirect;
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
                model = new StockTransferReceivingEntity();
                type = ENTRY_TYPE.CREATE;
                EnableControls();
                TransactionReference.Text = "";
                remarks.Text = "";
                gridControl1.DataSource = model.Items;
                optionSelected(true);
                transDate.DateTime = DateTime.Today;
                TransactionReference.ReadOnly = true;
                branch.Enabled = true;
                fromBranch.Enabled = true;
                total.OptionsColumn.ReadOnly = true;
                total.OptionsColumn.AllowEdit = false;
                colqty.OptionsColumn.ReadOnly = true;
                colqty.OptionsColumn.AllowEdit = false;
                coluom.OptionsColumn.ReadOnly = true;
                coluom.OptionsColumn.AllowEdit = false;
                remarks.ReadOnly = type == ENTRY_TYPE.APPROVAL ||  type== ENTRY_TYPE.VIEW;
                var user = globalInfo.user();
                preparedComponent.setData(user.FullName, user.Position, DateTime.Today, user.Id);
                repoItemCode.DataSource = globalInfo.Items();
                repoItemDescription.DataSource = globalInfo.Items();
                
                fromBranch.Properties.DataSource = globalInfo.Branches();
                fromBranch.EditValue = globalInfo.user().Branch.Id;

                branch.Properties.DataSource = globalInfo.user().Branches;
                branch.EditValue = globalInfo.user().Branch.Id;

                using (var command = new UCommand())
                {
                    var controller = new StockTransferReceivingController(command);
                    reference.EditValue = controller.GetReference();
                }
            }
            catch (Exception ex)
            {
            }
        }

        bool validateRR()
        {
            if (fromBranch.EditValue == branch.EditValue)
            {
                Msg.Critical("Source and destination branch cannot be thesame.");
                return false;
            }
            if (model.Items.Count==0)
            {
                Msg.Critical("No items to receive");
                return false; 
            }
            var totalQty = model.Items.Sum(x => x.ReceivedQty);
            if (totalQty==0)
            {
                Msg.Critical("Enter receive quantity");
                return false;
            } 
            return true;
        }
        void EnableControls()
        {
            CancelMenu.Enabled = !string.IsNullOrWhiteSpace(model.Id) && model.Status == "Active";
            switch (type)
            {
                case ENTRY_TYPE.CREATE:
                    browsemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    break;
                case ENTRY_TYPE.EDIT:
                    browsemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.VIEW:
                    browsemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    break;
                case ENTRY_TYPE.APPROVAL:
                    browsemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savemenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newmenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    break;
                default:
                    break;
            }
        }

        void save()
        {
            try
            {
                if (model.Status=="Locked" || model.Status=="Cancelled") return;
                if (type == ENTRY_TYPE.VIEW || type == ENTRY_TYPE.APPROVAL) return;
                bandedGridView1.EndEdit();
                if (!validateRR()) return;
                if (!Msg.ContinueSaving()) return;
                model.TransDate = transDate.DateTime;
                model.Reference = reference.Text;
                model.Remarks = remarks.Text;
                model.BranchId = branch.EditValue.ToStringObject() ;
                model.FromBranchId = fromBranch.EditValue.ToStringObject() ;

                model.PreparedBy = globalInfo.user().FullName;
                model.PreparedPosition = globalInfo.user().Position;
                model.PreparedDate = DateTime.Today;
                model.PreparedById = globalInfo.user().Id;
                 
                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new StockTransferReceivingController(command), model);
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
            transferForm = new BrowseTransfer();
            transferForm.OnBrowseSelection += POFORM_OnBrowseSelection; ;
            DisplayForms.ViewFormDialog(transferForm);
        }

        private void POFORM_OnBrowseSelection( StockTransferEntity trans)
        {
            try
            {
                clear();
                optionSelected(false);
                transferForm.Close();
                remarks.Text = trans.Remarks;
                TransactionReference.Text = trans.Reference;
                model.Remarks = trans.Remarks;
                model.TransferRequestId = trans.RequestId;
                model.TransferRequestReference = trans.RequestReference;
                model.TransferId = trans.Id;
                model.TransferReference = trans.Reference;
                branch.Enabled = false;
                fromBranch.Enabled = false;
                fromBranch.EditValue = trans.FromBranchId;
                branch.EditValue = trans.ToBranchId;

                model.FromBranchId = trans.FromBranchId;
                model.BranchId = trans.ToBranchId;

                foreach (var item in trans.Items)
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
                var detail = bandedGridView1.GetFocusedRow() as   StockTransferReceivingDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.ReceivedUoM = repo.UoM;
                detail.BaseUoM = repo.UoM;
                detail.ConversionFactor =  1;
                detail.Converted =  1;
                detail.Price =   repo.Cost;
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
                var detail = bandedGridView1.GetFocusedRow() as StockTransferReceivingDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.ReceivedUoM = repo.UoM;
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

        private void bandedGridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            try
            {
                BandedGridView view = sender as BandedGridView;
                if (e.Column.FieldName == nameof(StockTransferReceivingDetailEntity.ReceivedUoM))
                {
                    string ItemId = (string)view.GetRowCellValue(e.RowHandle, "ItemId");
                    if (string.IsNullOrWhiteSpace(ItemId)) return;
                    e.RepositoryItem = uomManager.FindRepo(ItemId);
                }
                else if (e.Column.FieldName == nameof(StockTransferReceivingDetailEntity.ReceivedQty))
                {
                    var detail = view.GetFocusedRow() as StockTransferReceivingDetailEntity;
                    if (detail == null) return;
                    detail.Converted = UnitConverter.ToBase(detail.ReceivedQty, detail.ConversionFactor);

                    updateTotal(detail);
                }
            }
            catch (Exception ex)
            {
            }
        }
        void cancel()
        {
            if (model == null) return;
            if (model.Status != "Active") return;
            if (!Msg.ContinueCancelling()) return;
            using (var command = new UCommand())
            {
                var controller = new StockTransferReceivingController(command);
                controller.Cancel(model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();
        }
         
        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            cancel();
        }

        private void bandedGridView1_ValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
        {
            //GridView view = sender as GridView;
            //var row = view.GetFocusedRow() as  StockTransferReceivingDetailEntity;
            //if (!gridBand1.Visible) return;
            //if (string.IsNullOrWhiteSpace(row.ReceivedUoM)) return; 
            //double current = double.Parse(e.Value.ToString());
            //double conversionRR = 0;
            //using (var command = new UCommand())
            //{
            //    var item = new ItemMasterEntity { Id = row.ItemId };
            //    var itemController = new ItemMasterController(command);
            //    itemController.FindPacking(item);
            //    conversionRR = item.Packings.Where(x => x.UoM == row.ReceivedUoM).FirstOrDefault().Qty;
            //}
            //double PoToBase = UnitConverter.ToBase(row.BalanceQty, row.ConversionFactor);
            //double rrToBase = UnitConverter.ToBase(current, conversionRR);

            //if ((row.BalanceQty < current) && !string.IsNullOrWhiteSpace(model.TransferId))
            //{
            //    if (Msg.MessageWhat("Receive quantity is greatherthan the transfered quantity,Do you want to continue?"))
            //    {
            //        e.Valid = true;
            //    }
            //    else
            //    {
            //        e.ErrorText = "Receive quantity cannot be greaterthan the transfered quantity";
            //        e.Valid = false;
            //    }
            //}
        } 
    }
}