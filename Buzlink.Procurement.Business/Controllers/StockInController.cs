using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  StockInController   : GenericController
    {
        private IUnitofWork service;
        public StockInController(IUnitofWork service)  
        {
            this.service = service;
        }

        public override T ValidateAndSave<T>(T entity)
        {
            var res = new StockInValidator().Validate(entity as StockInEntity);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            return service.repository.AddOrUpdate(entity);
        }
    }
}
