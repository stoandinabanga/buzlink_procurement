using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    public interface IPurchaseOrderController : IValidateAndSaveEntity,
        IFind<PurchaseOrderEntity>,
        IFindDetail<PurchaseOrderDetailEntity>,
        IUpdateStatus<PurchaseOrderEntity>
    {
        string GetReference();
        List<PurchaseOrderEntity> FindByStatus(string branchId, string status);
        List<PurchaseOrderEntity> FindForStockIn(string branchId);
        List<PurchaseOrderDetailEntity> FindForStockInDetail(string mainId);
    }
}
