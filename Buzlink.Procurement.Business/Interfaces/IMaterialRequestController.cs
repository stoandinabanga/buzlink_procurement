using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    public interface  IMaterialRequestController : IValidateAndSaveEntity,
        IFind<MaterialRequestEntity>,
        IFindDetail<MaterialRequestDetailEntity>,
        IUpdateStatus<MaterialRequestEntity>
    {
        string GetReference();
        IList<MaterialRequestEntity> FindByStatus(string branchId, string status);
    }
}
