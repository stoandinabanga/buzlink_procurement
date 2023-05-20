using Auth.Domain;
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

namespace Buzlink.Procurement.UI.Components
{
    public partial class SignatoryComponent : DevExpress.XtraEditors.XtraUserControl
    {

        public SignatoryComponent()
        {
            InitializeComponent();
            Date = DateTime.Today;
        }
        private string _label="Approve by";
        public string Label
        {
            get { return _label; }
            set { _label = value;
                labelControl9.Text = value;
            }
        }


        private string _userId;
        public string userId
        {
            get { return _userId; }
            set { _userId = value;
            }
        }

        private string _signatoryName;

        public string SignatoryName
        {
            get { return _signatoryName; }
            set { 
                _signatoryName = value;
                approvername.Text = value;
            }
        }

        private string _position;
        public string SignatoryPosition
        {
            get { return _position; }
            set { _position = value;
                approverPosition.Text = value;
            }
        }

        private DateTime _ApprovedDate;

        public DateTime Date
        {
            get { return _ApprovedDate; }
            set { _ApprovedDate = value;
                approvedDate.DateTime = value;
            }
        }
       public void clear()
        {
            userId = "";
            SignatoryName = "";
            SignatoryPosition = "";
            Date =  new DateTime();
            approvername.Text = SignatoryName;
            approverPosition.Text = SignatoryPosition;
            approvedDate.DateTime = Date; 
        }

        public void setData(string name,string position,DateTime date,string id)
        {
            SignatoryName = name;
            SignatoryPosition = position;
            Date = date;
            userId = id;

        }
        //public void SetSource(List<User> signatories,string defaultUserId ="")
        //{
        //    approvername.Properties.DataSource = signatories;
        //    if (!string.IsNullOrWhiteSpace(defaultUserId)) approvername.EditValue = defaultUserId;
        //}
        private bool _disable;
        [Browsable(true)]
        public bool Disable
        {
            get { return _disable; }
            set { 
                _disable = value;
                approvername.Enabled = !value;
                approverPosition.Enabled = !value;
                approvedDate.Enabled = !value;
            }
        }

       

        private void approvername_EditValueChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    var u = approvername.GetSelectedDataRow() as User;
            //    if (u == null) return;
            //    approverPosition.Text = u.Position;
            //    ApproverId = u.Id;
            //    ApproverName = u.FullName;
            //    ApproverPosition = u.Position;
            //}
            //catch (Exception ex)
            //{
            //}
        }

        private void approvedDate_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                Date = approvedDate.DateTime;
            }
            catch (Exception ex)
            {
            }
        }
    }
}
