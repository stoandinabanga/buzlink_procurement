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
    public partial class CreateStockIn : DevExpress.XtraEditors.XtraForm
    {
        private BrowsePO POFORM;
        private StockInEntity model;
        private DynamicUoMRepoManager uomManager;
        private ENTRY_TYPE type;
        public CreateStockIn( )
        {
            InitializeComponent();
            clear();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
        }
        public CreateStockIn(StockInEntity model,ENTRY_TYPE type)
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            clear();
            this.type = type;
            EnableControls();
            //directOption.Enabled = true;
            //pooptions.Enabled = true;
            switch (model.type)
            {
                case 0:
                    pooptions.Checked = true;
                    break;
                case 1:
                    directOption.Checked = true;
                    break;
                default:
                    directOption.Checked = true;
                    break;
            }
            this.model = model;
            //var type = directOption.Checked ? STOCKINTYPE.DIRECT : pooptions.Checked ? STOCKINTYPE.PO : STOCKINTYPE.TRANSFER;
            gridControl1.DataSource = model.Items;
            branch.EditValue = model.BranchId;
            branch.Enabled = false;
            TransactionReference.Text = model.typeReference;
            reference.Text = model.Reference;
            transDate.DateTime = model.TransDate;
            supplier.EditValue = model.SupplierId;
            remarks.Text = model.Remarks;
            preparedComponent.setData(model.PreparedBy, model.PreparedPosition, model.PreparedDate, model.PreparedById);
            bandedGridView1.OptionsView.NewItemRowPosition = !string.IsNullOrEmpty(model.typeId) | type==ENTRY_TYPE.VIEW || type==ENTRY_TYPE.APPROVAL  ? NewItemRowPosition.None :  NewItemRowPosition.Bottom;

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

        private void checkEdit3_CheckedChanged(object sender, EventArgs e)
        { 
        }

       
        void optionSelected(bool isDirect)
        {
            //model.typeId = "";
            //model.typeReference = "";
            //TransactionReference.Text = "";
            gridBand1.Visible = !isDirect;
            gridBand1.OptionsBand.ShowInCustomizationForm=!isDirect;
            colqty.OptionsColumn.ShowInCustomizationForm = !isDirect;
            coluom.OptionsColumn.ShowInCustomizationForm = !isDirect;
            //browsemenu.Visibility = isDirect ? DevExpress.XtraBars.BarItemVisibility.Never : DevExpress.XtraBars.BarItemVisibility.Always;
            xcol.Visible = isDirect;
            branch.Enabled = isDirect;
            supplier.Enabled = isDirect;
            supplier.ItemIndex = -1;
            bandedGridView1.OptionsView.NewItemRowPosition = isDirect ?  DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom : DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None;
            gridBand1.Caption = isDirect ? "" : pooptions.Checked ? "PO" :  "Transfer";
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
                model = new StockInEntity();
                gridControl1.DataSource = model.Items;
                directOption.Enabled = false;
                pooptions.Enabled = false;
                directOption.Checked = true;
                optionSelected(true);
                transDate.DateTime = DateTime.Today;
                branch.EditValue = "";
                branch.Enabled =  true;
                supplier.ItemIndex = -1;
                total.OptionsColumn.ReadOnly = true;
                total.OptionsColumn.AllowEdit = false;
                colqty.OptionsColumn.ReadOnly = true;
                colqty.OptionsColumn.AllowEdit = false;
                coluom.OptionsColumn.ReadOnly = true;
                coluom.OptionsColumn.AllowEdit = false;
                TransactionReference.Text = "";
                remarks.Text = "";
                remarks.ReadOnly = type == ENTRY_TYPE.APPROVAL ||  type== ENTRY_TYPE.VIEW;
                var user = globalInfo.user();
                preparedComponent.setData(user.FullName, user.Position, DateTime.Today, user.Id);
                repoItemCode.DataSource = globalInfo.Items();
                repoItemDescription.DataSource = globalInfo.Items();
                branch.Properties.DataSource = globalInfo.user().Branches; 
                branch.EditValue = globalInfo.user().Branch.Id;
                supplier.Properties.DataSource = globalInfo.Suppliers();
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
                var option= directOption.Checked ? STOCKINTYPE.DIRECT :  STOCKINTYPE.PO  ;
                model.TransDate = transDate.DateTime;
                model.Reference = reference.Text;
                if(directOption.Checked) model.typeReference = TransactionReference.Text;
                model.Remarks = remarks.Text;
                model.type = (int)option; 
                model.BranchId = branch.EditValue.ToStringObject() ;
                model.SupplierId = supplier.EditValue.ToStringObject();
                model.SupplierName = supplier.Text;

                model.PreparedBy = globalInfo.user().FullName;
                model.PreparedPosition = globalInfo.user().Position;
                model.PreparedDate = DateTime.Today;
                model.PreparedById = globalInfo.user().Id;
                 
                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new StockInController(command), model);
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
            POFORM = new BrowsePO();
            POFORM.OnBrowseSelection += POFORM_OnBrowseSelection; ;
            DisplayForms.ViewFormDialog(POFORM);
        }

        private void TransferForm_OnBrowseSelection(StockOutEntity transfer)
        {
            try
            {
                clear();
                POFORM.Close();
                remarks.Text = transfer.Remarks;
                TransactionReference.Text = transfer.Reference; 
                branch.EditValue = transfer.BranchId;
                branch.Enabled = false;
                model.Remarks = transfer.Remarks;
                model.MRFId = transfer.MRFId;
                model.PRId = transfer.MRFId;
                model.CanvassId = transfer.MRFId;
                model.type = 2;//Transfer
                model.typeId = transfer.Id;
                model.typeReference = transfer.Reference;
                model.BranchId = transfer.BranchId;

                //TODO set the branch as the supplier?
                //supplier.EditValue = "";
                //model.SupplierId = po.SupplierId;
                //model.SupplierName = po.SupplierName;

                foreach (var item in transfer.Items)
                {
                    model.Items.Add(new StockInDetailEntity
                    {
                        ItemId = item.ItemId,
                        ItemCode = item.ItemCode,
                        ItemName = item.ItemName,
                        BalanceQty = item.Qty,
                        UoM = item.MRFUoM,
                        Price = item.Price,
                        Total = item.Total,
                        ReceivedQty=item.Qty,
                        ReceivedUoM=item.MRFUoM,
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

        private void POFORM_OnBrowseSelection(PurchaseOrderEntity po)
        {
            try
            {
                clear();
                POFORM.Close();
                pooptions.Checked = true;
                optionSelected(false);
                remarks.Text = po.Remarks;
                TransactionReference.Text = po.Reference;
                supplier.EditValue = po.SupplierId;
                branch.EditValue = po.BranchId;
                branch.Enabled = false;
                model.Remarks = po.Remarks;
                model.MRFId = po.MRFId;
                model.PRId = po.MRFId;
                model.CanvassId = po.MRFId;  
                model.typeId = po.Id;

                model.MRFReference = po.MRFReference;
                model.PRReference = po.PRReference;
                model.CanvassReference = po.CanvassReference;
                model.typeReference = po.Reference;

                model.BranchId = po.BranchId;
                model.SupplierId = po.SupplierId;
                model.SupplierName = po.SupplierName;

                foreach (var item in po.Items)
                {
                    model.Items.Add(new StockInDetailEntity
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

        void cancel()
        {
            if (model == null) return;
            if (model.Status != "Active") return;
            if (!Msg.ContinueCancelling()) return;
            using (var command = new UCommand())
            {
                var controller = new StockInController(command);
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

        private void pooptions_CheckedChanged(object sender, EventArgs e)
        {
            if (pooptions.Checked) optionSelected(pooptions.Checked);
        }
        private void directOption_CheckedChanged(object sender, EventArgs e)
        {
            if (directOption.Checked) optionSelected(directOption.Checked);  
        }

        private void bandedGridView1_ValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
        {
            //GridView view = sender as GridView;
            //var row = view.GetFocusedRow() as StockInDetailEntity;
            //if (!gridBand1.Visible) return;
            //if (string.IsNullOrWhiteSpace(row.ReceivedUoM)) return;

            //double current = double.Parse(e.Value.ToString());
            //double conversionRR = 0;
            //using (var command=new UCommand())
            //{
            //    var item = new ItemMasterEntity { Id = row.ItemId };
            //    var itemController = new ItemMasterController(command);
            //    itemController.FindPacking(item);
            //    conversionRR = item.Packings.Where(x => x.UoM == row.ReceivedUoM).FirstOrDefault().Qty;
            //} 
            //double PoToBase = UnitConverter.ToBase(row.BalanceQty, row.ConversionFactor);
            //double rrToBase = UnitConverter.ToBase(current, conversionRR);

            //if ((row.BalanceQty < current) && !string.IsNullOrWhiteSpace(model.typeId))
            //{

            //    if(Msg.MessageWhat("Receive quantity is greatherthan the PO quantity,Do you want to continue?"))
            //    {
            //        e.Valid = true;
            //    }
            //    else
            //    {
            //        e.ErrorText = "Receive quantity cannot be greaterthan the PO quantity";
            //        e.Valid = false;
            //    }
            //}

        }

        private void declinemenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void supplier_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Caption=="+")
            {
                var frm = new SuppliersMaster();
                frm.OnAddOrUpdate += Frm_OnAddOrUpdate;
                DisplayForms.ViewFormDialog(frm);
            }
            else if (e.Button.Caption=="R")
            {
                supplier.Properties.DataSource = globalInfo.Suppliers();
            }
        }

        private void Frm_OnAddOrUpdate(SupplierEntity _model)
        {
            supplier.Properties.DataSource = globalInfo.Suppliers();
        }

        private void barButtonItem2_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var frm = new SuppliersMaster();
                frm.OnAddOrUpdate += Frm_OnAddOrUpdate;
                DisplayForms.ViewFormDialog(frm);

            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem3_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var frm = new ItemMasterUI();
                frm.OnAddOrUpdate += Frm_OnAddOrUpdate1;
                DisplayForms.ViewFormDialog(frm);

            }
            catch (Exception ex)
            {
            }
        }

        private void Frm_OnAddOrUpdate1(ItemMasterEntity supplier)
        {
            repoItemCode.DataSource = globalInfo.Items();
            repoItemDescription.DataSource = globalInfo.Items();
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            refreshMaster();
        }
         
        void refreshMaster()
        {
            using (var command=new UCommand())
            {
                new ProcurementDataManager().InitializedAll(command.context);
                repoItemCode.DataSource = globalInfo.Items();
                repoItemDescription.DataSource = globalInfo.Items();
                supplier.Properties.DataSource = globalInfo.Suppliers();
            }
        }
    }
}