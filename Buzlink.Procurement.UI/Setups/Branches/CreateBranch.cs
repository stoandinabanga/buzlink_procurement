using Buzlink.Common.Domain.Entities;
using Buzlink.HR.Business;
using Buzlink.HR.Domain;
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
    public partial class CreateBranch : DevExpress.XtraEditors.XtraForm
    {
        public CreateBranch()
        {
            InitializeComponent();
        }
        public CreateBranch(BranchEntity model)
        {
            InitializeComponent();
        }

        private void CreateBranch_Load(object sender, EventArgs e)
        {
            empHead.Properties.DataSource = new HRController(new UCommand()).FindAll<Employee>("");
        }
    }
}