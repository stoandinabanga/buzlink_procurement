using Buzlink.Common.Domain;
using DataManager;
using Repository;
using System;

namespace Buzlink.Procurement.Business
{
    public class BranchManager:BranchController
    {
        public BranchManager(IUnitofWork command):base(command)
        {
        }
        public void Load()
        {
            try
            {
                globalInfo.Branches = FindByType(globalInfo.user?.Branch?.CompanyId ?? "", "Branch");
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
