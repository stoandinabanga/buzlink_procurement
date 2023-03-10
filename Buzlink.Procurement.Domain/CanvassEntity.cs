using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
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
        public string BranchId { get; set; }
        
        
        //MRF
        public string MRFId { get; set; }
        public DateTime MRFTransDate { get; set; }
        public string MRFReference { get; set; }

        //Purchase Request
        public string PRId  { get; set; }
        public DateTime PRTransDate { get; set; } 
        public string PRReference { get; set; }

        public string Remarks { get; set; }

        public string PreparedById { get; set; }
        public string PreparedBy { get; set; }
        public string PreparedPosition { get; set; }
        public DateTime PreparedDate { get; set; }


        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedPosition { get; set; }
        public DateTime ApprovedDate { get; set; } 
        public string Status { get; set; }

        public List<CanvassDetailEntity> Items { get; set; }
        public CanvassEntity()
        {
            Items = new List<CanvassDetailEntity>();
        }

    }

    public class CanvassDetailEntity : BaseEntity
    {
        public string CanvassId  { get; set; } 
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
        public bool Supplier1Awarded { get; set; }

        public string Supplier2Id { get; set; }
        public string Supplier2Name { get; set; }
        public decimal PPU2 { get; set; }
        public decimal Total2 { get; set; }

        public bool Supplier2Awarded { get; set; }

        public string Supplier3Id { get; set; }
        public string Supplier3Name { get; set; }
        public decimal PPU3 { get; set; }
        public decimal Total3 { get; set; }
        public bool Supplier3Awarded  { get; set; }


    }
}