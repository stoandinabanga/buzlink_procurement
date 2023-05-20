using Buzlink.Common.Domain;
using Buzlink.Extensions;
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
        private ItemMasterEntity ItemMaster;
        public AddPacking(ItemMasterEntity itemModel)
        {
            InitializeComponent();
            ItemMaster = itemModel;
            Text = $"{itemModel.Code.ToUpper()} / {itemModel.Description.ToUpper()}";
           
            clear(); 
        }

        void save() {

            try
            {
                if (!Msg.ContinueSaving()) return;
                model.Qty = double.Parse(qty.Text);
                model.UoM = textEdit1.Text;
                model.ItemId = ItemMaster.Id;
                model.UnitCode = unitCode.Text.Trim();
                model.UnitDescription =string.IsNullOrWhiteSpace(unitDescription.Text) ? ItemMaster.Description+ $"({model.UoM})" :   unitDescription.Text.Trim();
                model.Cost = costval.Value;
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
            qty.Value =0;
            textEdit1.Text = "";
            qty.ReadOnly = false;
            unitCode.Text = "";
            unitDescription.Text = "";
            LoadData();
            unitDescription.Text = ItemMaster.Description;
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            clear();
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }

        void edit()
        {
            try
            {
                var SelectedModel = gridView1.GetFocusedRow() as PackingEntity;
                if (SelectedModel.isBase)
                {
                    Msg.Inform("You cannot modify this unit.");
                    return;
                } 
                //check if this UoM is already Used
                using (var command = new UCommand())
                {
                    var data = command.repository.Datasource($"CALL {SCHEMA.PROCUREMENT_SCHEMA}.checkUsage('{SelectedModel.UoM.RSQ()}','{SelectedModel.ItemId}')");
                    if (data.Rows.Count > 0)
                    {
                        qty.ReadOnly = true;
                        //Msg.Inform("Unit is already used cannot Qty.");
                        //return;
                    }
                } 
                model = SelectedModel;
                textEdit1.Text = model.UoM;
                qty.Value = (decimal)model.Qty;
                unitCode.Text = model.UnitCode;
                costval.Value = model.Cost;
                unitDescription.Text = model.UnitDescription;
            }
            catch (Exception ex)
            {
            }
        }
        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            edit();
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
                    
                    var controller = new PackingController(command);
                    var models = controller.FindDetail(ItemMaster.Id).ToList();
                    //models.RemoveAll(x => x.isBase == true);
                    gridControl1.DataSource = models;
                    unitCode.Text = controller.getCode();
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
                Msg.Inform("You cannot remove this unit.");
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

        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            edit();
        }

        private void AddPacking_Load(object sender, EventArgs e)
        {

        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            setDefault();
        }

        void setDefault()
        {
            try
            {
                if (!Msg.ContinueSaving()) return; 
                var SelectedModel = gridView1.GetFocusedRow() as PackingEntity;
                SelectedModel.IsShow = true; 
                using (var command=new UCommand())
                {
                    var controller = new PackingController(command);
                    controller.SetIsShowFalse(SelectedModel.ItemId);
                    Transaction.ValidateAndSaveEntity(controller,SelectedModel);
                    command.Commit();
                }
                LoadData();
            }
            catch (Exception )
            {
            }
        }

        private void gridView1_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            
        }

        private void gridView1_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {
            try
            {
                if (e.RowHandle < 0) return;
                bool.TryParse(gridView1.GetRowCellValue(e.RowHandle, "IsShow").ToString(),out bool status);
                if (status)
                {
                    e.Appearance.BackColor = Color.Green;
                    e.Appearance.ForeColor = Color.White;
                }
                else
                {
                    e.Appearance.BackColor = Color.Transparent;
                    e.Appearance.ForeColor = Color.Black;
                }
            }
            catch (Exception)
            {
            }
        }
    }
}