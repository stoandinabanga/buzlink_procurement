using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    public interface IPurchaseRequestController : IValidateAndSaveEntity,
        IFind<PurchaseRequestEntity>,
        IFindDetail<PurchaseRequestDetailEntity>,
        IUpdateStatus<PurchaseRequestEntity>
    {
        string GetReference();
         List<PurchaseRequestEntity> FindByStatus(string branchId, string status);
         List<PurchaseRequestEntity> FindPRForCanvass(string branchId);
         List<PurchaseRequestDetailEntity> FindPRForCanvassDetail(string mainId);
    }
}
