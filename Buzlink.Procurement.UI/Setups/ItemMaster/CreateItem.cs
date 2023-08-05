using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DataManager;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI
{
    public partial class CreateItem : DevExpress.XtraEditors.XtraForm
    {
        private ItemMasterEntity model;
        private DynamicUoMRepoManager uomManager;

        public delegate void OnAddOrUpdateHandler(ItemMasterEntity _model);
        public event OnAddOrUpdateHandler OnAddOrUpdate;

        public CreateItem()
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            clear();
        }
         
        public CreateItem(ItemMasterEntity model)
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            clear();
            this.model = model;
            gridControl1.DataSource = this.model.Components;
            autoDeduct.Checked = model.AutoDeductComponents;
            gs.Text = model.GS;
            UoM.EditValue = model.UoM;
            UoM.Enabled = model.Packings.Count > 0 ? false : true;
            UoM.ReadOnly = model.Packings.Count > 0 ? true : false;
            //code.ReadOnly = !string.IsNullOrEmpty(model.Code);
            code.Text = model.Code;
            description.Text = model.Description;
            generic.Text = model.Generic;
            classTree.EditValue = model.ClassId;
            typeLookup.EditValue = model.TypeId;
            preparationtxt.Text = model.Preparation;
            //modeltxt.Text = model.Model;
            //brandtxt.Text = model.Brand;
            //serrialOption.Checked = model.Serialized;
            //serialTxt.Text = model.Serial;
            cost.Value = model.Cost;
            reorderPoint.EditValue= model.ReorderPoint;
            withexpr.Checked = model.WithExpiry;
            statusToggle.IsOn = model.Status == "Active";

        }

        private void UomManager_UoMSelectedItemChangedEvent(PackingEntity packing, PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as ItemMasterComponentEntity;
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Save();
        }
        void Save()
        {
            try
            {
                if (!Msg.ContinueSaving ()) return;
                var isnew = model.Id == "";
                if (string.IsNullOrWhiteSpace(model.Id))
                {
                    var app = AppSettingsManager.GetAppSettingsValue(AppSettingRole.APPROVAL_SUPPLIER.GROUP, AppSettingRole.APPROVAL_SUPPLIER.DESCRIPTION);
                    if (app) model.Status = "For Approval";
                }
                model.AutoDeductComponents = autoDeduct.Checked;
                model.GS = string.IsNullOrWhiteSpace(gs.Text) ? "Goods" : gs.Text.Trim();
                model.Code = code.Text;
                model.Description = description.Text;
                model.Generic = generic.Text;
                model.UoM = (string)UoM.EditValue;
                model.Preparation = preparationtxt.Text;
                model.ClassId = (string)classTree.EditValue;
                model.ClassName = classTree.Text;
                model.TypeId = (string)typeLookup.EditValue;
                model.Type = (string)typeLookup.Text;
                model.Storage = storage.Text;
                model.WithExpiry = withexpr.Checked;
                model.ReorderPoint =(double) reorderPoint.Value;
                model.Status = statusToggle.IsOn ? "Active" : "Deactivated";
                model.ShortName = model.Description ;
                model.Cost = cost.Value;
                //model.Brand = brandtxt.Text;
                //model.Model = modeltxt.Text;
                //model.Serial = serialTxt.Text;
                using (var command = new UCommand())
                {
                    var controller=new   ItemMasterController(command);
                    Transaction.ValidateAndSaveEntity(controller, model);
                    if (command.Commit())
                    {
                        new ProcurementDataManager().LoadItemMaster(command.context);
                        OnAddOrUpdate?.Invoke(model);
                        Close();
                    }
                }
            }
            catch (Exception err)
            {
                Msg.Error(err);
            }
        }
        void clear()
        {
            barButtonItem5.Enabled = false;
            model = new ItemMasterEntity(); 
            gridControl1.DataSource = model.Components;
            code.ReadOnly = false;
            code.Text = model.Code;
            description.Text = model.Description;
            generic.Text = model.Generic;
            preparationtxt.Text = model.Preparation;
            storage.Text = model.Generic;
            //classTree.EditValue = model.ClassId;
            //typeLookup.EditValue = model.Type;
            withexpr.Checked = model.WithExpiry;
            statusToggle.IsOn = true;
            UoM.EditValue = model.UoM;
            UoM.Enabled = true;
            UoM.ReadOnly = false;
            description.Focus();
            reorderPoint.Value = 0;
            cost.Value = 0;
            gs.Text = "Goods";
            //serrialOption.Checked = false;
            InitializedData();
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            clear();
        }

        private void classTree_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Caption=="+")
            {
                var frm = new ItemClass();
                DisplayForms.ViewFormDialog(frm);
                var categId = classTree.EditValue;
                LoadCategory();
                classTree.EditValue = categId;
            }
        } 
        void InitializedData()
        {
            try
            {
                using (var command = new UCommand())
                {
                    var packingController = new PackingController(command);
                    var classController = new ItemClassController(command);
                    var typeController  = new ItemTypeController(command);
                    var controller   = new  ItemMasterController(command);
                    var packingSchema = command.repository.GetSchema(new PackingEntity());
                    code.Text = packingController.getCode();
                    classTree.Properties.DataSource = classController.FindAll();
                    typeLookup.Properties.DataSource = typeController.FindAll();
                    var UoMs = command.repository.Datasource($"SELECT DISTINCT {nameof(PackingEntity.UoM)} FROM {packingSchema}");
                    UoM.Properties.DataSource = UoMs;
                    var items= controller.FindAllActive();
                    repoItemCode.DataSource = items;
                    repoItemDescription.DataSource = items;
                    DataManager.globalInfo.Items = items;
                }
                typeLookup.ItemIndex =0; 
            }
            catch (Exception ex)
            {
            }
        }
        void LoadCategory()
        {
            try
            {
                using (var command = new UCommand())
                {
                    var controller = new ItemClassController(command);
                    classTree.Properties.DataSource = controller.FindAll();
                }
            }
            catch (Exception ex)
            {
            }
        }
        private void CreateItem_Load(object sender, EventArgs e)
        {
        }
        private void CreateItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) SendKeys.Send("{TAB}");
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void repoItemDescription_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var repo = (sender as LookUpEdit).GetSelectedDataRow() as ItemMasterEntity;
                var detail = gridView1.GetFocusedRow() as ItemMasterComponentEntity;
                detail.ItemId = repo.Id;
                detail.ItemCode = repo.Code;
                detail.ItemDescription = repo.Description;
                detail.Unit = repo.UoM;
                detail.Cost = repo.Cost;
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
                var detail = gridView1.GetFocusedRow() as  ItemMasterComponentEntity;
                detail.ItemId = repo.Id;
                detail.ItemCode = repo.Code;
                detail.ItemDescription = repo.Description;
                detail.Unit = repo.UoM;
                detail.Cost = repo.Cost;
            }
            catch (Exception ex)
            {
            }
        }


        private void repositoryItemButtonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            gridView1.DeleteSelectedRows();
        }
        private void gridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                if (e.Column.FieldName == "Unit")
                {
                    string ItemId = (string)view.GetRowCellValue(e.RowHandle, "ItemId");
                    e.RepositoryItem = uomManager.FindRepo(ItemId);
                }
                else if (e.Column.FieldName == "Qty")
                {
                    var detail = view.GetFocusedRow() as MaterialRequestDetailEntity;
                    if (detail == null) return;
                    detail.Converted = UnitConverter.ToBase(detail.Qty, detail.ConversionFactor);
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}