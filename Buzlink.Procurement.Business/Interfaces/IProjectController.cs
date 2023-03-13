using Buzlink.Common.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business.Interfaces
{
    interface IProjectController : IValidateAndSaveEntity,
        IFind<BranchEntity>,
        IUpdateStatus<BranchEntity>
    {
    }
}
