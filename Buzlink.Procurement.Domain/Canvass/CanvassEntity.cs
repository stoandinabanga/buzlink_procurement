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
    [Table("canvass", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public  class CanvassEntity : BaseEntity
    {
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        [MaxLength(38)]
        public string BranchId { get; set; }

        //MRF
        [MaxLength(38)]
        public string MRFId { get; set; }
        [MaxLength(38)]
        public string PRId { get; set; }

        public string MRFReference { get; set; }
        //Purchase Request
        public string PRReference { get; set; }

        [MaxLength(38)]
        public string Supplier1Id { get; set; }
        [MaxLength(38)]
        public string Supplier2Id { get; set; }
        [MaxLength(38)]
        public string Supplier3Id { get; set; }

        public string Supplier1Name { get; set; }
        public string Supplier2Name { get; set; }
        public string Supplier3Name { get; set; }

        public string Remarks { get; set; }
        public string PreparedById { get; set; }
        public string PreparedBy { get; set; }
        public string PreparedPosition { get; set; }
        public DateTime PreparedDate { get; set; }

        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedPosition { get; set; }
        public DateTime ApprovedDate { get; set; }

        public string AwardingProcessById { get; set; }
        public string AwardingProcessBy  { get; set; }

        public bool IsAwarded   { get; set; } 
        public BindingList<CanvassDetailEntity> Items { get; set; }
        public BindingList<CanvassDetailEntity> Awarded { get; set; }

        public string UserId { get; set; }
        public string User { get; set; }

        public string Reason { get; set; }
        public bool IsOpen { get; set; } = true;
        public CanvassEntity()
        {
            Items = new BindingList<CanvassDetailEntity>();
            Awarded = new BindingList<CanvassDetailEntity>();
            Status = "For Awarding";
        } 
    }

    [Table("canvass_detail", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class CanvassDetailEntity : BaseEntity
    {
        public string MainId  { get; set; } 
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public double Qty { get; set; }
        public string UoM { get; set; }

        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }

        public string Supplier1Id { get; set; }
        public string Supplier1Name { get; set; }
        public decimal PPU1 { get; set; }
        public decimal Total1 { get; set; } 
        public string Supplier1Remarks  { get; set; }
        public double Supplier1Awarded { get; set; }

        public string Supplier2Id { get; set; }
        public string Supplier2Name { get; set; }
        public decimal PPU2 { get; set; }
        public decimal Total2 { get; set; }
        public string Supplier2Remarks { get; set; }
        public double Supplier2Awarded { get; set; }

        public string Supplier3Id { get; set; }
        public string Supplier3Name { get; set; }
        public decimal PPU3 { get; set; }
        public decimal Total3 { get; set; }
        public string Supplier3Remarks { get; set; }
        public double Supplier3Awarded { get; set; }

        public decimal AwardTotal1 { get; set; }
        public decimal AwardTotal2 { get; set; }
        public decimal AwardTotal3 { get; set; }

        public int sorting { get; set; }
    }
}

