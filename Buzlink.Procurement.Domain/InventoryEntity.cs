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
    [Table("inventory", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public  class InventoryEntity:BaseEntity
    {
        public DateTime TransDate { get; set; }
        public string companyId    { get; set; }
        public string WarehouseId    { get; set; }
        public string BranchId   { get; set; }
        public string BranchName    { get; set; }
        public string Type { get; set; } 

        public string TransId { get; set; }
        public string Reference { get; set; }
   
        public string UserId { get; set; }
        public string User { get; set; }
        public string Remarks { get; set; }

        public List<InventoryDetailEntity> Items  { get; set; }

        public InventoryEntity()
        {
            Items = new List<InventoryDetailEntity>();
        }
    }

    [Table("inventory_detail", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class InventoryDetailEntity:BaseEntity
    {
        public string MainId { get; set; }
        public DateTime TransDate { get; set; }
        public string Reference  { get; set; }
        public string Type   { get; set; }
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string UoM { get; set; }
        public decimal Price { get; set; }
        public double Qty { get; set; }
        public decimal Total { get; set; }
        public string Remarks { get; set; }

        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }

        public string Lot { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Serial { get; set; }
        public int sorting { get; set; }
        [NotMapped]
        public double Running  { get; set; }
    }
}
