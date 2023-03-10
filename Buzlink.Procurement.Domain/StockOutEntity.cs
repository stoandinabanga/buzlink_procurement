using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
  [Table("stock_out", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
  public  class  StockOutEntity : BaseEntity
    {
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string  BranchId { get; set; }
        //parent Refernece
        public string MRFId  { get; set; }
        public string MRFReference  { get; set; }
        public string MRFTransDate  { get; set; } 
        public string Remarks { get; set; }
        public string StockOutType   { get; set; }

        public List<StockOutDetailEntity> Items { get; set; }
        public StockOutSignatoryEntity  Signatory { get; set; }
    }

    public class StockOutDetailEntity : BaseEntity
    {
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }

        public double Qty  { get; set; }
        public string UoM { get; set; }
        public double BaseQty { get; set; }

    }

    public class  StockOutSignatoryEntity : BaseEntity
    {
        public string PreparedBy { get; set; }
        public string PreparedPosition { get; set; }
        public string PreparedDate { get; set; }

        public string ApprovedBy { get; set; }
        public string ApprovedPosition { get; set; }
        public string ApprovedDate { get; set; }

    }

}