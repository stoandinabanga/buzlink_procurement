using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Domain
{
    [Table("stock_in", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public  class StockInEntity : BaseEntity
    {
        public string MRFId    { get; set; }
        public string PRId { get; set; }
        public string CanvassId { get; set; } 

        public string MRFReference     { get; set; }
        public string PRReference     { get; set; }
        public string CanvassReference      { get; set; }

        public int type { get; set; }//1=Direct|2=PO3=Transfer 
        public string typeId  { get; set; }//PO/Transfer
        public string typeReference { get; set; }

        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string  BranchId { get; set; } 
        public string Remarks { get; set; }
        public string SupplierId { get; set; }
        public string SupplierName { get; set; }


        public string PreparedById { get; set; }
        public string PreparedBy { get; set; }
        public string PreparedPosition { get; set; }
        public DateTime PreparedDate { get; set; }

        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedPosition { get; set; }
        public DateTime ApprovedDate { get; set; }
  
        public List<StockInDetailEntity> Items { get; set; }
        public StockInEntity()
        {
            Items = new List<StockInDetailEntity>();
            Status = "For Approval";
        }
        public StockInEntity(string status="For Approval")
        {
            Items = new List<StockInDetailEntity>();
            Status = status;
        }
    }

    [Table("stockin_detail", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class StockInDetailEntity : BaseEntity
    {
        public string MainId  { get; set; }
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public double BalanceQty  { get; set; }
        public string UoM { get; set; }
        public decimal Price  { get; set; }
        public decimal Total  { get; set; }
        public string Remarks  { get; set; }
        public bool IsOpen  { get; set; }

        //Received Info
        public double ReceivedQty { get; set; }
        public string ReceivedUoM { get; set; }
        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }

    }
}