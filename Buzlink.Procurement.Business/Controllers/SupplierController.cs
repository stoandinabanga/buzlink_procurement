using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Buzlink.Procurement.Business
{
    public  class SupplierController  : IValidateAndSaveEntity
    {
        private IUnitofWork service;
        public SupplierController(IUnitofWork service) 
        {
            this.service = service;
        }
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var res = new SupplierValidator().Validate(entity as SupplierEntity);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            return service.repository.AddOrUpdate(entity);
        }

        public IList<SupplierEntity> FindAllActive()
        {
            return service.repository.Where<SupplierEntity>($"{nameof(SupplierEntity.Status)}='Active'", "", "TradeName asc");
        }
    }
}
