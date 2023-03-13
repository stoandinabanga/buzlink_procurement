using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class ItemTypeController  :IItemTypeController
    {
        private IUnitofWork service;
        public ItemTypeController(IUnitofWork service) 
        { 
            this.service = service;
        }
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var res = new ItemTypeValidator().Validate(entity as ItemTypeEntity);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            return service.repository.AddOrUpdate(entity);
        }

        public IList<ItemTypeEntity> FindAll()
        {
            return service.repository.FindAll<ItemTypeEntity>($"", "");
        }

        public IList<ItemTypeEntity> FindAllActive()
        {
            return FindAll();
        }

        public ItemTypeEntity FindOne(string Id)
        {
            return service.repository.FindOne<ItemTypeEntity>(Id, "");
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
