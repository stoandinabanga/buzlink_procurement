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
            
            if (model.Id == "") model.Reference = GetReference();
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id; 
            var main =service.repository.AddOrUpdate(model);

            service.repository.Delete<CanvassDetailEntity>($"{nameof(CanvassDetailEntity.MainId)}='{model.Id}'");
            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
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
                    Transaction.ValidateAndSaveEntity(prController, pr);
                }
            }
            return main as T;
        }

        public IList<CanvassEntity> FindAll()
        {
            return service.repository.FindAll<CanvassEntity>("", "");
        }
        public string GetReference()
        {
            var schema = service.repository.GetSchema(new CanvassEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(CanvassEntity.Reference)})+1 FROM {schema} WHERE YEAR(TransDate)=YEAR(NOW());");


            var date = service.repository.GetServerDate();
            return $"CNVS{date.ToString("yy")}{date.ToString("MM")}{counter.ToString().PadLeft(6, '0')}";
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
