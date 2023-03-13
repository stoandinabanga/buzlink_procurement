using Auth.Business;
using Auth.Domain;
using Buzlink.Common.Domain;
using Buzlink.HR.Business;
using Buzlink.HR.Domain;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.UI
{
   

    public partial class CompanySetup  : DevExpress.XtraEditors.XtraForm
    {
        public delegate void CompanyHandler(Company company);
        public event CompanyHandler OnCompanyCreated ;
        private Company model;
        public CompanySetup()
        {
            InitializeComponent();
            clear();
        }
        public CompanySetup(Company model)
        {
            try
            {
                InitializeComponent();
                clear();
                this.model = model;
                description.Text = model.Description;
                email.Text = model.Email;
                TIN.Text = model.TIN;
                address.Text = model.Address;
                contact.Text = model.Contact;
            }
            catch (Exception ex)
            {
            }
        }
        
        private void CreateBranch_Load(object sender, EventArgs e)
        {
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }
        void save() {
            try
            {
                if (!Msg.ContinueSaving()) return;
                var isNew = model.Id == "";
                model.Description = description.Text;
                model.TIN = TIN.Text;
                model.Email = email.Text;
                model.Contact = contact.Text;
                model.Address = address.Text;

                using (var command = new UCommand())
                {
                    var branchController = new BranchController(command);
                    var companyController  = new CompanyController(command);
                    var userController  = new UserController(command);
                    Transaction.ValidateAndSaveEntity(companyController, model);

                    //Create main branch 
                    var mainBranch = branchController.FindMain(model.Id);
                    if (mainBranch == null) mainBranch = new BranchEntity();
                    mainBranch.CompanyId =  model.Id;
                    mainBranch.IsMain = true;
                    mainBranch.Code = "MAIN";
                    mainBranch.Description = model.Description;
                    mainBranch.Address = model.Address;
                    mainBranch.Contact = model.Contact;
                    mainBranch.Type = "BRANCH";
                    mainBranch.ParentId =  model.Id;
                    Transaction.ValidateAndSaveEntity(branchController, mainBranch);
                    //Create Admin User 
                    command.repository.FindOne<User>("-1","");
                    command.repository.FindOne<UserBranch>("-1", "");

                    if (isNew)
                    {
                            var foundUser = new User();
                            foundUser.EmployeeId = "-1";
                            foundUser.Username = "Admin";
                            foundUser.password = "Admin";
                            foundUser.Position = "Admin";
                            foundUser.FullName = "Admin";
                            foundUser.IsHidden = true;
                            foundUser.Branches = new  List<UserBranch>();
                            foundUser.Branches.Add(new UserBranch
                            {
                                BranchId = mainBranch.Id,
                                BranchName = mainBranch.Description,
                                CompanyId = model.Id
                            });
                            Transaction.ValidateAndSaveEntity(userController, foundUser);
                    }
                    
                    if (command.Commit())
                    {
                        OnCompanyCreated?.Invoke(model);
                    }
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);  
            }
        }
        void clear() {
            model = new Company();
            TIN.Text = "";
            email.Text = "";
            description.Text = "";
            contact.Text = "";
            address.Text = "";
        } 
        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            clear();
        }
    }
}