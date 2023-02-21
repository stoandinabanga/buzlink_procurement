using Buzlink.Procurement.Domain.Entities;
using Buzlink.Procurement.UI.Utilities;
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

namespace Buzlink.Procurement.UI.Setups.ItemMaster
{
    public partial class ItemClass : DevExpress.XtraEditors.XtraForm
    {
        private ItemClassEntity model;
       
        public ItemClass()
        {
            InitializeComponent();
            model = new ItemClassEntity();
        }

        private void saveCommand_Click(object sender, EventArgs e)
        {
            model.code = code.Text;
            model.Description = description.Text;
            model.Active = toggleSwitch1.IsOn;
            var parentModel = treeListLookUpEdit1.GetSelectedDataRow() as ItemClassEntity;
            model.ParentId = parentModel == null ? 0 : parentModel.Id;
            using (var command=new UCommand())
            {
                command.repository.Add(model);
                command.Commit();
            }
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {

        }

      void loadCategories()
        {
            var models = new UCommand().repository.Where<ItemClassEntity>($"Active='True'","") ;
            treeList1.DataSource = models;
            treeListLookUpEdit1.Properties.DataSource = models;
        }

        private void ItemCategory_Load(object sender, EventArgs e)
        {
            loadCategories();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            loadCategories();
        }
    }
}