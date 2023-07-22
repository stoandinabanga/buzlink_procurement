using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
    [Table("item_master", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class ItemMasterEntity:BaseEntity
    {
        public string Code { get; set; }
        public string ShortName { get; set; }
        public string Description { get; set; }
        public string Generic  { get; set; }
        [MaxLength(50)]
        public string UoM { get; set; }
        [MaxLength(50)]
        public string Preparation  { get; set; }
        public string ClassId { get; set; }
        public string ClassName { get; set; }
        public string TypeId  { get; set; }
        public string Type { get; set; }
        public string Storage { get; set; }
        public bool WithExpiry { get; set; } 
        public bool Serialized   { get; set; } 
        public double ReorderPoint  { get; set; }
        public decimal Cost { get; set; }

        public string Brand { get; set; }
        public string Model { get; set; }
        public string Serial  { get; set; }

        public string UserId { get; set; }
        public string User { get; set; }
        public string GS   { get; set; }//Goods/Service
        //for Assembly Item 
        //auto deduct from inventory if sale or stockOut
        public bool AutoDeductComponents  { get; set; }

        public BindingList<PackingEntity> Packings  { get; set; }
        public BindingList<ItemMasterComponentEntity> Components   { get; set; }
        public ItemMasterEntity()
        {
            Packings = new BindingList<PackingEntity>();
            Components = new BindingList<ItemMasterComponentEntity>();
        }
    }

    [Table("packing", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class PackingEntity:BaseEntity
    {
        public string UnitCode { get; set; }
        public bool isBase { get; set; }  
        public string ItemId { get; set; }
        public double Qty { get; set; }
        public string UoM  { get; set; }
        public string UnitDescription { get; set; }
        public  decimal Cost { get; set; }
        public bool IsShow { get; set; }

    }

    [Table("beginning", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class BeginningEntity : BaseEntity
    {
        public string Type  { get; set; }
        public string Class   { get; set; }
        public string branchId  { get; set; }
        public string ItemId  { get; set; }
        public string Code  { get; set; }
        public string Description   { get; set; }
        public double Qty { get; set; }
        public string Unit { get; set; }
        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }

    }

    [Table("item_master_components", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class ItemMasterComponentEntity : BaseEntity
    {
        public string MainItemId  { get; set; }
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemDescription { get; set; }
        public double Qty { get; set; }//the Quantity to deduct from Inventory
        public string Unit { get; set; }
        public decimal Cost  { get; set; }

    }
}
