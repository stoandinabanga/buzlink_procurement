using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DevExpress.XtraEditors;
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
    public partial class CreateItem : DevExpress.XtraEditors.XtraForm
    {
        private ItemMasterEntity model;
        private PackingEntity packingModel;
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
            gridControl2.DataSource = model.Packings;
            UoM.EditValue = model.UoM;
            UoM.Enabled = model.Packings.Count > 0 ? false : true;
            UoM.ReadOnly = model.Packings.Count > 0 ? true : false;
            code.ReadOnly = !string.IsNullOrEmpty(model.Code);
            code.Text = model.Code;

            description.Text = model.Description;
            generic.Text = model.Generic;
            classTree.EditValue = model.ClassId;
            typeLookup.EditValue = model.TypeId;
          
            //modeltxt.Text = model.Model;
            //brandtxt.Text = model.Brand;
            //serrialOption.Checked = model.Serialized;
            //serialTxt.Text = model.Serial;

            reorderChck.Checked = model.MonitorROP;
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
                model.MonitorROP = reorderChck.Checked;
                model.ReorderPoint =(double) reorderPoint.Value;
                model.Status = statusToggle.IsOn ? "Active" : "Deactivated";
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
            model = new ItemMasterEntity();
            code.ReadOnly = false;
            code.Text = model.Code;
            description.Text = model.Description;
            generic.Text = model.Generic;
            classTree.EditValue = model.ClassId;
            typeLookup.EditValue = model.Type;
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
            }
        }

        void InitializedData()
        {
            try
            {
                using (var command = new UCommand())
                {
                    var itemManager = new ItemMasterManager(command);
                    itemManager.Load();//for UOM generation
                    code.Text = itemManager.getCode();
                    classTree.Properties.DataSource = command.repository.FindAll<ItemClassEntity>("", "");
                    typeLookup.Properties.DataSource = command.repository.FindAll<ItemTypeEntity>("", "");
                }

                var units = globalInfo.Items().Select(x => new { UoM = x.UoM }).Distinct();
                var uoms = units;
                UoM.Properties.DataSource = uoms;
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

        private void reorderChck_CheckedChanged(object sender, EventArgs e)
        {
            reorderPoint.Enabled = reorderChck.Checked;
            reorderPoint.Value = !reorderChck.Checked ? 0 : reorderPoint.Value;
        }

        private void repositoryItemButtonEdit1_ButtonClick_1(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {

        }
    }
}