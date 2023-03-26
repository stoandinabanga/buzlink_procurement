using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
  public  class InventoryReportModel
    {
        public string ItemId { get; set; }
        public string Type { get; set; }
        public string Class { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public  double Stocks { get; set; }
        public  string Unit  { get; set; }


    }
}
