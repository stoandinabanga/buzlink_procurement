using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
    [Table("mrf", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class MRFEntity:BaseEntity
    {
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string BranchId { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; } = "For Approval";
        public bool Closed { get; set; } = false;

        public string PreparedById { get; set; }
        public string PreparedBy { get; set; }
        public string PreparedPosition { get; set; }
        public DateTime PreparedDate { get; set; }

        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedPosition { get; set; }
        public DateTime ApprovedDate { get; set; }

        public List<MRFDetailEntity> Items { get; set; }
        public MRFEntity()
        {
            Items = new List<MRFDetailEntity>();
        }
    }
    public class MRFDetailEntity : BaseEntity
    {
        public string MainId { get; set; }
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public double Qty { get; set; }
        public string UoM { get; set; }

        public string Remarks { get; set; }
        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }
    }

}
