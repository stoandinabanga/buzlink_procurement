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
    public partial class FilterComponent : DevExpress.XtraEditors.XtraUserControl
    {
        public FilterComponent()
        {
            InitializeComponent();
            set();
        }
        private void set()
        {
            dateEdit1.DateTime = DateTime.Today;
            dateEdit2.DateTime = DateTime.Today;
            comboBoxEdit1.Text = "Today";
            filterData();
        }
        private DateTime fromDate;
        public DateTime FromDate
        {
            get { return fromDate; }
            set { fromDate = value;
                dateEdit1.DateTime = value;
            }
        }
        private DateTime _toDate;
        public bool HideDate { get; set; } = true;

        public DateTime ToDate
        {
            get { return _toDate; }
            set { _toDate = value;
                dateEdit2.DateTime = value;
            }
        }

        private void comboBoxEdit1_SelectedIndexChanged(object sender, EventArgs e)
        {
            filterData();
        }
        void filterData()
        {
            var range = new DateRange();
            dateEdit1.Enabled = comboBoxEdit1.Text == "Range";
            dateEdit2.Enabled = comboBoxEdit1.Text == "Range";
            dateEdit1.Visible = HideDate;
            dateEdit2.Visible = HideDate;
            switch (comboBoxEdit1.Text)
            {
                case "Today":
                    range = FilterRangeDate.Today(DateTime.Today);
                    dateEdit1.DateTime = range.Start;
                    dateEdit2.DateTime = range.End;
                    break;
                case "Yesterday":
                    range = FilterRangeDate.YesterDay(DateTime.Today);
                    dateEdit1.DateTime = range.Start;
                    dateEdit2.DateTime = range.End;
                    break;
                case "This Week":
                    range = FilterRangeDate.ThisWeek(DateTime.Today);
                    dateEdit1.DateTime = range.Start;
                    dateEdit2.DateTime = range.End;
                    break;
                case "Last Week":
                    range = FilterRangeDate.LastWeek(DateTime.Today);
                    dateEdit1.DateTime = range.Start;
                    dateEdit2.DateTime = range.End;
                    break;
                case "This Month":
                    range = FilterRangeDate.ThisMonth(DateTime.Today);
                    dateEdit1.DateTime = range.Start;
                    dateEdit2.DateTime = range.End;
                    break;
                case "Last Month":
                    range = FilterRangeDate.LastMonth(DateTime.Today);
                    dateEdit1.DateTime = range.Start;
                    dateEdit2.DateTime = range.End;
                    break;
                case "This Year":
                    range = FilterRangeDate.ThisYear(DateTime.Today);
                    dateEdit1.DateTime = range.Start;
                    dateEdit2.DateTime = range.End;
                    break;
                case "Last Year":
                    range = FilterRangeDate.LastYear(DateTime.Today);
                    dateEdit1.DateTime = range.Start;
                    dateEdit2.DateTime = range.End;
                    break;
                default:
                    range = FilterRangeDate.Today(DateTime.Today);
                    dateEdit1.DateTime = range.Start;
                    dateEdit2.DateTime = range.End;
                    break;
            }
            FromDate = dateEdit1.DateTime;
            ToDate = dateEdit2.DateTime;
        }
    }
}
