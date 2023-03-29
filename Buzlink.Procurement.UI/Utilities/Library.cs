using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.UI 
{
   public class Library
    {
      public static string GetMACAddress()
        {
            string macAddress = "";
            try
            {
                foreach (NetworkInterface networkInterface in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (networkInterface.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
                    {
                        macAddress = networkInterface.GetPhysicalAddress().ToString();
                        if (macAddress != "")
                            break;
                    }
                }
                if (macAddress == "")
                {
                    foreach (NetworkInterface networkInterface in NetworkInterface.GetAllNetworkInterfaces())
                        macAddress = networkInterface.GetPhysicalAddress().ToString();
                }
            }
            catch (Exception ex)
            {
            }
            return macAddress;
        }
         
      protected static internal void PrintReport(XtraReport report)
        {
            var viewer  = new ReportViewer();
            viewer.documentViewer1.DocumentSource = report;
            DisplayForms.ViewForm(viewer);
        }

    }
}
