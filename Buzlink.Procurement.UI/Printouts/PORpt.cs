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
    public partial class PORpt  : DevExpress.XtraReports.UI.XtraReport
    {
        public PORpt()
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
                    email.Text = company?.Email ?? "";
                    tin.Text = company?.TIN ?? "";
                    var branchId = GetCurrentColumnValue("BranchId")?.ToString();
                    branchLabel .Text= globalInfo.Branches().ToList().FirstOrDefault(x => x.Id == branchId)?.Description;

                    var printNamecontroller = new PrintableNameController(command);
                    var ee = printNamecontroller.FindOne("PO");
                    if (ee == null) 
                    {
                        approver.Text = GetCurrentColumnValue("ApprovedBy").ToString();
                        approverposition.Text = GetCurrentColumnValue("ApprovedPosition").ToString();
                        this.approverdate.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
                        new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[ApprovedDate]")});
                        approverdate.TextFormatString = " {0:MMMM dd, yyyy}";
                    }
                    else
                    {
                        approver.Text = ee.FullName;
                        approverposition.Text = ee.Position;
                        approverdate.Text = "Date:  _____________";
                    }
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

        private void xrLabel7_AfterPrint(object sender, EventArgs e)
        {
            
        }
    }
}
