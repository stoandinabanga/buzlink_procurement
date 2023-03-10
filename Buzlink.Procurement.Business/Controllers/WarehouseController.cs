using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  WarehouseController   :  IValidateAndSaveEntity
    {
        private IUnitofWork service;
        public WarehouseController(IUnitofWork service) 
        {
            this.service = service;
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as WarehouseEntity;
            var res = new WarehouseValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            return service.repository.AddOrUpdate(entity);
        }

        public IList<WarehouseEntity> FindAll()
        {
             return service.repository.FindAll<WarehouseEntity>("", "");
        }

    }
}
