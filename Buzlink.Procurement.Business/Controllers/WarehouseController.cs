using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  WarehouseController   : GenericController
    {
        private IUnitofWork service;
        public WarehouseController(IUnitofWork service) : base(service)
        {
            this.service = service;
        }
        public override T AddOrUpdate<T>(T entity)
        {
            var model = entity as WarehouseEntity;
            var res =  new WarehouseValidator().Validate(model);
            if (res.Errors.Count > 0)  throw new System.Exception(res.Errors[0].ErrorMessage, null);
            return base.AddOrUpdate(entity);
        }
    }
}
