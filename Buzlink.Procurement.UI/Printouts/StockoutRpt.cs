using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Buzlink.Procurement.UI 
{ 
    public partial class StockoutRpt  : DevExpress.XtraReports.UI.XtraReport
    {
        public StockoutRpt() 
        {
            InitializeComponent();
        }

        private void StockInRpt_DataSourceDemanded(object sender, EventArgs e)
        {
            companyName.Text = globalInfo.user().Branch.CompanyName.ToUpper();
        }
    }
}
