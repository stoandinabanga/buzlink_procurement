using Auth.Business;
using Auth.Domain;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.UI
{
    public class UserManager:UserController
    {
        private UCommand service ;
        public UserManager(UCommand command) : base(command)
        {
            service = command;
        }

        public void Load( )
        {
           globalInfo.Users = FindAllActive();
        }

        public IList<User> FindAllExceptCurrent()
        {
            try
            {
                return globalInfo.Users.Where(x => x.Id != globalInfo.user.Id).ToList();
            }
            catch (System.Exception ex)
            {
                return null;
            }
        }

       public void Add(User model)
        {
            globalInfo.Users.Add(model);
        }
        public void Remove(User model)
        {
            globalInfo.Users.Remove(model);
        }
    }
}
