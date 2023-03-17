using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Buzlink.Procurement.Business
{
    public  class SupplierController  : ISupplierController
    {
        private IUnitofWork service;
        public SupplierController(IUnitofWork service) 
        {
            this.service = service;
        }
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as SupplierEntity;
            var res = new SupplierValidator().Validate(model); 
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);

            var foundSupplier = this.FindByTradeName(model.TradeName);
            if(foundSupplier!=null && model.Id!= foundSupplier.Id) throw new System.Exception("Supplier is already exist.", null);
            return service.repository.AddOrUpdate(entity);
        }
        private SupplierEntity FindByTradeName(string TradeName)
        {
            return service.repository.Where<SupplierEntity>($"{nameof(SupplierEntity.TradeName)}='{TradeName.Trim().RSQ()}'","","").FirstOrDefault();
        }
    
        public IList<SupplierEntity> Where(string param, string order)
        {
            return service.repository.Where<SupplierEntity>(param, "", order);
        }

        public IList<SupplierEntity> FindAll()
        {
            return service.repository.FindAll<SupplierEntity>("", "TradeName asc");
        }

        public IList<SupplierEntity> FindPage(string param, int skip, int take)
        {
            return FindAll();
        }

        public SupplierEntity FindOne(string Id)
        {
            return service.repository.FindOne<SupplierEntity>(Id, "");
        }

        public IList<SupplierEntity> FindAllActive()
        {
            return service.repository.Where<SupplierEntity>($"{nameof(SupplierEntity.Status)}='Active'","", "TradeName asc");
        }

        public SupplierEntity UpdateStatus(SupplierEntity model)
        {
            return service.repository.AddOrUpdate(model);
        }
    }
}
