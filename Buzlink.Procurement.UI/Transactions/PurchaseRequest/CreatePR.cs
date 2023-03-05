using Auth.Business;
using Auth.Domain;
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
    public partial class CreatePR : DevExpress.XtraEditors.XtraForm
    {
        private PurchaseRequestEntity model;
        private DynamicUoMRepoManager uomManager;
        private UserController userController = new UserController(new UCommand());
        public CreatePR()
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            clear(); 
        }
        public CreatePR(PurchaseRequestEntity model)
        {
            try
            {
                InitializeComponent();
                uomManager = new DynamicUoMRepoManager();
                uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
               
                clear();

                this.model = model;
                transDate.DateTime = model.TransDate;
                reference.Text = model.Reference;
                branch.EditValue = model.BranchId;
                Mrf.Text = model.MRFReference;
                Remarks.Text = model.Remarks;
                gridControl1.DataSource = new BindingList<PurchaseRequestDetailEntity>(model.Items);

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
                var detail = row as PurchaseRequestDetailEntity;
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
                gridView1.CloseEditor();
                gridView1.UpdateCurrentRow();
                if (!Msg.ContinueSaving()) return;
                model.Reference = reference.Text;
                model.TransDate = transDate.DateTime;
                model.BranchId = (string)branch.EditValue;
                model.MRFId = (string)reference.EditValue;
                model.Remarks = Remarks.Text;

                model.PreparedBy = globalInfo.user.FullName;
                model.PreparedPosition = globalInfo.user.Position;
                model.PreparedDate = preparedDate.DateTime;
                model.PreparedById = globalInfo.user.Id;

                if (approvername.ItemIndex > -1 && model.Status=="For Approval")
                {
                    model.ApprovedBy = approvername.Text;
                    model.ApprovedPosition = approverPosition.Text;
                    model.ApprovedDate = approvedDate.DateTime;
                    model.ApprovedById = (string) approvername.EditValue;
                }


                using (var command = new UCommand())
                {
                    var controller = new PurchaseRequestController(command);
                    controller.ValidateAndSave(model);
                    command.repository.Delete<PurchaseRequestDetailEntity>($"PRId='{model.Id}'");
                    foreach (var item in model.Items)
                    {
                        item.Id = "";
                        item.PRId = model.Id;
                        command.repository.Add(item);
                    }
                    if (command.Commit()) clear();
                }

            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }

        void clear() {
            model = new PurchaseRequestEntity();
            gridControl1.DataSource = new BindingList<PurchaseRequestDetailEntity>(model.Items);

            branch.EditValue = "";
            Mrf.EditValue = "";
            reference.EditValue = generateReference();
            transDate.DateTime = DateTime.Today;
            Remarks.Text = ""; 

            preparedname.Text = globalInfo.user.FullName;
            preparedPosition.Text = globalInfo.user.Position;
            preparedDate.DateTime = DateTime.Today;

            userController = new UserController(new UCommand());

            approvername.Properties.DataSource = userController.FindAllActive();
            approvedDate.DateTime = DateTime.Today;

            approvername.Enabled = true;
            approverPosition.Enabled = true;

            using (var command=new UCommand())
            {
                var itemMaster = new ItemMasterController(command).FindAll();
                repoItemCode.DataSource = itemMaster;
                repoItemDescription.DataSource = itemMaster;
                branch.Properties.DataSource = new BranchController(command).FindActive();
            }
        }

        string generateReference() {
            return "PR23-00001";
        }

        void browseMrf()
        {
            var frm = new BrowseMRF();
            if(  DisplayForms.ViewFormDialog(frm)==DialogResult.OK )
            {
                model.MRFId = frm.selectedModel.Id;
                model.MRFReference = frm.selectedModel.Reference;
                model.MRFTransDate = frm.selectedModel.TransDate;
            }
        }
        private void Mrf_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            browseMrf(); 
        }
        private void barButtonItem12_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            browseMrf();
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
                    var detail = view.GetFocusedRow() as PurchaseRequestDetailEntity;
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
        private void repoItemDescription_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var repo = (sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity;
                var detail = gridView1.GetFocusedRow() as PurchaseRequestDetailEntity;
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
                var detail = gridView1.GetFocusedRow() as PurchaseRequestDetailEntity;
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
            //        var detail = gridView1.GetFocusedRow() as PurchaseRequestDetailEntity;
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

        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (model == null) return;
            if (!Msg.ContinueApproving()) return;
            model.Status = "Approved";
            model.ApprovedBy = globalInfo.user.FullName;
            model.ApprovedPosition = globalInfo.user.Position;
            model.ApprovedDate = DateTime.Today;
            model.ApprovedById = globalInfo.user.Id;

            using (var command=new UCommand())
            {
                command.repository.AddOrUpdate(model);
                command.Commit();
            }

        }
    }
}