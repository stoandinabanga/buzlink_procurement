using Buzlink.Common.Domain;
using Buzlink.HR.Business;
using Buzlink.HR.Domain;
using System;

namespace Buzlink.Procurement.UI
{
    public partial class CreateBranch : DevExpress.XtraEditors.XtraForm
    {
        private BranchController controller = new BranchController(new UCommand());
        private EmployeeController employeeController = new EmployeeController(new UCommand());
        private BranchEntity model;
        public CreateBranch()
        {
            InitializeComponent();
            model = new BranchEntity();

        }
        public CreateBranch(BranchEntity model)
        {
            try
            {
                InitializeComponent();
                this.model = model;
                code.Text = model.Code;
                description.Text = model.Description;
                address.Text = model.Address;
                contact.Text = model.Contact;
                empHead.Text = model.HeadId;
                mainBranch.EditValue = model.ParentId;
                empHead.EditValue = model.HeadId;
                toggleSwitch1.IsOn = model.Status == "Active" ? true : false;
            }
            catch (Exception ex)
            {
            }
        }

        private void CreateBranch_Load(object sender, EventArgs e)
        {
            empHead.Properties.DataSource = new HRController(new UCommand()).FindAll<Employee>("");
            controller = new BranchController(new UCommand());
            mainBranch.Properties.DataSource = controller.FindAll<BranchEntity>("");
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
                model.HeadId = (string)empHead.EditValue;
                model.HeadName = empHead.Text;
                model.Contact = contact.Text;
                model.Address = address.Text;
                model.Status = toggleSwitch1.IsOn ? "Active" : "Deactivated";
                model.ParentId = (string)mainBranch.EditValue;
                model.CompanyId = model.ParentId=="" ? "" :   globalInfo.user.CompanyId;

                using (var command = new UCommand())
                {
                    controller = new BranchController(command);
                    controller.AddOrUpdate(model);
                    if (command.Commit()) clear();
                }

            }
            catch (Exception ex)
            {
                Msg.Error(ex);  
            }
        }
        void clear() {
            empHead.Properties.DataSource = employeeController.Where<Employee>($"", "");
            code.Text = "";
            description.Text = "";
            contact.Text = "";
            address.Text = "";
            toggleSwitch1.IsOn = true;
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

        private void mainBranch_EditValueChanged_1(object sender, EventArgs e)
        {
            try
            {
                var branch = mainBranch.GetSelectedDataRow() as BranchEntity;
                if(branch != null)
                {
                    model.ParentId = branch?.Id ?? "";
                    model.CompanyId = branch.CompanyId ?? "";
                    empHead.EditValue = branch.HeadId;
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}