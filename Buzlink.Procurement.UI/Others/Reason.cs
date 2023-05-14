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
    public partial class Reason : DevExpress.XtraEditors.XtraForm
    {
        public string reason="";
        public Reason()
        {
            InitializeComponent();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(memoEdit1.Text))
            {
                Msg.Critical("Enter Reason");
                return;
            }
            reason = memoEdit1.Text;
            DialogResult = DialogResult.OK;
        }
    }
}