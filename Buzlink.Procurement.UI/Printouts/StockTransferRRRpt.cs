using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Linq;

namespace Buzlink.Procurement.UI 
{ 
    public partial class StockTransferRRRpt  : DevExpress.XtraReports.UI.XtraReport
    {
        public StockTransferRRRpt()
        {
            InitializeComponent();
        }

        private void StockInRpt_DataSourceDemanded(object sender, EventArgs e)
        {
            try
            {
                using (var command = new UCommand())
                {
                    var company = new CompanyController(command).FindOne(globalInfo.user().Branch.CompanyId);
                    companyName.Text = globalInfo.user().Branch.CompanyName;
                    if (company == null) return;
                    address.Text = company?.Address ?? "";
                    contact.Text = company?.Contact ?? "";
                    var branchId = GetCurrentColumnValue("BranchId")?.ToString();
                    branchLabel.Text = globalInfo.Branches().ToList().FirstOrDefault(x => x.Id == branchId)?.Description;
                }
                var row = GetCurrentColumnValue("Status")?.ToString();
                if (row.ToUpper() == "CANCELLED")
                {
                    this.Watermark.Text = "CANCELLED";
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}
