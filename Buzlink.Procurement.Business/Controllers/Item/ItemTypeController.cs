using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class ItemTypeController  : IValidateAndSaveEntity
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
    }
}
