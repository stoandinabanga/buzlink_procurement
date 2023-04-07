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
    [Table("adjustment",Schema =SCHEMA.PROCUREMENT_SCHEMA)]
    public   class StockAdjustmentEntity:BaseEntity
    {
        public DateTime TransDate { get; set; }
        public string Reference { get; set; }
        public string BranchName { get; set; }
        public string BranchId { get; set; }
        public string Remarks { get; set; }
        public string User { get; set; }
        public string UserId  { get; set; }
        public  bool IsActualInventory  { get; set; }

        public string ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
      
        public decimal Price { get; set; }
        public decimal Total { get; set; }

        public double Qty { get; set; }
        public string UoM { get; set; }
        public double ConvertedQty { get; set; }
        public string ConvertedUoM { get; set; }
        public double VarianceQty { get; set; }
        public string VarianceUoM { get; set; }


        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }

        public StockAdjustmentEntity()
        {
            Price = 0;
            Total = 0;
        }
    }
}
