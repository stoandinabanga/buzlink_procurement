using Buzlink.Common.Domain;
using System;

namespace Buzlink.Procurement.UI
{
    public class BranchManager:BranchController
    {
        private UCommand UoW;
        public BranchManager(UCommand command):base(command)
        {
            UoW = command;
        }
        public void Load()
        {
            try
            {
                globalInfo.Branches = FindByType(globalInfo.user?.Branch?.CompanyId ?? "", "BRANCH");
            }
            catch (Exception )
            {
            }
        }
       public  void Add(BranchEntity model)
        {
            globalInfo.Branches.Add(model);
        }
        public void Remove(BranchEntity model)
        {
            globalInfo.Branches.Remove(model);
        }
    }
}
