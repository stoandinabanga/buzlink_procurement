using Buzlink.Common.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business.Controllers
{
    class ProcumentController:GenericController
    {
        public ProcumentController(IUnitofWork service) : base(service)
        {
        }

    }
}
