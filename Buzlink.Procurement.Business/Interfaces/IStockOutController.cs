using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    interface IStockOutController : IValidateAndSaveEntity,
        IFind<StockOutEntity>,
        IFindDetail<StockOutDetailEntity>,
        IUpdateStatus<StockOutEntity> 
    {

        string GetReference();
        List<StockOutEntity> FindByStatus(string branchId, string status);
        List<StockOutEntity> FindForStockIn(string branchId);
        List<StockOutDetailEntity> FindForStockInDetail(string mainId);
    }
}
