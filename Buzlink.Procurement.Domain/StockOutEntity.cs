using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Buzlink.Procurement.Domain
{
  [Table("stock_out", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
  public  class  StockOutEntity : BaseEntity
    {
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string FromBranchId  { get; set; }
        public string BranchId  { get; set; }//To BranchId 
        public string MRFId  { get; set; }
        public string MRF  { get; set; } 
         
        public string Remarks { get; set; }
        public int  StockOutType   { get; set; }
        public bool IsOpen { get; set; } = true;


        public string UserId { get; set; }
        public string User { get; set; } 

        public string PreparedById { get; set; }
        public string PreparedBy { get; set; }
        public string PreparedPosition { get; set; }
        public DateTime PreparedDate { get; set; }

        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedPosition { get; set; }
        public DateTime ApprovedDate { get; set; } 
        public BindingList<StockOutDetailEntity> Items { get; set; }

        public StockOutEntity()
        {
            Items = new BindingList<StockOutDetailEntity>();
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

        public double MRFQty  { get; set; }
        public string MRFUoM  { get; set; }

        public string UoM { get; set; }
        public double Qty { get; set; }
        public decimal Price { get; set; }
        public decimal Total  { get; set; }

        public string Remarks { get; set; }
        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }

        public string Lot { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Serial { get; set; }



        public int sorting { get; set; }

    }
}