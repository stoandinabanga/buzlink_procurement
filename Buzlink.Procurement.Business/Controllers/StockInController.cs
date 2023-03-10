using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  StockInController   : IValidateAndSaveEntity
    {
        private IUnitofWork service;
        public StockInController(IUnitofWork service)  
        {
            this.service = service;
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var res = new StockInValidator().Validate(entity as StockInEntity);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);

            //save detials

            //save Inventory
            //var enventory=new InventoryEntity
            //{
            //     global
            //}
            //Database.ValidateAndSaveEntity(new InventoryController(service), entity);
          return service.repository.AddOrUpdate(entity);
        }
    }
}
