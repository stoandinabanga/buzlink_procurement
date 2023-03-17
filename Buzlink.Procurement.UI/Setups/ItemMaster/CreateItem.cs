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
            code.Text = model.Code;
            description.Text = model.Description;
            generic.Text = model.Generic;
            classTree.EditValue = model.ClassId;
            typeLookup.EditValue = model.TypeId;
            withexpr.Checked = model.WithExpiry;
            discontinued.Checked = model.Status!="Active";
            UoM.EditValue = model.UoM;
            UoM.Enabled =  model.Packings.Count>0 ? false:true;
            UoM.ReadOnly = model.Packings.Count > 0 ? true : false;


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
                model.Status = !discontinued.Checked ? "Active" : "Deactivated";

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
            code.Text = model.Code;
            description.Text = model.Description;
            generic.Text = model.Generic;
            classTree.EditValue = model.ClassId;
            typeLookup.EditValue = model.Type;
            withexpr.Checked = model.WithExpiry;
            discontinued.Checked = false;
            UoM.EditValue = model.UoM;
            UoM.Enabled = true;
            UoM.ReadOnly = false;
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
                    new ItemMasterManager(command).Load();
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
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{TAB}");
        }
    }
}