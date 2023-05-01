using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.UI.Library
{
    public class MAC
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
    }
}
