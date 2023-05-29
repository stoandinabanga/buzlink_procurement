using Buzlink.Common.Domain;
using Buzlink.Extensions;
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
        private string CompanyId;
        private IUnitofWork service;
        public SupplierController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }

        public string getCode()
        {
            var schema = service.repository.GetSchema(new SupplierEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(SupplierEntity.Code)})+1 FROM {schema} WHERE {nameof(SupplierEntity.CompanyId)}='{CompanyId}'");
            return $"S{counter.ToString().PadLeft(6, '0')}";
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as SupplierEntity;
            model.CompanyId = CompanyId;
            if (model.Id == "" && string.IsNullOrWhiteSpace(model.Code)) model.Code = getCode();
            var res = new SupplierValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);

            var findName  = FindByName(model.TradeName);
            if (findName != null && model.Id != findName.Id) throw new System.Exception($"{nameof(SupplierEntity.TradeName)} is already exist.", null);
            var findCode  = FindByCode(model.TradeName);
            if (findCode != null && model.Id != findCode.Id) throw new System.Exception($"{nameof(SupplierEntity.Code)}  is already exist.", null);
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model);
            return  main as T; 
        }
        private SupplierEntity FindByName(string TradeName)
        {
            return service.repository.Where<SupplierEntity>($"{nameof(SupplierEntity.TradeName)}='{TradeName.Trim().RSQ()}'","","").FirstOrDefault();
        }
        private SupplierEntity FindByCode(string code )
        {
            return service.repository.Where<SupplierEntity>($"{nameof(SupplierEntity.Code)}='{code.Trim().RSQ()}'", "", "").FirstOrDefault();
        }

        //public IList<SupplierEntity> Where(string param, string order)
        //{
        //    return service.repository.Where<SupplierEntity>(param, "", order);
        //} 

        //public IList<SupplierEntity> FindAll()
        //{
        //    return service.repository.Where<SupplierEntity>($"{nameof(SupplierEntity.CompanyId)}='{CompanyId}'", "", $"{nameof(SupplierEntity.TradeName)} asc");
        //} 

        public SupplierEntity FindOne(string Id)
        {
            return service.repository.FindOne<SupplierEntity>(Id, "");
        }

        public IList<SupplierEntity> FindAllActive()
        {
            return service.repository.Where<SupplierEntity>($"{nameof(SupplierEntity.Status)}='Active'","", $"{nameof(SupplierEntity.TradeName)} asc");
        }

        public SupplierEntity UpdateStatus(SupplierEntity model)
        {
            return service.repository.Update(model);
        }
        public IList<SupplierEntity> FindPage(string param, int page, int take, string order)
        {
            return service.repository.Where<SupplierEntity>( page, take, param,"",order);
        }
    }
}
