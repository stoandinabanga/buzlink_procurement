using Auth.Business;
using Auth.Domain;
using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI
{
   

    public partial class CompanySetup  : DevExpress.XtraEditors.XtraForm
    {
        public delegate void CompanyHandler(bool success, BranchEntity company);
        public event CompanyHandler OnCompanyCreated ;
        private BranchEntity model;
        public CompanySetup()
        {
            InitializeComponent();
            clear();
        }
        public CompanySetup(BranchEntity model)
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
                bool created = false;
                var isNew = model.Id == "";
                model.Description = description.Text;
                model.TIN = TIN.Text;
                model.Email = email.Text;
                model.Contact = contact.Text;
                model.Address = address.Text;
                model.Type = "Company";

                using (var command = new UCommand())
                {
                    var branchController = new BranchController(command);
                    var userController  = new UserController(command);
                    Transaction.ValidateAndSaveEntity(new CompanyController(command), model);

                    //Create main branch 
                    var mainBranch = branchController.FindMain(model.Id);
                    if (mainBranch == null) mainBranch = new BranchEntity();
                    mainBranch.CompanyId =  model.Id;
                    mainBranch.ParentId = model.Id;

                    mainBranch.Code = "MAIN";
                    mainBranch.Type = "Branch";
                    mainBranch.IsMain = true;

                    mainBranch.Description = model.Description;
                    mainBranch.Address = model.Address;
                    mainBranch.Contact = model.Contact;
                    Transaction.ValidateAndSaveEntity(branchController, mainBranch);
                    //Create Admin User 
                    command.repository.FindOne<User>("-1","");
                    command.repository.FindOne<UserBranch>("-1", "");
                    if (isNew)
                    {
                        var foundUser = new User();
                        foundUser.EmployeeId = "-1";
                        foundUser.Username = "Admin";
                        foundUser.password = "BVfuDYhoUDURNw5NkmB2xg==";
                        foundUser.password2 = "mNQXZh6ZHWVh+Jwnfis8dQTypou31+o=";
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

                        //Transaction.ValidateAndSaveEntity(userController, foundUser);
                        userController.AddDefault(foundUser);
                    }
                    created = command.Commit(); 
                }

                if (created)
                {
                    OnCompanyCreated?.Invoke(true, model);
                    DialogResult = DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);  
            }
        }
        void clear() {
            model = new BranchEntity();
            model.Type = "Company";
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

        private void CompanySetup_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {

        }

        private void CompanySetup_FormClosed(object sender, System.Windows.Forms.FormClosedEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                OnCompanyCreated?.Invoke(false, null);
            }
        }

        private void CompanySetup_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{TAB}");
        }
    }
}