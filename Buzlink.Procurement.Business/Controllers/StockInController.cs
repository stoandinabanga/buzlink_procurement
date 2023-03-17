using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  StockInController   : IStockInController
    {
        private IUnitofWork service;
        public StockInController(IUnitofWork service)  
        {
            this.service = service;
        } 
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as StockInEntity;
            var res = new StockInValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var main= service.repository.AddOrUpdate(model);

            service.repository.Delete<StockInDetailEntity>($"{nameof(StockInDetailEntity.MainId)}='{model.Id}'");
            //SAVE DETAILS
            foreach (var item in model.Items)
            {
                if (item.ReceivedQty == 0) continue;
                item.MainId = main.Id;
                service.repository.AddOrUpdate(item);
            }

            //TODO SAVE INVENTORY
            //Database.ValidateAndSaveEntity(new InventoryController(service), new InventoryEntity
            //{
            //    ItemId = item.ItemId,
            //})
            return main as T;
        }

        public IList<StockInEntity> FindAll()
        {
            return service.repository.FindAll<StockInEntity>("", "");
        }
        public string GetReference()
        {
            return "REF";
        }
        public IList<StockInEntity> Where(string param, string order)
        {
            return service.repository.Where<StockInEntity>(param, "", "");
        }
        public IList<StockInEntity> FindAllActive()
        {
            return service.repository.Where<StockInEntity>($"{nameof(StockInEntity.Status)}!='Cancelled'", "", "");
        }
        public IList<StockInEntity> FindPage(string param, int skip, int take)
        {
            return service.repository.Where<StockInEntity>(skip, take, $"{nameof(StockInEntity.Status)}!='Cancelled'", "", "");
        }
        public StockInEntity FindOne(string Id)
        {
            return service.repository.FindOne<StockInEntity>(Id, "");
        }
        public IList<StockInDetailEntity> FindDetail(string mainId)
        {
            return service.repository.Where<StockInDetailEntity>($"{nameof(PurchaseOrderDetailEntity.MainId)}='{mainId}'", "", "");
        }
        public StockInEntity UpdateStatus(StockInEntity model)
        {
            return service.repository.AddOrUpdate(model);
        }
        public IList<StockInEntity> FindByStatus(string branchId, string status)
        {
            var models = service.repository.Where<StockInEntity>($"{nameof(StockInEntity.Status)}='{status}' and {nameof(StockInEntity.BranchId)} like '{branchId}'", "", "");
            return models;
        }
    }
}
