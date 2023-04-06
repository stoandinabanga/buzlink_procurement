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
        IFind<StockTransferEntity>,
        IFindDetail<StockTransferDetailEntity>,
        IUpdateStatus<StockTransferEntity> 
    {

        string GetReference();
        List<StockTransferEntity> FindByStatus(string branchId, string status);
        List<StockTransferEntity> FindForStockIn(string branchId);
        List<StockTransferDetailEntity> FindForStockInDetail(string mainId);
    }
}
