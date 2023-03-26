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
    [Table("item_master", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class ItemMasterEntity:BaseEntity
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public string Generic  { get; set; }
        public string UoM { get; set; }
        public string ClassId { get; set; }
        public string ClassName { get; set; }
        public string TypeId  { get; set; }
        public string Type { get; set; }
        public string Storage { get; set; }
        public bool WithExpiry { get; set; }
        public bool MonitorROP  { get; set; }
        public bool Serialized   { get; set; }
        public double ReorderPoint  { get; set; }

        public string Brand { get; set; }
        public string Model { get; set; }
        public string Serial  { get; set; }

        public string UserId { get; set; }
        public string User { get; set; }

        public BindingList<PackingEntity> Packings  { get; set; }
        public BindingList<BeginningEntity> Beginning   { get; set; }

        public ItemMasterEntity()
        {
            Packings = new BindingList<PackingEntity>();
            Beginning = new BindingList<BeginningEntity>();
        }
    }

    [Table("packingentity", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class PackingEntity:BaseEntity
    {
        public bool isBase { get; set; } 
        public string ItemId { get; set; }
        public double Qty { get; set; }
        public string UoM  { get; set; }
        public decimal SellingPrice  { get; set; }
    }

    [Table("beginning", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class BeginningEntity : BaseEntity
    {
        public string ItemId  { get; set; }
        public double Qty { get; set; }
        public string Unit { get; set; }
        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }
    }
}
