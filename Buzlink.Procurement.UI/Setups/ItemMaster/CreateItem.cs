using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI
{
    public partial class CreateItem : DevExpress.XtraEditors.XtraForm
    {
        private ItemMasterEntity model;
        public CreateItem()
        {
            InitializeComponent();
            clear();
        }
        public CreateItem(ItemMasterEntity model)
        {
            InitializeComponent();
            clear();
            this.model = model;

            UoM.EditValue = model.UoM;
            UoM.Enabled = model.Packings.Count > 0 ? false : true;
            UoM.ReadOnly = model.Packings.Count > 0 ? true : false;
            //code.ReadOnly = !string.IsNullOrEmpty(model.Code);
            code.Text = model.Code;
            description.Text = model.Description;
            generic.Text = model.Generic;
            classTree.EditValue = model.ClassId;
            typeLookup.EditValue = model.TypeId;
            shortName.Text = model.ShortName;
            //modeltxt.Text = model.Model;
            //brandtxt.Text = model.Brand;
            //serrialOption.Checked = model.Serialized;
            //serialTxt.Text = model.Serial;
            cost.Value = model.Cost;
            reorderPoint.EditValue= model.ReorderPoint;
            withexpr.Checked = model.WithExpiry;
            statusToggle.IsOn = model.Status == "Active";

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
                model.Code = code.Text;
                model.Description = description.Text;
                model.Generic = generic.Text;
                model.UoM = (string)UoM.EditValue;
                model.ClassId = (string)classTree.EditValue;
                model.ClassName = classTree.Text;
                model.TypeId = (string)typeLookup.EditValue;
                model.Type = (string)typeLookup.Text;
                model.Storage = storage.Text;
                model.WithExpiry = withexpr.Checked;
                model.ReorderPoint =(double) reorderPoint.Value;
                model.Status = statusToggle.IsOn ? "Active" : "Deactivated";
                model.ShortName = string.IsNullOrWhiteSpace(shortName.Text) ? model.Description : shortName.Text;
                model.Cost = cost.Value;
                //model.Brand = brandtxt.Text;
                //model.Model = modeltxt.Text;
                //model.Serial = serialTxt.Text;
                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new ItemMasterController(command), model);
                    if (command.Commit()) clear();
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
            code.ReadOnly = false;
            code.Text = model.Code;
            description.Text = model.Description;
            generic.Text = model.Generic;
            //classTree.EditValue = model.ClassId;
            //typeLookup.EditValue = model.Type;
            withexpr.Checked = model.WithExpiry;
            statusToggle.IsOn = true;
            UoM.EditValue = model.UoM;
            UoM.Enabled = true;
            UoM.ReadOnly = false;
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
                    var packingSchema = command.repository.GetSchema(new PackingEntity());
                    //var itemManager = new ItemMasterManager(command);
                    //itemManager.Load(); //for UOM generation
                    code.Text = packingController.getCode();
                    classTree.Properties.DataSource = command.repository.FindAll<ItemClassEntity>("", "");
                    typeLookup.Properties.DataSource = command.repository.FindAll<ItemTypeEntity>("", "");
                    var UoMs = command.repository.Datasource($"SELECT DISTINCT {nameof(PackingEntity.UoM)} FROM {packingSchema}");
                    UoM.Properties.DataSource = UoMs;
                }
                typeLookup.ItemIndex = 2;
                //var units = globalInfo.Items().Select(x => new { UoM = x.UoM }).Distinct();
                //var uoms = units; 
                //UoM.Properties.DataSource = uoms;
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
                    classTree.Properties.DataSource = command.repository.FindAll<ItemClassEntity>("", "");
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
    }
}