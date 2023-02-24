using System;
using System.Linq;
using System.ComponentModel;
using Buzlink.Common.Domain;
using Buzlink.Procurement.UI;
using Buzlink.HR.Business.Controllers;
using Buzlink.HR.Domain;
using Buzlink.Common.Domain.Entities;

namespace Buzlink.Procurement.UI
{
    public partial class Create_User : DevExpress.XtraEditors.XtraForm
    {
        private UserController controller=new UserController(new UCommand());
        private User user;
        private BindingList<Company> branches;
        public Create_User()
        {
            InitializeComponent();
            var gencontroller = new GenericController(new UCommand());
            branches = new BindingList<Company>( gencontroller.FindAll<Company>().ToList());
            treeList1.DataSource = branches;
        }

        private void saveCommand_Click(object sender, EventArgs e)
        {
            save();
        }

        void save()
        {
            if (!Msg.ContinueSaving()) return;
            using (var c=new UCommand())
            {
                var com = new UserController(c);
                user.Username = usernametxt.Text.Trim();
                user.password = usernametxt.Text;
                user.FullName = employee.Text.Trim();
                user.Email =  emailtxt.Text.Trim();
                user.Status = toggleSwitch1.IsOn ? "Active" : "Deactivated";
                com.Register(user);
                c.Commit();
            }
            clear();
        }

        void clear()
        {
            try
            {
                user = new User();
                employee.Properties.DataSource =new EmployeeController(new UCommand()).FindAll<Employee>("");
                gridControl1.DataSource = controller.FindAll();
            }
            catch (Exception ex)
            {
            } 
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            clear();
        }
        private void Create_User_Load(object sender, EventArgs e)
        {
        }
        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            user = gridView1.GetFocusedRow() as User;
            employee.EditValue = user.EmployeeId;
            usernametxt.Text = user.Username;
            passwordtxt.Text = "Decrypted Text";
            toggleSwitch1.IsOn = user.Status == "Active" ? true :false;
        }
    }
}