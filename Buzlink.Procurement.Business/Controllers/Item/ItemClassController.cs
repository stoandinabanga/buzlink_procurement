using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business 
{
    public  class ItemClassController  : IValidateAndSaveEntity
    {
        private IUnitofWork service;
        public ItemClassController(IUnitofWork service)  
        { 
            this.service = service;
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as ItemClassEntity;
            var res = new ItemClassValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            return service.repository.AddOrUpdate(entity);
        }

        public List<ItemClassEntity> LoadActive()
        {
            return service.repository.Where<ItemClassEntity>($"Active='True'", "", "");
        } 
    }
}
