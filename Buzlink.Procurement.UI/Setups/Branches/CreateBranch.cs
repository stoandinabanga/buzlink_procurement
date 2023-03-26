using Buzlink.Common.Domain;
using Buzlink.HR.Business;
using Buzlink.HR.Domain;
using System;

namespace Buzlink.Procurement.UI
{
    public partial class CreateBranch : DevExpress.XtraEditors.XtraForm
    {
        private BranchEntity model; 
        private BranchEntity mainBranch; 
        public CreateBranch()
        {
            InitializeComponent();
            clear();
        }
        public CreateBranch(BranchEntity model)
        {
            try
            {
                InitializeComponent();
                clear();
                this.model = model;
                code.Text = model.Code;
                description.Text = model.Description;
                address.Text = model.Address;
                contact.Text = model.Contact;
                empHead.Text = model.HeadId; 
                empHead.EditValue = model.HeadId;
                toggleSwitch1.IsOn = model.Status == "Active" ? true : false;
            }
            catch (Exception ex)
            {
            }
        }

        void loadInitData()
        {
            try
            {
                using (var command = new UCommand())
                {
                    var companyController = new CompanyController(command);
                    companyLookup.Properties.DataSource = companyController.FindAll();
                    empHead.Properties.DataSource = command.repository.FindAll<Employee>("", "");
                    var branchController = new BranchController(command);
                    DataManager.globalInfo.Branches = branchController.FindByType(DataManager.globalInfo.user.Branch.CompanyId, "BRANCH");
                }
                companyLookup.EditValue = globalInfo.user().Branch.CompanyId;
                companyLookup.Enabled = false;

            }
            catch (Exception ex)
            {
            }

        }
        private void CreateBranch_Load(object sender, EventArgs e)
        {
            loadInitData();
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
                model.Type = "Branch";
                model.HeadId = (string)empHead.EditValue;
                model.HeadName = empHead.Text;
                model.Contact = contact.Text;
                model.Address = address.Text;
                model.Status = toggleSwitch1.IsOn ? "Active" : "Deactivated";
                model.CompanyId = companyLookup.EditValue.ToStringObject();
                if (mainBranch!=null) model.ParentId = mainBranch.Id;

                using (var command = new UCommand())
                { 
                    Transaction.ValidateAndSaveEntity(new BranchController(command), model);
                    if (command.Commit()) clear();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);  
            }
        }
        void clear() {
            loadInitData();
            model = new BranchEntity();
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

        private void companyLookup_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                using (var command=new UCommand())
                {
                    var branchController = new BranchController(command);
                    mainBranch = branchController.FindMain(globalInfo.user().Branch.CompanyId);
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}