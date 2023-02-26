using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
  public   class PurchaseRequestEntity:BaseEntity
    {
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string BranchId { get; set; }
        public string MRFId { get; set; }
        public DateTime MRFTransDate  { get; set; }
        public string MRFReference { get; set; }
        public string Remarks  { get; set; }
        public List<PurchaseRequestDetailEntity> Items { get; set; }
        public List<PurchaseRequestSignatoryEntity> Signatories { get; set; }

        public PurchaseRequestEntity()
        {
            Items = new List<PurchaseRequestDetailEntity>();
            Signatories = new List<PurchaseRequestSignatoryEntity>();
        }
    }

    public class PurchaseRequestDetailEntity:BaseEntity
    {
        public string PRId  { get; set; }
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public double Qty { get; set; }
        public string UoM  { get; set; }

        public double ConversionFactor   { get; set; }
        public double Converted  { get; set; }
        public string BaseUoM  { get; set; }

    }

    public class PurchaseRequestSignatoryEntity : BaseEntity
    {
        public string PRId { get; set; }
        public string PreparedBy { get; set; }
        public string PreparedPosition { get; set; }
        public string PreparedDate { get; set; }

        public string ApprovedBy { get; set; }
        public string ApprovedPosition { get; set; }
        public string ApprovedDate { get; set; }

    } 
}


