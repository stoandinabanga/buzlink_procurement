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
        private string CompanyId;
        private IUnitofWork service;
        public CanvassController(IUnitofWork service)  
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as CanvassEntity;
            model.CompanyId = CompanyId;
            var res = new CanvassValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            
            if (model.Id == "") model.Reference = GetReference();
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id; 
            var main =service.repository.AddOrUpdate(model);

            service.repository.Delete<CanvassDetailEntity>($"{nameof(CanvassDetailEntity.MainId)}='{model.Id}' and {nameof(CanvassDetailEntity.CompanyId)}='{CompanyId}'");
            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
                item.CompanyId = CompanyId;
                item.sorting = counter;
                service.repository.Add(item);
                counter += 1;
            }

            //Close PR
            if (!string.IsNullOrWhiteSpace(model.PRId))
            {
                var prController = new PurchaseRequestController(service);
                var pr=prController.FindOne(model.PRId);
                if (pr != null && pr.IsOpen==true)
                {
                    pr.IsOpen = false;
                    service.repository.Update(pr);
                }
            }
            return main as T;
        }
        
        public string GetReference()
        {
            var schema = service.repository.GetSchema(new CanvassEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(CanvassEntity.Reference)})+1 FROM {schema} WHERE {nameof(CanvassEntity.CompanyId)}='{CompanyId}' and YEAR(TransDate)=YEAR(NOW());");
            var date = service.repository.GetServerDate();
            return $"CNVS{date.ToString("yy")}{date.ToString("MM")}{counter.ToString().PadLeft(6, '0')}";
        }
 
        public CanvassEntity FindOne(string Id)
        {
            return service.repository.FindOne<CanvassEntity>(Id, "");
        }
         
        public CanvassEntity UpdateStatus(CanvassEntity model)
        {
            return service.repository.Update(model);
        }

        public CanvassEntity FindDetails(CanvassEntity model)
        {
            if (model == null) return null;
            var items = service.repository.Where<CanvassDetailEntity>($"{nameof(CanvassDetailEntity.MainId)}='{model.Id}'", "",  nameof(CanvassDetailEntity.sorting));
            model.Items = new System.ComponentModel.BindingList<CanvassDetailEntity>(items);
            model.Awarded = model.Items;
            return model;
        }

        public List<CanvassForPOMainModel> FindCanvassForPOMain(string branchId)
        {
            var data = service.repository.Datasource($"CALL {SCHEMA.PROCUREMENT_SCHEMA}.proc_browseCanvassForPO('{CompanyId}','{branchId}')");
            return data.ToList<CanvassForPOMainModel>();
        }

        public List<CanvassForPODetailModel> FindCanvassDetailForCanvass(string branchId, string mainId, string supplierId)
        {
            var data = service.repository.Datasource($"CALL {SCHEMA.PROCUREMENT_SCHEMA}.proc_browseCanvassForPODetail('{branchId}','{mainId}','{supplierId}')");
            return data.ToList<CanvassForPODetailModel>();
        }

        public IList<CanvassEntity> FindPage(string param, int page, int take, string order)
        {
            return service.repository.Where<CanvassEntity>(page, take, param, "", order);
        }
    }
}
