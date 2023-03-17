using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  CanvassController   : ICanvassController
    {
        private IUnitofWork service;
        public CanvassController(IUnitofWork service)  
        {
            this.service = service;
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as CanvassEntity;
            var res = new CanvassValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var main=service.repository.AddOrUpdate(entity);
            service.repository.Delete<CanvassDetailEntity>($"{nameof(CanvassDetailEntity.CanvassId)}='{model.Id}'");
            foreach (var item in model.Items)
            {
                item.CanvassId = model.Id;
                service.repository.Add(item);
            }

            if (!string.IsNullOrWhiteSpace(model.PRId))
            {
                var prController = new PurchaseRequestController(service);
                var pr=prController.FindOne(model.PRId);
                if (pr != null && pr.IsOpen==true)
                {
                    pr.IsOpen = false;
                    Transaction.ValidateAndSaveEntity(prController, pr);
                }
            }
            return main;
        }

        public IList<CanvassEntity> FindAll()
        {
            return service.repository.FindAll<CanvassEntity>("", "");
        }
        public string GetReference()
        {
            return "CN";
        }

        public IList<CanvassEntity> FindByStatus(string branchId, string status)
        {
            return service.repository.Where<CanvassEntity>($"{nameof(CanvassEntity.Status)}='{status}'", "","");
        }

        public IList<CanvassEntity> Where(string param, string order)
        {
            return service.repository.Where<CanvassEntity>(param, "",order);
        }

        public IList<CanvassEntity> FindAllActive()
        {
            return FindAll();
        }

        public IList<CanvassEntity> FindPage(string param, int skip, int take)
        {
            return FindAll();   
        }

        public CanvassEntity FindOne(string Id)
        {
            return service.repository.FindOne<CanvassEntity>(Id, "");
        }
         
        public CanvassEntity UpdateStatus(CanvassEntity model)
        {
            return service.repository.AddOrUpdate(model);
        }

        public CanvassEntity FindDetails(CanvassEntity model)
        {
            if (model == null) return null;
            model.Items =  service.repository.Where<CanvassDetailEntity>($"{nameof(CanvassDetailEntity.CanvassId)}='{model.Id}'", "", "");
            model.Awarded = model.Items;
            return model;
        }

        public List<CanvassForPOMainModel> FindCanvassForPOMain(string branchId)
        {
            var data = service.repository.Datasource($"CALL {SCHEMA.PROCUREMENT_SCHEMA}.BrowseCanvassForPO('{branchId}')");
            return data.ToList<CanvassForPOMainModel>();
        }

        public List<CanvassForPODetailModel> FindCanvassDetailForCanvass(string mainId, string supplierId)
        {
            var data = service.repository.Datasource($"CALL {SCHEMA.PROCUREMENT_SCHEMA}.BrowseCanvassForPODetail('{mainId}','{supplierId}')");
            return data.ToList<CanvassForPODetailModel>();
        }
    }
}
