using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  PurchaseRequestController : IPurchaseRequestController
    {
        private IUnitofWork service;
        public PurchaseRequestController(IUnitofWork service) 
        {
            this.service = service;
        } 
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as PurchaseRequestEntity;
            var res = new PurchaseRequestValidator().Validate(entity as PurchaseRequestEntity);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var main= service.repository.AddOrUpdate(entity);
            service.repository.Delete<PurchaseRequestDetailEntity>($"{nameof(PurchaseRequestDetailEntity.PRId)}='{model.Id}'");
            foreach (var item in model.Items)
            {
                item.Id = "";
                item.PRId = model.Id;
                service.repository.Add(item);
            }
            return main as T; 
        }
        public IList<PurchaseRequestEntity> FindAll()
        {
            return service.repository.FindAll<PurchaseRequestEntity>("", "");
        }
        public string GetReference()
        {
            return "REF";
        }
        public IList<PurchaseRequestEntity> Where(string param, string order)
        {
            return service.repository.Where<PurchaseRequestEntity>(param, "", "");
        }
        public IList<PurchaseRequestEntity> FindAllActive()
        {
            return service.repository.Where<PurchaseRequestEntity>($"{nameof(PurchaseRequestEntity.Status)}!='Cancelled'", "", "");
        }
        public IList<PurchaseRequestEntity> FindPage(string param, int skip, int take)
        {
            return service.repository.Where<PurchaseRequestEntity>(skip, take, $"{nameof(PurchaseRequestEntity.Status)}!='Cancelled'", "", "");
        }
        public PurchaseRequestEntity FindOne(string Id)
        {
            return service.repository.FindOne<PurchaseRequestEntity>(Id, "");
        }
        public IList<PurchaseRequestDetailEntity> FindDetail(string mainId)
        {
            return service.repository.Where<PurchaseRequestDetailEntity>($"{nameof(PurchaseRequestDetailEntity.PRId)}='{mainId}'", "", "");
        }
        public PurchaseRequestEntity UpdateStatus(PurchaseRequestEntity model)
        {
            return service.repository.AddOrUpdate(model);
        }
        public  List<PurchaseRequestEntity> FindByStatus(string branchId, string status)
        {
            var models = service.repository.Where<PurchaseRequestEntity>($"{nameof(PurchaseRequestEntity.Status)}='{status}' and {nameof(PurchaseRequestEntity.BranchId)} like '{branchId}'", "", "");
            return models;
        }

        public List<PurchaseRequestEntity> FindPRForCanvass(string branchId)
        {
            return service.repository.Where<PurchaseRequestEntity>($"{nameof(PurchaseRequestEntity.Status)}='Approved' and {nameof(PurchaseRequestEntity.IsOpen)}='True'", "", "");
        }

        public List<PurchaseRequestDetailEntity> FindPRForCanvassDetail(string mainId)
        {
            return FindDetail(mainId).ToList();
        }
    }
}
