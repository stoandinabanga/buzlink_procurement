
using Auth.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.UI
{
   public class globalInfo
    {
        public static User  user { get; set; }
        public static IList<SupplierEntity> Suppliers  { get; set; }
        public static IList<ItemMasterEntity> Items   { get; set; }
    }
}
