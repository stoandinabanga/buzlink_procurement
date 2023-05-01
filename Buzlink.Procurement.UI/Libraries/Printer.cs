using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.UI 
{
   public class Printer   
    {
        protected static internal void PrintReport(XtraReport report)
        {
            var viewer = new ReportViewer();
            viewer.documentViewer1.DocumentSource = report;
            DisplayForms.ViewForm(viewer);
        }
    }

}
