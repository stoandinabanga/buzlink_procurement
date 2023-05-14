using Auth.Domain;
using Buzlink.Procurement.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.UI 
{
   public class CommonFunctions
    {
       public static List<User> GetSignatories(SignatoryTypes type, string branchId, string defaultUser, bool includeCancelled = false)
        {
            try
            {
                using (var command = new UCommand(false))
                {
                    var userSigController = new SignatoryController(command);
                    return  userSigController.GetUserSignatories(type.Value, branchId, includeCancelled);
                }
            }
            catch (Exception ex)
            {
                return new List<User>();
            }
        }

        public static  bool CanSigned(SignatoryTypes type, string branchId)
        {
            try
            {
                using (var command = new UCommand(false))
                {
                    var userSigController = new SignatoryController(command);
                    var result= userSigController.CanSigned(type.Value, branchId, globalInfo.user().Id);
                    if (result == null) return false;
                    if (string.IsNullOrWhiteSpace(result.Id)) return false;
                    return true;
                }
            }
            catch (Exception ex)
            {
                return  false;
            }
        }
    }
}
