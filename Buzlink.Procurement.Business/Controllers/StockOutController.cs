using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  StockOutController   : IStockOutController
    {
        private IUnitofWork service;
      
        public StockOutController(IUnitofWork service)  
        {
            this.service = service;
        } 
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {

            var model = entity as StockOutEntity;
            var res = new StockOutValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var main = service.repository.AddOrUpdate(model);
            service.repository.Delete<StockOutDetailEntity>($"{nameof(StockOutDetailEntity.MainId)}='{model.Id}'");
            //SAVE DETAILS
            foreach (var item in model.Items)
            {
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
        public IList<StockOutEntity> FindAll()
        {
            return service.repository.FindAll<StockOutEntity>("", "");
        }
        public string GetReference()
        {
            return "REF";
        }
        public IList<StockOutEntity> Where(string param, string order)
        {
            return service.repository.Where<StockOutEntity>(param, "", "");
        }
        public IList<StockOutEntity> FindAllActive()
        {
            return service.repository.Where<StockOutEntity>($"{nameof(StockOutEntity.Status)}!='Cancelled'", "", "");
        }
        public IList<StockOutEntity> FindPage(string param, int skip, int take)
        {
            return service.repository.Where<StockOutEntity>(skip, take, $"{nameof(StockOutEntity.Status)}!='Cancelled'", "", "");
        }
        public StockOutEntity FindOne(string Id)
        {
            return service.repository.FindOne<StockOutEntity>(Id, "");
        }
        public IList<StockOutDetailEntity> FindDetail(string mainId)
        {
            return service.repository.Where<StockOutDetailEntity>($"{nameof(PurchaseOrderDetailEntity.MainId)}='{mainId}'", "", "");
        }
        public StockOutEntity UpdateStatus(StockOutEntity model)
        {
            return service.repository.AddOrUpdate(model);
        }
        public  List<StockOutEntity> FindByStatus(string branchId, string status)
        {
            var models = service.repository.Where<StockOutEntity>($"{nameof(StockOutEntity.Status)}='{status}' and {nameof(StockOutEntity.BranchId)} like '{branchId}'", "", "");
            return models;
        }
         

        public List<StockOutEntity> FindForStockIn(string branchId)
        {
            return service.repository.Where<StockOutEntity>($"{nameof(StockOutEntity.IsOpen)}='True' and {nameof(StockOutEntity.BranchId)}='{branchId}'", "", "");
        }

        public List<StockOutDetailEntity> FindForStockInDetail(string mainId)
        {
            var data = service.repository.Datasource($"call Transfer_forStockIn_details('{mainId}')");
            return data.ToList<StockOutDetailEntity>();
        }

    } 
}
