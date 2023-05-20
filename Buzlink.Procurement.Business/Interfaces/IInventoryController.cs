using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    public interface IInventoryController<T> : IValidateAndSaveEntity 
    {
        IList<InventoryReportModel> FindByBranch(string branchId);
        DataTable FindStockCard(string branchId, string itemId, int page, int take);

    }
}
