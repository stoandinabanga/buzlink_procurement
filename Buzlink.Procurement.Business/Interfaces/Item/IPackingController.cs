using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  interface IPackingController : IValidateAndSaveEntity
        ,IFind<PackingEntity> 
        ,IFindDetail<PackingEntity>
    {
    }
}
