using Auth.Business;
using Auth.Domain;
using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DataManager;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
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
    public partial class CreateStockTransferRequest  : DevExpress.XtraEditors.XtraForm
    {
        private StockTransferRequestEntity model;
        private DynamicUoMRepoManager uomManager;
        private ENTRY_TYPE type;
        public CreateStockTransferRequest()
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            clear(); 
        }
        public CreateStockTransferRequest(StockTransferRequestEntity model, ENTRY_TYPE  type)
        {
            try
            {
                InitializeComponent();
                uomManager = new DynamicUoMRepoManager();
                uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
                clear();
                this.type = type;
                EnableControls();
                this.model = model;
                Remarks.ReadOnly = type == ENTRY_TYPE.APPROVAL;
                transDate.DateTime = model.TransDate;
                reference.Text = model.Reference;
                branch.EditValue = model.BranchId;
                tobranch.EditValue = model.ToBranchId;
                Remarks.Text = model.Remarks;
                gridControl1.DataSource = new BindingList< StockTransferRequestDetailEntity>(model.Items);
                preparedComponent.setData(model.PreparedBy, model.PreparedPosition, model.PreparedDate, model.PreparedById);
                approvedComponent.setData(model.ApprovedBy, model.ApprovedPosition, model.ApprovedDate, model.ApprovedById);
                Remarks.ReadOnly = type == ENTRY_TYPE.APPROVAL | type == ENTRY_TYPE.VIEW;
                var user = globalInfo.user();
                if(type==ENTRY_TYPE.APPROVAL) 
                    approvedComponent.setData(user.FullName, user.Position,DateTime.Today,user.Id);
               
            }
            catch (Exception ex)
            {
            }
        }
        private void UomManager_UoMSelectedItemChangedEvent(PackingEntity packing, PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as  StockTransferRequestDetailEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
                detail.Converted = UnitConverter.ToBase(detail.Qty, packing.Qty);
            }
            catch (Exception ex)
            {
            }
        }
        void save() {
            try
            {
                if (type == ENTRY_TYPE.APPROVAL || type == ENTRY_TYPE.VIEW) return;
                gridView1.EndEdit();
                if (branch.EditValue == tobranch.EditValue)
                {
                    Msg.Critical("Source and destination branch cannot be thesame");
                    return;
                }
                if (!Msg.ContinueSaving()) return;
                model.Reference = reference.Text;
                model.TransDate = transDate.DateTime;
                model.BranchId = (string)branch.EditValue;
                model.ToBranchId = (string)tobranch.EditValue;
                model.Remarks = Remarks.Text;
                model.PreparedBy = globalInfo.user().FullName;
                model.PreparedPosition = globalInfo.user().Position;
                model.PreparedDate = DateTime.Today;
                model.PreparedById = globalInfo.user().Id;
                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new StockTransferRequestController(command), model);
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
            EnableControls();
            model = new StockTransferRequestEntity();
            gridControl1.DataSource = new BindingList<StockTransferRequestDetailEntity>(model.Items);
            Remarks.Text = "";
            approvedComponent.clear();
            approvedComponent.Visible = false;
            preparedComponent.Date = DateTime.Today;
            preparedComponent.SignatoryName = globalInfo.user().FullName;
            preparedComponent.SignatoryPosition = globalInfo.user().Position;
            repoItemCode.DataSource =  globalInfo.Items();
            repoItemDescription.DataSource = globalInfo.Items();
            branch.Properties.DataSource = globalInfo.user().Branches;
            branch.EditValue = globalInfo.user().Branch.Id;
            tobranch.Properties.DataSource = globalInfo.Branches();
            tobranch.EditValue = globalInfo.user().Branch.Id;

            using (var command=new UCommand() )
            {
                transDate.DateTime = command.repository.GetServerDate();
                var controller  = new StockTransferRequestController(command);
                reference.EditValue = controller. GetReference();
            }
        }
        private void gridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                if (e.Column.FieldName == "UoM")
                {
                    string ItemId = (string)view.GetRowCellValue(e.RowHandle, "ItemId");
                    e.RepositoryItem = uomManager.FindRepo(ItemId);
                }
                else if (e.Column.FieldName == "Qty")
                {
                    var detail = view.GetFocusedRow() as StockTransferRequestDetailEntity;
                    if (detail == null) return;
                    detail.Converted = UnitConverter.ToBase(detail.Qty, detail.ConversionFactor );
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

        void EnableControls()
        {
            approvedComponent.Visible = type == ENTRY_TYPE.VIEW || type == ENTRY_TYPE.APPROVAL;
            switch (type)
            {
                case ENTRY_TYPE.CREATE:
                    barButtonItem10.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    barButtonItem11.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    saveMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.EDIT:
                    barButtonItem10.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    barButtonItem11.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    saveMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.VIEW:
                    barButtonItem10.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    barButtonItem11.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    saveMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.APPROVAL:
                    barButtonItem10.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    barButtonItem11.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    saveMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    break;
                default:
                    break;
            } 
        }
        private void repoItemDescription_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var repo = (sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity;
                if (repo == null) return;
                var detail = gridView1.GetFocusedRow() as StockTransferRequestDetailEntity;
                if (detail == null) return;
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
                if (repo == null) return;
                var detail = gridView1.GetFocusedRow() as StockTransferRequestDetailEntity;
                if (detail == null) return;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
                detail.UoM = repo.UoM;
            }
            catch (Exception ex)
            {
            }
        }

        private void repositoryItemButtonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            gridView1.DeleteSelectedRows();
        }

        private void gridView1_FocusedColumnChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs e)
        {
            //try
            //{
            //    if (e.FocusedColumn.FieldName == "ItemId")
            //    {
            //        var detail = gridView1.GetFocusedRow() as StockTransferRequestDetailEntity;
            //        if(detail!=null) detail.UoM ="";
            //    }
            //}
            //catch (Exception ex)
            //{
            //}
        }

        void Approve( )
        {
            if (model == null) return;
            if (model.Status!="For Approval" && type!=ENTRY_TYPE.APPROVAL)
            {
                Msg.Critical("Transaction is not for approval");
                return;
            }
           
            if (!Msg.ContinueApproving()) return;
            model.Status =  "Approved";
            model.ApprovedBy = globalInfo.user().FullName;
            model.ApprovedPosition = globalInfo.user().Position;
            model.ApprovedDate = DateTime.Today;
            model.ApprovedById = globalInfo.user().Id;
            using (var command = new UCommand())
            {
                var controller = new  StockTransferRequestController(command);
                controller.Approve(model);
                command.Commit();
            }
            type =  ENTRY_TYPE.VIEW;
            EnableControls();
        }

        void Decline( )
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
            if (result!=DialogResult.OK) return;
          
            model.Status = "Declined";
            model.Reason = frmreason.reason;
            model.ApprovedBy = globalInfo.user().FullName;
            model.ApprovedPosition = globalInfo.user().Position;
            model.ApprovedDate = DateTime.Today;
            model.ApprovedById = globalInfo.user().Id;
            using (var command = new UCommand())
            {
                var controller = new StockTransferRequestController(command);
                controller.Declined(model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();
        }

        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Approve();
        }
        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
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
                var controller = new StockTransferRequestController(command);
                controller.Cancel(model);
                command.Commit();
            }
            type = ENTRY_TYPE.VIEW;
            EnableControls();
        }

        private void saveMenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }
    }
}