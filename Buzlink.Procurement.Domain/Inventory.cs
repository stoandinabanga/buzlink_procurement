using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
    [Table("inventory", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public  class InventoryEntity:BaseEntity
    {
        public DateTime TransDate { get; set; }
        public string TransId  { get; set; }
        public string BranchId   { get; set; }
        public string WarehouseId  { get; set; }
        public string Reference { get; set; }
        public string ItemId { get; set; }
        public double Quantity  { get; set; }
        public string Unit { get; set; }
        public double BaseQty { get; set; }
        public double ConversionFactor  { get; set; }
        public string BaseUnit { get; set; }
        public string Lot { get; set; }
        public decimal Cost { get; set; }
        public DateTime Expiry { get; set; }
        public string User { get; set; }
        public string Remarks { get; set; }
        public string BatchId { get; set; }


    }
}
