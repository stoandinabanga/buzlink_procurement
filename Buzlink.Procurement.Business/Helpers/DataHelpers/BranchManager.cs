using Buzlink.Common.Domain;
using DataManager;
using Repository;
using System;

namespace Buzlink.Procurement.Business
{
    public class BranchManager:BranchController
    {
        public BranchManager(IUnitofWork command,string CompanyId):base(command, CompanyId)
        {
        }
        public void Load()
        {
            try
            {
                globalInfo.CompanyBranches = FindByType(BRANCH_TYPE.BRANCH);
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
