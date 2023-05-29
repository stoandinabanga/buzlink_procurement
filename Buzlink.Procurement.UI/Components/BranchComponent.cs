using Buzlink.Common.Domain;
using Buzlink.Extensions;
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
    [DefaultEvent("OnBrachSelection")]
    public partial class BranchComponent : DevExpress.XtraEditors.XtraUserControl
    {
        public delegate void OnBrachSelectionHandler(BranchEntity branch,bool all);
        public event OnBrachSelectionHandler OnBrachSelection ;
        public BranchComponent()
        {
            InitializeComponent();
            Height = branch.Height + 5;
        }
        private string _branchId;
        public string BranchId
        {
            get { return _branchId; }
            set { _branchId = value;
                branch.EditValue = value;
            }
        }
        public string BranchName { get; set; }
        
        private  List<BranchEntity> _ds; 
        public List<BranchEntity> Datasource
        {
            get { return _ds; }
            set { 
                try
                {
                    _ds = value;
                    branch.Properties.DataSource = value;
                    branch.EditValue = globalInfo.user().Branch.Id;
                    BranchName = globalInfo.user().Branch.Description;
                    BranchId = globalInfo.user().Branch.Id;
                }
                catch (Exception)
                {
                }
            }
        }
        private bool _IsAll;
        public bool IsAll
        {
            get { return _IsAll; }
            set { _IsAll = value;
                checkEdit1.Checked = value;
            }
        }


        private bool _showAll;

        public bool ShowAllVisible
        {
            get { return _showAll; }
            set { _showAll = value;
                checkEdit1.Visible = value;
                //if (value)  branch.Width = branch.Width - 43;
                //if (!value)  branch.Width = branch.Width + 43;
            }
        }

       public  string getCommaSeparatedList()
        {
            try
            {
                var brances = branch.Properties.DataSource as List<BranchEntity>;
                string branchesstr = "";
                brances.ForEach(x =>
                {
                    branchesstr = branchesstr + x.Description + ",";
                });
                branchesstr = branchesstr.RLC();
                return branchesstr;
            }
            catch (Exception)
            {
                return "";
            }
        }

        private void branch_EditValueChanged(object sender, EventArgs e)
        {
            try
            {
                var b = branch.GetSelectedDataRow() as BranchEntity;
                if (b == null) return;
                BranchId = b.Id;
                BranchName = b.Description;
                OnBrachSelection?.Invoke(b,IsAll);
            }
            catch (Exception ex)
            {
            }
        }

        private void checkEdit1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                IsAll = checkEdit1.Checked;
                var b = branch.GetSelectedDataRow() as BranchEntity;
                OnBrachSelection?.Invoke(b,IsAll);
            }
            catch (Exception)
            {
            }
        }
    }
}
