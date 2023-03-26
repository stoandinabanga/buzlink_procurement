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
    public partial class AddPacking : DevExpress.XtraEditors.XtraForm
    {
        private PackingEntity model;
        private ItemMasterEntity ItemModel;
        public AddPacking(ItemMasterEntity itemModel)
        {
            InitializeComponent();
            ItemModel = itemModel;
            Text = $"{itemModel.Code.ToUpper()} / {itemModel.Description.ToUpper()}";
            clear();
        }

        void save() {

            try
            {
                if (!Msg.ContinueSaving()) return;
                model.Qty = double.Parse(spinEdit1.Text);
                model.UoM = textEdit1.Text;
                model.ItemId = ItemModel.Id;
                using (var command = new UCommand())
                { 
                    Transaction.ValidateAndSaveEntity(new PackingController(command), model);
                    if (command.Commit()) clear();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }
        void clear() {
            model = new PackingEntity();
            spinEdit1.Value =0;
            textEdit1.Text = "";
            LoadData();
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            clear();
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            try
            { 
                var SelectedModel = gridView1.GetFocusedRow() as PackingEntity;
                if (SelectedModel.isBase)
                {
                    Msg.Inform("You are not allowed to update this uom.");
                    return;
                }

                //check if this UoM is already Used
                using (var command = new UCommand())
                {
                    var data = command.repository.Datasource($"CALL {SCHEMA.PROCUREMENT_SCHEMA}.checkUsage('{SelectedModel.UoM.RSQ()}','{SelectedModel.ItemId}')");
                    if (data.Rows.Count>0)
                    {
                        Msg.Inform("Unit is already used cannot modify.");
                        return;
                    }
                }

                model = SelectedModel;
                textEdit1.Text = model.UoM;
                spinEdit1.Value =(decimal)model.Qty;
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            remove();
        }

        void LoadData()
        {
            try
            {
                using (var command=new UCommand(false,false))
                {
                    var models = command.repository.Where<PackingEntity>($"{nameof(PackingEntity.ItemId)}='{ItemModel.Id}' and {nameof(PackingEntity.isBase)}='False'", "", "");
                    gridControl1.DataSource = models;
                }
            }
            catch (Exception ex)
            {
            } 
        }

       void remove()
        {
            if (!Msg.ContinueDeleting()) return;
           var  dataModel = gridView1.GetFocusedRow() as PackingEntity;
            if (dataModel.isBase)
            {
                Msg.Inform("You are not allowed to remove this uom.");
                return;
            }

            using (var command = new UCommand())
            {
                var data = command.repository.Datasource($"CALL {SCHEMA.PROCUREMENT_SCHEMA}.checkUsage('{dataModel.UoM.RSQ()}','{dataModel.ItemId}')");
                if (data.Rows.Count > 0)
                {
                    Msg.Inform("Unit is already used cannot remove.");
                    return;
                }

                command.repository.SoftDelete(dataModel);
                if (command.Commit()) clear();
            } 
        }
        private void repositoryItemButtonEdit1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            remove();
        }
    }
}