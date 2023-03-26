using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business 
{
   public interface IBeginningController:IValidateAndSaveEntities 
    {
         List<BeginningEntity> FindAll( );
         List<BeginningEntity> FindByBranch(string branchId);

    }
}
