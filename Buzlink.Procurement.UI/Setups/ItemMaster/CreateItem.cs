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
            discontinued.Checked = model.Discountinued;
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
                model.Discountinued = discontinued.Checked;

                using (var command = new UCommand())
                {
                    var controller = new ItemMasterController(command);
                    controller.ValidateAndSave(model);

                    if (model.Packings.Count == 0)
                    {
                        model.Packings = new List<PackingEntity>();
                        model.Packings.Add(new PackingEntity { isBase = true, ItemId = model.Id, Qty = 1, UoM = model.UoM });
                    }

                    model.Packings.ForEach(packing => command.repository.AddOrUpdate(packing));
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
            discontinued.Checked = model.Discountinued;
            UoM.EditValue = model.UoM;
            UoM.Enabled = true;
            UoM.ReadOnly = false;
            loadClassAndTypes();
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


        void loadClassAndTypes()
        {
            var command = new UCommand();
            classTree.Properties.DataSource = command.repository.FindAll<ItemClassEntity>("", "");
            typeLookup.Properties.DataSource = command.repository.FindAll<ItemTypeEntity>("", "");

            var uoms = command.context.Database.Datasource($"select distinct UoM from item_master");
            UoM.Properties.DataSource = uoms;
        }

        private void CreateItem_Load(object sender, EventArgs e)
        {
 

        }
    }
}