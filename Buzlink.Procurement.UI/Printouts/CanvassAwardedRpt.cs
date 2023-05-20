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
    public partial class CanvassRpt  : DevExpress.XtraReports.UI.XtraReport
    {
        public CanvassRpt()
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

        private void xrLabel23_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var row = GetCurrentColumnValue("Supplier2Name").ToString();
            if (string.IsNullOrWhiteSpace(row))
            {
             this.xrLabel23.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
            | DevExpress.XtraPrinting.BorderSide.Right)
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            }
        }

        private void xrLabel17_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var row = GetCurrentColumnValue("Supplier2Name").ToString();
            if (string.IsNullOrWhiteSpace(row))
            {
                this.xrLabel17.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
               | DevExpress.XtraPrinting.BorderSide.Right)
               | DevExpress.XtraPrinting.BorderSide.Bottom)));
            }
        }

        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var row = GetCurrentColumnValue("Supplier2Name").ToString();
            if (string.IsNullOrWhiteSpace(row))
            {
                this.xrTableCell1.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom| DevExpress.XtraPrinting.BorderSide.Right)));
            }
        }

        private void xrLabel15_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var row = GetCurrentColumnValue("Supplier3Name").ToString();
            if (string.IsNullOrWhiteSpace(row))
            {
                this.xrLabel15.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
               | DevExpress.XtraPrinting.BorderSide.Right)
               | DevExpress.XtraPrinting.BorderSide.Bottom)));
            }
        }

        private void xrLabel1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var row = GetCurrentColumnValue("Supplier3Name").ToString();
            if (string.IsNullOrWhiteSpace(row))
            {
                this.xrLabel1.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
               | DevExpress.XtraPrinting.BorderSide.Right)
               | DevExpress.XtraPrinting.BorderSide.Bottom)));
            }
        }

        private void xrTableCell6_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var row = GetCurrentColumnValue("Supplier3Name").ToString();
            if (string.IsNullOrWhiteSpace(row))
            {
                this.xrTableCell6.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom | DevExpress.XtraPrinting.BorderSide.Right)));
            }
        }
    }
}
