using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
  public  class CanvassEntity : BaseEntity
    {
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string BranchId { get; set; }
        public string PRId  { get; set; }
        public DateTime PRTransDate { get; set; } 
        public string PRReference { get; set; }
        public string Remarks { get; set; }
        public string SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string SupplierAddress { get; set; }
        public string SupplierTIN { get; set; }
        public string SupplierContact  { get; set; }
        public List<CanvassDetailEntity> Items { get; set; }
    }

    public class CanvassDetailEntity : BaseEntity
    {
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public double Qty { get; set; }
        public string UoM { get; set; }
        public double BaseQty { get; set; }

        public decimal Price  { get; set; }
        public bool isAwarded  { get; set; }

    }
}