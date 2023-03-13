using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    public interface IStockInController : IValidateAndSaveEntity,
        IFind<StockInEntity>,
        IFindDetail<StockInDetailEntity>,
        IUpdateStatus<StockInEntity>
    {
        string GetReference();
        IList<StockInEntity> FindByStatus(string branchId, string status);
    }
}
