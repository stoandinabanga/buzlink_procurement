using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  CanvassController   : GenericController
    {
        private IUnitofWork service;
        public CanvassController(IUnitofWork service) : base(service)
        {
            this.service = service;
        }
        public override T AddOrUpdate<T>(T entity)
        {
            var res = new CanvassValidator().Validate(entity as CanvassEntity);
            if (res.Errors.Count > 0)  throw new System.Exception(res.Errors[0].ErrorMessage, null);
            return base.AddOrUpdate(entity);
        }
    }
}
