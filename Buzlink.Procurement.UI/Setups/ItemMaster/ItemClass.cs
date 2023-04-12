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
    public partial class ItemClass : DevExpress.XtraEditors.XtraForm
    {
        private ItemClassEntity model;
       
        public ItemClass()
        {
            InitializeComponent();
            model = new ItemClassEntity();
        }

        private void save()
        {
            try
            {
                if (!Msg.ContinueSaving()) return;
                model.Description = description.Text;
                model.ordering = (int)order.Value;
                model.Status = toggleSwitch1.IsOn ? toggleSwitch1.Properties.OnText : toggleSwitch1.Properties.OffText;
                var parentModel = treeListLookUpEdit1.GetSelectedDataRow() as ItemClassEntity;
                model.ParentId = parentModel == null ?  "" : parentModel.Id;
                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new ItemClassController(command), model);
                    if ( command.Commit()) clear();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }

      void loadCategories()
        {
            using (var command=new UCommand())
            {
                var controller = new ItemClassController(command);
                var models = controller.FindAllActive();
                treeList1.DataSource = models;
                treeListLookUpEdit1.Properties.DataSource = models;
            }
        }

        private void ItemCategory_Load(object sender, EventArgs e)
        {
            clear();
        }
       
        void clear()
        {
            model = new ItemClassEntity();
            loadCategories();
            description.Text = "";
            order.Value+=1 ;
        }
        

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            clear();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (!Msg.ContinueDeleting()) return  ; 
                using (var command=new UCommand())
                {
                    command.repository.SoftDelete(model);
                    command.Commit();
                    loadCategories();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }

        private void treeList1_DoubleClick(object sender, EventArgs e)
        {
            Edit();
        }

        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Edit();
        }
        void Edit()
        {
            try
            {
                model = treeList1.GetFocusedRow() as ItemClassEntity;
                description.Text = model.Description;
                order.EditValue = model.ordering;
                toggleSwitch1.IsOn = model.Status == "Active";
                barButtonItem5.Enabled = true;
            }
            catch (Exception ex)
            {
            }
        }
    }
}