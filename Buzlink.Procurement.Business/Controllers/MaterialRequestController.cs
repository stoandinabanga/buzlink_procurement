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
        private string CompanyId;
        private IUnitofWork service;
        public MaterialRequestController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as MaterialRequestEntity;
            model.CompanyId = CompanyId;
            var res = new MaterialRequestValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            if ( model.Items.Count==0) throw new System.Exception("Nothing to save", null);

            if (model.Id == "") model.Reference = GetReference();
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model);
            service.repository.Delete<MaterialRequestDetailEntity>($"{nameof(MaterialRequestDetailEntity.MainId)}='{model.Id}'");

            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
                item.sorting = counter;
                service.repository.Add(item);
                counter += 1;
            }
            return main   as T;
        }
        public MaterialRequestEntity UpdateStatus(MaterialRequestEntity model)
        {
            return service.repository.Update(model);
        } 
        public List<MaterialRequestEntity> BrowseApprovedPR(string branchId)
        {
           var models= service.repository.Where<MaterialRequestEntity>($"Closed='False' and  {nameof(MaterialRequestEntity.Status)}='Approved' and {nameof(MaterialRequestEntity.BranchId)} like '{branchId}'", "", "");
           return models;
        }

        public string GetReference()
        {
            var schema = service.repository.GetSchema(new MaterialRequestEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(MaterialRequestEntity.Reference)})+1 FROM {schema} WHERE {nameof(MaterialRequestEntity.CompanyId)}='{CompanyId}' and YEAR(TransDate)=YEAR(NOW());");

            var date = service.repository.GetServerDate();
            return $"MRF{date.ToString("yy")}{date.ToString("MM")}{counter.ToString().PadLeft(6, '0')}";
        } 

        public MaterialRequestEntity FindOne(string Id)
        {
            return service.repository.FindOne<MaterialRequestEntity>(Id, "");
        }

        public IList<MaterialRequestDetailEntity> FindDetail(string mainId)
        {
            return  service.repository.Where<MaterialRequestDetailEntity>($"{nameof(MaterialRequestDetailEntity.MainId)}='{mainId}'", "", $"{nameof(MaterialRequestDetailEntity.sorting)} asc");
        }

        
        public  List<MaterialRequestEntity> FindByStatus(string branchId, string status)
        {
            return service.repository.Where<MaterialRequestEntity>($"{nameof(MaterialRequestEntity.BranchId)}='{branchId}' and {nameof(MaterialRequestEntity.Status)}='{status}'", "", "");
        }

        public List<MaterialRequestEntity> FindForPRORStockOut(string branchId)
        {
            return service.repository.Where<MaterialRequestEntity>($"{nameof(MaterialRequestEntity.BranchId)}='{branchId}' and {nameof(MaterialRequestEntity.IsOpen)}='True' and status IN('Approved','Locked','Active')", "", "");
        }
        public List<MaterialRequestDetailEntity> FindForPRORStockOutDetail(string mainId)
        {
            var data = service.repository.Datasource($"call {SCHEMA.PROCUREMENT_SCHEMA}.MRFforPROrStockOutDetail('{DataManager.globalInfo.user.Branch.CompanyId}','{mainId}')");
            return data.ToList<MaterialRequestDetailEntity>();
        }
        public IList<MaterialRequestEntity> FindPage(string param, int page, int take, string order)
        {
            return service.repository.Where<MaterialRequestEntity>(page, take, param, "", order);
        }  
        public void Cancel(MaterialRequestEntity model)
        {
            model.Status = "Cancelled";
            service.repository.Update(model); 
        }
        public void Declined(MaterialRequestEntity model)
        {
            model.Status = "Declined";
            service.repository.Update(model); 
        }
        public void Lock(MaterialRequestEntity model)
        {
            model.Status = "Locked";
            service.repository.Update(model); 
        }
        public void Approve(MaterialRequestEntity model)
        {
            model.Status = "Approved";
            service.repository.Update(model); 
        }
    }
}
