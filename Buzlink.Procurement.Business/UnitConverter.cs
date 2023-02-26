using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
   public class UnitConverter
    {
       public static  double ToBase(double unitQty, double conversionFactor)
        {
            return unitQty / (conversionFactor==0 ? 1: conversionFactor)  ;
        }
    }
}
