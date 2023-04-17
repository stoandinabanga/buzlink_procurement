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
    public partial class CreateMRF  : DevExpress.XtraEditors.XtraForm
    {
        private MaterialRequestEntity model;
        private DynamicUoMRepoManager uomManager; 
        public CreateMRF()
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            clear(); 
        }
        public  CreateMRF(MaterialRequestEntity model, ENTRY_TYPE  type)
        {
            try
            {
                InitializeComponent();
                uomManager = new DynamicUoMRepoManager();
                uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
                clear();
                EnableControls(type);
                this.model = model;
                transDate.DateTime = model.TransDate;
                reference.Text = model.Reference;
                branch.EditValue = model.BranchId;
                Remarks.Text = model.Remarks;
                gridControl1.DataSource = new BindingList<MaterialRequestDetailEntity>(model.Items);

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
            catch (Exception ex)
            {
            }
        }
        private void UomManager_UoMSelectedItemChangedEvent(PackingEntity packing, PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as MaterialRequestDetailEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
                detail.Converted = UnitConverter.ToBase(detail.Qty, packing.Qty);
            }
            catch (Exception ex)
            {
            }
        }
        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }
        void save() {
            try
            {
                gridView1.EndEdit(); 
                if (!Msg.ContinueSaving()) return;
                model.Reference = reference.Text;
                model.TransDate = transDate.DateTime;
                model.BranchId = (string)branch.EditValue;
                model.Remarks = Remarks.Text;
                model.PreparedBy = globalInfo.user().FullName;
                model.PreparedPosition = globalInfo.user().Position;
                model.PreparedDate = preparedDate.DateTime;
                model.PreparedById = globalInfo.user().Id;

                if (approvername.ItemIndex > -1 && model.Status=="For Approval")
                {
                    model.ApprovedBy = approvername.Text;
                    model.ApprovedPosition = approverPosition.Text;
                    model.ApprovedDate = approvedDate.DateTime;
                    model.ApprovedById = (string) approvername.EditValue;
                }

                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new MaterialRequestController(command), model);
                    if (command.Commit()) Close();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }
        void clear() {
            EnableControls(ENTRY_TYPE.CREATE);
            model = new MaterialRequestEntity();
            gridControl1.DataSource = new BindingList<MaterialRequestDetailEntity>(model.Items);
            preparedDate.DateTime = DateTime.Today;
            branch.EditValue = ""; 
            Remarks.Text = ""; 
            preparedname.Text = globalInfo.user().FullName;
            preparedPosition.Text = globalInfo.user().Position;
            approvername.Properties.DataSource = globalInfo.user();
            repoItemCode.DataSource =  globalInfo.Items();
            repoItemDescription.DataSource = globalInfo.Items();
            branch.Properties.DataSource = globalInfo.user().Branches;
            //.Branches();
            approvedDate.DateTime = DateTime.Today;
            approvername.Enabled = true;
            approverPosition.Enabled = true;
            using (var command=new UCommand() )
            {
                transDate.DateTime = command.repository.GetServerDate();
                var controller  = new MaterialRequestController(command);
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
                    var detail = view.GetFocusedRow() as MaterialRequestDetailEntity;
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

        void EnableControls(ENTRY_TYPE et)
        {
            var app = AppSettingsManager.GetAppSettingsValue(APP_SETTING_GROUP.APPROVAL, APP_SETTING_DESCRIPTION.MRF);

            if (et == ENTRY_TYPE.CREATE)
            {
                barButtonItem10.Visibility =  DevExpress.XtraBars.BarItemVisibility.Never;
                barButtonItem11.Visibility =  DevExpress.XtraBars.BarItemVisibility.Never;
                browseMenu.Visibility =  DevExpress.XtraBars.BarItemVisibility.Always;
                CancelMenu.Visibility =  DevExpress.XtraBars.BarItemVisibility.Never;
                saveMenu.Visibility =  DevExpress.XtraBars.BarItemVisibility.Always;
                newMenu.Visibility =  DevExpress.XtraBars.BarItemVisibility.Always;
            }
            else if (et == ENTRY_TYPE.EDIT)
            {
                barButtonItem10.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                barButtonItem11.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                saveMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                newMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            }
            else if (et == ENTRY_TYPE.APPROVAL && app )
            {
                barButtonItem10.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                barButtonItem11.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                browseMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                CancelMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                saveMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                newMenu.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            }
        }
        private void repoItemDescription_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var repo = (sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity;
                var detail = gridView1.GetFocusedRow() as MaterialRequestDetailEntity;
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
                var detail = gridView1.GetFocusedRow() as MaterialRequestDetailEntity;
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
            //        var detail = gridView1.GetFocusedRow() as MaterialRequestDetailEntity;
            //        if(detail!=null) detail.UoM ="";
            //    }
            //}
            //catch (Exception ex)
            //{
            //}
        }

        private void approvername_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var user = approvername.GetSelectedDataRow() as User;
                approverPosition.Text = user?.Position;
            }
            catch (Exception ex)
            {
            }
        }

        void UpDateStatus(string status)
        { 
            if (model == null) return;
            if (!Msg.ContinueApproving(status)) return;
            model.Status = status;
            model.IsOpen = false;
            model.ApprovedBy = globalInfo.user().FullName;
            model.ApprovedPosition = globalInfo.user().Position;
            model.ApprovedDate = DateTime.Today;
            model.ApprovedById = globalInfo.user().Id;
            using (var command = new UCommand())
            {
                var controller = new MaterialRequestController(command);
                controller.UpdateStatus(model);
                command.Commit();
            }
        }

        void Approve(string status)
        {
            if(model.Status!="For Approval")
            {
                Msg.Critical("Transaction is not for approval");
                return;
            }
            UpDateStatus(status);
        }

        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Approve("Approved");
        }
        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Approve("Declined");
        }
    }
}