using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    interface IStockTransferController : IValidateAndSaveEntity,
        IFindPage<StockTransferEntity>
    {
        string GetReference();
        List<StockTransferEntity> FindForStockTransferReceiving(string branchId);
        List<StockTransferDetailEntity> FindForStockTransferReceivingDetail(string mainId);
    }
}
