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
            int BaseUoM = 1;
            return BaseUoM * unitQty / (conversionFactor==0 ? 1: conversionFactor)  ;
        } 
        public static double ToUnit(double unitQty, double conversionFactor)
        {
            int BaseUoM = 1;
            return BaseUoM * unitQty * conversionFactor;
        }  
    }
}
