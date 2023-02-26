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
        private BranchController branchController  = new BranchController(new UCommand());
        private PurchaseRequestController controller  = new PurchaseRequestController(new UCommand());
        private ItemMasterController itemController = new ItemMasterController(new UCommand());
        
        public CreatePR()
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            clear(); 
        }
        public CreatePR(PurchaseRequestEntity model)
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
                using (var command = new UCommand())
                {
                    var controller = new PurchaseRequestController(command);
                    controller.AddOrUpdate(model);
                    foreach (var item in model.Items)
                    {
                        item.PRId = model.Id;
                        command.repository.AddOrUpdate(item);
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

            var itemMaster= itemController.FindAll<ItemMasterEntity>("");
            repoItemCode.DataSource = itemMaster; 
            repoItemDescription.DataSource = itemMaster;
            branch.Properties.DataSource = branchController.FindAll<BranchEntity>("");
        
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

        private void repoItemCode_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var repo = (sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity;
                var detail = gridView1.GetFocusedRow() as PurchaseRequestDetailEntity;
                detail.ItemCode = repo.Code;
                detail.ItemName = repo.Description;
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
            try
            {
                if (e.FocusedColumn.FieldName == "ItemId")
                {
                    var detail = gridView1.GetFocusedRow() as PurchaseRequestDetailEntity;
                    if(detail!=null)  detail.UoM = "";
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}