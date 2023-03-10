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
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string  BranchId { get; set; }
        //parent Refernece
        public string ParentType { get; set; }//PO/Transfer
        public string ParenId  { get; set; }
        public DateTime ParentTransDate { get; set; } 
        public DateTime ParentRerence { get; set; } 
        public string Remarks { get; set; }
        public string SupplierId { get; set; }
        public string SupplierName { get; set; }
        public List<StockInDetailEntity> Items { get; set; }
    }

    public class StockInDetailEntity : BaseEntity
    {
        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public double BalanceQty  { get; set; }
        public string UoM { get; set; }
        public decimal Price  { get; set; }

        public double BaseQty { get; set; }
        public string Remarks  { get; set; }
        
        //Received Info
        public double ReceivedQty { get; set; }
        public string ReceivedUoM { get; set; }
        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }
    }
}