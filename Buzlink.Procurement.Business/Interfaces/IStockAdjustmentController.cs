using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    public interface IStockAdjustmentController : IValidateAndSaveEntity 
    {
        List<StockAdjustmentEntity> FindPage(int page, int take, string branchId);
        string GetReference();
    }

}
