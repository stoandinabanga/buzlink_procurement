using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    public interface ICanvassController : IValidateAndSaveEntity,
        IFind<CanvassEntity>, 
        IUpdateStatus<CanvassEntity>
    {
        string GetReference();
        IList<CanvassEntity> FindByStatus(string branchId, string status);
        CanvassEntity FindDetails(CanvassEntity model);
        List<CanvassForPOMainModel> FindCanvassForPOMain(string branchId );
        List<CanvassForPODetailModel> FindCanvassDetailForCanvass(string mainId,string supplierId);

    }
}
