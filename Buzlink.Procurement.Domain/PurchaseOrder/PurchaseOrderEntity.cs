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
    [Table("po", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class PurchaseOrderEntity:BaseEntity
    { 
        public string BranchId { get; set; }
        [NotMapped]
        public string BranchName  { get; set; }

        public string MRFId { get; set; }
        public string PRId { get; set; } 
        public string CanvassId { get; set; } 

        public string MRFReference  { get; set; }
        public string PRReference  { get; set; }
        public string CanvassReference   { get; set; }

        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string Remarks { get; set; }

        public string TermName { get; set; }
        public int  TermDays  { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string DeliveryVia { get; set; }
        public string SpecialInstruction  { get; set; }

        public string SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string SupplierAddress { get; set; }
        public string SupplierTIN { get; set; }
        public string SupplierContact { get; set; }
       
        //delivery Address 1
        public string DeliveryName1 { get; set; }
        public string DeliveryAddress1 { get; set; }
        public string DeliveryContact1 { get; set; }


        public string PreparedById { get; set; }
        public string PreparedBy { get; set; }
        public string PreparedPosition { get; set; }
        public DateTime PreparedDate { get; set; }

        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedPosition { get; set; }
        public DateTime ApprovedDate { get; set; }
        public bool IsOpen { get; set; } = true;
        public string UserId { get; set; }
        public string User { get; set; }
        public string Reason { get; set; }

        public BindingList<PurchaseOrderDetailEntity> Items { get; set; }
        public PurchaseOrderEntity()
        {
            Status = "For Approval";
            Items = new BindingList<PurchaseOrderDetailEntity>();
        }
    }

    [Table("po_detail", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class PurchaseOrderDetailEntity : BaseEntity
    {
        public string MainId  { get; set; }
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public double Qty { get; set; }
        public string UoM { get; set; }
        public decimal Price { get; set; }
        public decimal Total  { get; set; }


        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }
        public int sorting { get; set; } 

        public PurchaseOrderDetailEntity()
        {
        }
    }

    public class PurchaseOrderSignatoryEntity : BaseEntity
    {
        public int SignOrder  { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string SignDate { get; set; }

        public PurchaseOrderSignatoryEntity()
        {

        }
    }

}