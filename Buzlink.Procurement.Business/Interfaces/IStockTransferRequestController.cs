using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{

    public interface  IStockTransferRequestController : IValidateAndSaveEntity,
        IFind<StockTransferRequestEntity>,
        IFindDetail<StockTransferRequestDetailEntity>,
        IUpdateStatus<StockTransferRequestEntity>
    {
        string GetReference();
        List<StockTransferRequestEntity> FindByStatus(string branchId, string status);

        List<StockTransferRequestEntity> FindForPRORStockOut (string branchId );
        List<StockTransferRequestDetailEntity> FindForPRORStockOutDetail (string mainId  );
    }
}
