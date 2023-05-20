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
    [Table("stock_transfer_rr", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public  class StockTransferReceivingEntity : BaseEntity
    {
        public string TransferRequestId { get; set; }
        public string TransferId { get; set; }
        public string TransferRequestReference { get; set; }
        public string TransferReference { get; set; }
        public string UserId { get; set; }
        public string User { get; set; }
        public string Reference { get; set; }
        public DateTime TransDate { get; set; }
        public string  BranchId { get; set; } 
        public string  FromBranchId { get; set; }
        public string Remarks { get; set; } 
        public string PreparedById { get; set; }
        public string PreparedBy { get; set; }
        public string PreparedPosition { get; set; }
        public DateTime PreparedDate { get; set; }
        public string ApprovedById { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedPosition { get; set; }
        public DateTime ApprovedDate { get; set; }
        public string Reason { get; set; }
        public BindingList<StockTransferReceivingDetailEntity> Items { get; set; }
        public StockTransferReceivingEntity()
        {
            Items = new BindingList<StockTransferReceivingDetailEntity>();
            Status = "For Approval";
        } 
    }

    [Table("stock_transfer_rr_detail", Schema = SCHEMA.PROCUREMENT_SCHEMA)]
    public class StockTransferReceivingDetailEntity : BaseEntity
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

        public string Lot { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Serial { get; set; }


        //Received Info
        public double ReceivedQty { get; set; }

        public string ReceivedUoM { get; set; }
        public double ConversionFactor { get; set; }
        public double Converted { get; set; }
        public string BaseUoM { get; set; }
        public int sorting { get; set; }

    }
}