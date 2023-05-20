using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{

    public interface  IStockTransferRequestController : IValidateAndSaveEntity ,
        IFindPage<StockTransferRequestEntity>
    {
        string GetReference();

        List<StockTransferRequestEntity> FindStockForTransfer (string branchId );
        List<StockTransferRequestDetailEntity> FindForPRORStockOutDetail (string mainId  );
    }
}
