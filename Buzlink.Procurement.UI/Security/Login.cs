using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Buzlink.Common.Domain;

namespace Buzlink.Procurement.UI
{
    public partial class Login : DevExpress.XtraEditors.XtraForm
    {
        private UserController controller = new UserController(new UCommand());

        public Login()
        {
            InitializeComponent();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            try
            {
                var user = controller.Login(uname.Text, pwd.Text,  branches.EditValue.ToString());
                //if (user?.Id > 0)
                //{
                //    user.Branches = controller.Where<UserBranches>(x => x.UserId == user.Id).ToList();
                //    user.Roles = controller.Where<UserRole>(x => x.UserId == user.Id).ToList();
                //    Program.main.Show();
                //}
                user.Branches = controller.Where<UserBranches>(x => x.UserId == user.Id).ToList();
                user.Roles = controller.Where<UserRole>(x => x.UserId == user.Id).ToList();
                Program.main.Show();

            }
            catch (Exception ex)
            {
            }
        }
    }
}