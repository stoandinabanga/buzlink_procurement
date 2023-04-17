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
                globalInfo.CompanyBranches = FindByType(globalInfo.user?.Branch?.CompanyId ?? "",  BRANCH_TYPE.BRANCH);
            }
            catch (Exception )
            {
            }
        }
        public  void Add(BranchEntity model)
        {
            globalInfo.CompanyBranches.Add(model);
        }

        public void Remove(BranchEntity model)
        {
            globalInfo.CompanyBranches.Remove(model);
        }
    }
}
