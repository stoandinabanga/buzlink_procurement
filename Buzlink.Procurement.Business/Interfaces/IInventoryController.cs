using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
    public interface IInventoryController<T> : IValidateAndSaveEntity 
    {
        IList<T> FindAll();
        IList<T> FindByBranch(string branchId);

    }
}
