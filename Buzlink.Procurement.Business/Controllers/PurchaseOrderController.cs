using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  PurchaseOrderController : IPurchaseOrderController
    {
        private IUnitofWork service;
        public PurchaseOrderController(IUnitofWork service) 
        {
            this.service = service;
        }
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as PurchaseOrderEntity;
            if (model.Id == "") model.Reference = GetReference();
            var res = new PurchaseOrderValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var main= service.repository.AddOrUpdate(entity);
            service.repository.Delete<PurchaseOrderDetailEntity>($"{nameof(PurchaseOrderDetailEntity.MainId)}='{model.Id}'");
            foreach (var item in model.Items)
            {
                item.Id = "";
                item.MainId = model.Id;
                service.repository.Add(item);
            }
            return main ;
        }
        public IList<PurchaseOrderEntity> FindAll()
        {
            return service.repository.FindAll<PurchaseOrderEntity>("", "");
        }
         
        public string GetReference()
        {
            return "PO";
        }

        public IList<PurchaseOrderEntity> Where(string param, string order)
        {
            return service.repository.Where<PurchaseOrderEntity>(param, "", "");
        }

        public IList<PurchaseOrderEntity> FindAllActive()
        {
            return service.repository.Where<PurchaseOrderEntity>($"{nameof(PurchaseOrderEntity.Status)}!='Cancelled'", "", "");
        }

        public IList<PurchaseOrderEntity> FindPage(string param, int skip, int take)
        {
            return service.repository.Where<PurchaseOrderEntity>(skip, take, $"{nameof(PurchaseOrderEntity.Status)}!='Cancelled'", "", "");
        }

        public PurchaseOrderEntity FindOne(string Id)
        {
            return service.repository.FindOne<PurchaseOrderEntity>(Id, "");
        }

        public IList<PurchaseOrderDetailEntity> FindDetail(string mainId)
        {
            return service.repository.Where<PurchaseOrderDetailEntity>($"{nameof(PurchaseOrderDetailEntity.MainId)}='{mainId}'", "", "");
        }
        public PurchaseOrderEntity UpdateStatus(PurchaseOrderEntity model)
        {
            return service.repository.AddOrUpdate(model);
        }

        public List<PurchaseOrderEntity> FindByStatus(string branchId, string status)
        {
            var models = service.repository.Where<PurchaseOrderEntity>($"{nameof(PurchaseOrderEntity.Status)}='{status}' and {nameof(PurchaseOrderEntity.BranchId)} like '{branchId}'", "", "");
            return models;
        }

        public List<PurchaseOrderEntity> FindForStockIn(string branchId)
        {
            return service.repository.Where<PurchaseOrderEntity>($"{nameof(PurchaseOrderEntity.IsOpen)}='True' and {nameof(PurchaseOrderEntity.BranchId)}='{branchId}'","","");

        }

        public List<PurchaseOrderDetailEntity> FindForStockInDetail(string mainId)
        {
            var data = service.repository.Datasource($"call PO_forStockIn_details('{mainId}')");
            return data.ToList<PurchaseOrderDetailEntity>(); 
        }
    }
}
