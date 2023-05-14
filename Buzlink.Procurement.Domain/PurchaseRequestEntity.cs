using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
    [Table("pr", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public   class PurchaseRequestEntity:BaseEntity
    {
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string BranchId { get; set; }
        public string MRFId { get; set; }
        public string MRFReference { get; set; }
        public string Remarks  { get; set; }
        public bool IsOpen { get; set; } = true;
        public string UserId { get; set; }
        public string User { get; set; }


        public string PreparedById { get; set; }
        public string PreparedBy { get; set; }
        public string PreparedPosition { get; set; }
        public DateTime PreparedDate { get; set; }

        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedPosition { get; set; }
        public DateTime ApprovedDate { get; set; }
        public string Reason { get; set; }
        public BindingList<PurchaseRequestDetailEntity> Items { get; set; }
 
        public PurchaseRequestEntity()
        {
            Status = "For Approval";
            Items = new BindingList<PurchaseRequestDetailEntity>();
        }
    }

    [Table("pr_detail", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class PurchaseRequestDetailEntity:BaseEntity
    {
        public string MainId   { get; set; }
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public double MRFQty { get; set; }
        public string MRFUoM { get; set; } 
        public double Qty { get; set; }
        public string UoM  { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }

        public double ConversionFactor   { get; set; }
        public double Converted  { get; set; }
        public string BaseUoM  { get; set; }
        public int sorting { get; set; }
    }
}


