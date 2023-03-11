using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using System;

namespace Buzlink.Procurement.UI
{
    public partial class CreateWarehouse : DevExpress.XtraEditors.XtraForm
    {
        private WarehouseController controller = new WarehouseController(new UCommand());
        private WarehouseEntity model;
        public CreateWarehouse()
        {
            InitializeComponent();
            model = new WarehouseEntity();

        }
        public CreateWarehouse(WarehouseEntity model)
        {
            try
            {
                InitializeComponent();
                this.model = model;
                code.Text = model.Code;
                contact.Text = model.Contact;
                description.Text = model.Description;
            }
            catch (Exception ex)
            {
            }
        }

        private void CreateBranch_Load(object sender, EventArgs e)
        {
            controller = new WarehouseController(new UCommand());
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();

        }
        void save() {
            try
            {
                if (!Msg.ContinueSaving()) return;
                model.Description = description.Text;
                model.Code = code.Text;
                model.Contact = contact.Text;
                model.CompanyId = model.ParentId=="" ? "" : globalInfo.user.Branch.CompanyId;
                model.Status = toggleSwitch1.IsOn ? "Active" : "Deactivated";
                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new WarehouseController(command), model);
                    if (command.Commit()) clear();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);  
            }
        }
        void clear() {
            code.Text = "";
            description.Text = "";
            contact.Text = "";
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            remove();
        }
        void remove()
        {
            if (model == null) return;
            if (!Msg.ContinueDeleting()) return;
            bool SUCCESS = false;
            using (var command = new UCommand())
            {
                command.repository.SoftDelete(model);
                SUCCESS = command.Commit();
            }
            if (SUCCESS) clear();

        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            clear();
        }

        private void mainBranch_EditValueChanged(object sender, EventArgs e)
        {
          
        }
    }
}