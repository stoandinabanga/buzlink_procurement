using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Buzlink.Procurement.UI 
{ 
    public partial class StockInRpt  : DevExpress.XtraReports.UI.XtraReport
    {
        public StockInRpt()
        {
            InitializeComponent();
        }

        private void StockInRpt_DataSourceDemanded(object sender, EventArgs e)
        {
            companyName.Text = globalInfo.user().Branch.CompanyName.ToUpper();
        }
    }
}
