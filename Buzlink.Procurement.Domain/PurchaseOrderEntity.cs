using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
    [Table("po", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class PurchaseOrderEntity:BaseEntity
    { 
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string BranchId { get; set; }
        public string CanvassId { get; set; }
        public string CanvassDate { get; set; }
        public string CanvassReference  { get; set; }
        public string Remarks { get; set; }


        public string SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string SupplierAddress { get; set; }
        public string SupplierTIN { get; set; }
        public string SupplierContact { get; set; }

        public string TermName { get; set; }
        public int  TermDays { get; set; }


        //delivery Address 1
        public string Address1Name { get; set; }
        public string Address1Address { get; set; }
        public string Address1Contact  { get; set; }
        //address 2
        public string Address2Name { get; set; }
        public string Address2Address { get; set; }
        public string Address2Contact { get; set; }

        public List<PurchaseOrderDetailEntity> Items { get; set; }
 
        public PurchaseOrderEntity()
        {
            Status = "For Approval";
            Items = new List<PurchaseOrderDetailEntity>();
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
        public double BaseQty { get; set; }
        public decimal Price { get; set; }

    }

    public class PurchaseOrderSignatoryEntity : BaseEntity
    {
        public int SignOrder  { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string SignDate { get; set; }

    }
}