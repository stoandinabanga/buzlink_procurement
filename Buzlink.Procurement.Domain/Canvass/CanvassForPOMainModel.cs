using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
    /// <summary>
    /// For PO MODEL
    /// </summary>
   public class CanvassForPOMainModel
    {
        public string MRFId { get; set; }
        public string PRId { get; set; }
        public string CanvassId  { get; set; }
        public string BranchId  { get; set; } 
        public string MRFReference { get; set; }
        public string PRReference  { get; set; }
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string SupplierName { get; set; }
        public string SupplierId { get; set; }
        public string Remarks { get; set; }
        public List<CanvassForPODetailModel> Items { get; set; }
        public CanvassForPOMainModel()
        {
            Items = new List<CanvassForPODetailModel>();
        }
    }

    public class CanvassForPODetailModel
    {
        public string DetailId { get; set; }
        public string ItemId { get; set; }
        public string ItemCode  { get; set; }
        public string ItemName { get; set; }
        public string UoM  { get; set; }
        public  double Qty { get; set; }
        public  decimal Price  { get; set; } 
        public decimal Total { get; set; }

        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }
    }
}
