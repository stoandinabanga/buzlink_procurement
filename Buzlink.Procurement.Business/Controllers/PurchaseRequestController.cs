using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  PurchaseRequestController :  IValidateAndSaveEntity
    {
        private IUnitofWork service;
        public PurchaseRequestController(IUnitofWork service) 
        {
            this.service = service;
        }

        public IList<PurchaseRequestEntity> FindAll()
        {
            return service.repository.FindAll<PurchaseRequestEntity>("", "");
        }

        public void LoadItems(PurchaseRequestEntity model )
        {
            try
            {
                if (model == null) return;
                model.Items = this.service.repository.Where<PurchaseRequestDetailEntity>($"PRId='{model.Id}'", "", "");
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// For Canvass Browse
        /// </summary>
        /// <param name="branchId"></param>
        /// <returns></returns>
        public List<PurchaseRequestEntity> BrowseApprovedPR(string branchId)
        {
           var models= service.repository.Where<PurchaseRequestEntity>($"Closed='False' and  status='Approved' and branchId like '{branchId}'", "", "");
           return models;
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as PurchaseRequestEntity;
            var res = new PurchaseRequestValidator().Validate(entity as PurchaseRequestEntity);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var main= service.repository.AddOrUpdate(entity);
            service.repository.Delete<PurchaseRequestDetailEntity>($"PRId='{model.Id}'");
            foreach (var item in model.Items)
            {
                item.Id = "";
                item.PRId = model.Id;
                service.repository.Add(item);
            }
            return main as T; 
        }
    }
}
