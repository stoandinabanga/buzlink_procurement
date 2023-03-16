using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  MaterialRequestController : IMaterialRequestController
    {
        private IUnitofWork service;
        public MaterialRequestController(IUnitofWork service) 
        {
            this.service = service;
        }
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as MaterialRequestEntity;
            if (model.Id == "") model.Reference = GetReference();
            var res = new MaterialRequestValidator().Validate(entity as MaterialRequestEntity);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var main = service.repository.AddOrUpdate(entity);
            service.repository.Delete<MaterialRequestDetailEntity>($"{nameof(MaterialRequestDetailEntity.MainId)}='{model.Id}'");
            foreach (var item in model.Items)
            {
                item.Id = "";
                item.MainId = model.Id;
                service.repository.Add(item);
            }
            return main  ;
        }

        public IList<MaterialRequestEntity> FindAll()
        {
            return service.repository.FindAll<MaterialRequestEntity>("", "");
        }
 
        /// <summary>
        /// For Canvass Browse
        /// </summary>
        /// <param name="branchId"></param>
        /// <returns></returns>
        public List<MaterialRequestEntity> BrowseApprovedPR(string branchId)
        {
           var models= service.repository.Where<MaterialRequestEntity>($"Closed='False' and  status='Approved' and branchId like '{branchId}'", "", "");
           return models;
        }

        public string GetReference()
        {
            return "REF";
        }

        public IList<MaterialRequestEntity> Where(string param, string order)
        {
            return service.repository.Where<MaterialRequestEntity>(param, "", "");
        }

        public IList<MaterialRequestEntity> FindAllActive()
        {
            return service.repository.Where<MaterialRequestEntity>($"{nameof(MaterialRequestEntity.Status)}!='Cancelled'", "", "");
        }

        public IList<MaterialRequestEntity> FindPage(string param, int skip, int take)
        {
            return service.repository.Where<MaterialRequestEntity>(skip,take, $"{nameof(MaterialRequestEntity.Status)}!='Cancelled'","","");
        }

        public MaterialRequestEntity FindOne(string Id)
        {
            return service.repository.FindOne<MaterialRequestEntity>(Id, "");
        }

        public IList<MaterialRequestDetailEntity> FindDetail(string mainId)
        {
            return  service.repository.Where<MaterialRequestDetailEntity>($"{nameof(MaterialRequestDetailEntity.MainId)}='{mainId}'", "", "");
        }
        public MaterialRequestEntity UpdateStatus(MaterialRequestEntity model)
        {
           return service.repository.AddOrUpdate(model);
        }

        public  List<MaterialRequestEntity> FindByStatus(string branchId, string status)
        {
            return service.repository.Where<MaterialRequestEntity>($"{nameof(MaterialRequestEntity.BranchId)}='{branchId}' and {nameof(MaterialRequestEntity.Status)}='{status}'", "", "");
        }

        public List<MaterialRequestEntity> FindForPRORStockOut(string branchId)
        {
            return service.repository.Where<MaterialRequestEntity>($"{nameof(MaterialRequestEntity.BranchId)}='{branchId}' and {nameof(MaterialRequestEntity.IsOpen)}='True' and status!='Cancelled'", "", "");
        }

        public List<MaterialRequestDetailEntity> FindForPRORStockOutDetail(string mainId)
        {
            var data = service.repository.Datasource($"call {SCHEMA.PROCUREMENT_SCHEMA}.MRFforPROrStockOutDetail('{mainId}')");
            return data.ToList<MaterialRequestDetailEntity>();
        }
    }
}
