using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
  public   class PurchaseRequestEntity:BaseEntity
    {
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string BranchId { get; set; }
        public string MRFId { get; set; }
        public DateTime MRFTransDate  { get; set; }
        public string MRFReference { get; set; }
        public string Remarks  { get; set; }
        public List<PurchaseRequestDetailEntity> Items { get; set; }
    }

    public class PurchaseRequestDetailEntity:BaseEntity
    {
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public double Qty { get; set; }
        public string UoM  { get; set; }
        public double BaseQty  { get; set; }
    }
}


