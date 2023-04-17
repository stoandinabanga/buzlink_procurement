using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class ItemTypeController  :IItemTypeController
    {
        private string CompanyId;
        private IUnitofWork service;
        public ItemTypeController(IUnitofWork service) : base()
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        } 

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        { 
            var model = entity as ItemTypeEntity;
            model.CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
            var res = new ItemTypeValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            return service.repository.AddOrUpdate(entity); 
        }

        public IList<ItemTypeEntity> FindAll()
        {
            return service.repository.Where<ItemTypeEntity>($"{nameof(ItemTypeEntity.CompanyId)}='{CompanyId}'", $"", "");
        }

        public IList<ItemTypeEntity> FindAllActive()
        {
            return FindAll();
        }

        public ItemTypeEntity FindOne(string Id)
        {
            return service.repository.FindOne<ItemTypeEntity>(  Id, "");
        }

        public IList<ItemTypeEntity> FindPage(string param, int skip, int take)
        {
            throw new System.NotImplementedException();
        }

        public IList<ItemTypeEntity> Where(string param, string order)
        {
           return service.repository.Where<ItemTypeEntity>(param,"",order);
        }
        
    }
}
