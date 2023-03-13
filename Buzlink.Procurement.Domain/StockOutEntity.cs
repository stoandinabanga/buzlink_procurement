using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Buzlink.Procurement.Domain
{
  [Table("stock_out", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
  public  class  StockOutEntity : BaseEntity
    {
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string BranchId  { get; set; }
        public string TransferToBranchId  { get; set; }
        public string MRFId  { get; set; }
        public string MRF  { get; set; } 
         
        public string Remarks { get; set; }
        public int  StockOutType   { get; set; }

        public string PreparedById { get; set; }
        public string PreparedBy { get; set; }
        public string PreparedPosition { get; set; }
        public DateTime PreparedDate { get; set; }

        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedPosition { get; set; }
        public DateTime ApprovedDate { get; set; } 
        public List<StockOutDetailEntity> Items { get; set; }

        public StockOutEntity()
        {
            Items = new List<StockOutDetailEntity>();
            Status = "For Approval";
        }
    }

    [Table("stockout_detail", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class StockOutDetailEntity : BaseEntity
    {
        public string MainId { get; set; }
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public double Qty  { get; set; }
        public string UoM { get; set; }

        public string Remarks { get; set; }
        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }
    }
}