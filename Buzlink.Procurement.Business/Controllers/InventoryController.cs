using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
   public class InventoryController : IInventoryController<InventoryEntity>
    {
        private IUnitofWork service;
        public InventoryController(IUnitofWork service)
        {
            this.service = service;
        }

        public InventoryEntity  FindByTransId(string transId,string type)
        {
            if (string.IsNullOrWhiteSpace(transId)) return null;
            //var companyId = DataManager.globalInfo.user.Branch.CompanyId;
            return service.repository.Where<InventoryEntity>($"{nameof(InventoryEntity.TransId)}='{transId}' and {nameof(InventoryEntity.Type)}='{type}'", "", "")
                .FirstOrDefault();
        }

        public IList<InventoryEntity> FindAll( )
        {
            var companyId = DataManager.globalInfo.user.Branch.CompanyId;
            return service.repository.Where<InventoryEntity>($"{nameof(InventoryEntity.companyId)}='{companyId}'", "","");
        }
        public IList<InventoryEntity> FindByBranch(string branchId)
        {
            return service.repository.Where<InventoryEntity>($"{nameof(InventoryEntity.BranchId)}='{branchId}'", "", "");
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model=entity as InventoryEntity ;
            model.companyId = DataManager.globalInfo.user.Branch.CompanyId;
            model.BranchName = DataManager.globalInfo.Branches.FirstOrDefault(x => x.Id == model.BranchId)?.Description ?? "";
            var res = new InventoryValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var main = service.repository.AddOrUpdate(entity);
           
            service.repository.Delete<InventoryDetailEntity>($"{nameof(InventoryDetailEntity.MainId)}='{model.Id}'");
            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
                item.sorting = counter;
                service.repository.Add(item);
                counter += 1;
            }
            return main;
        }  
    }
}
