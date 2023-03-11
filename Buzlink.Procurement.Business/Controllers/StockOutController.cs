using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  StockOutController   : IValidateAndSaveEntity
    {
        private IUnitofWork service;
      
        public StockOutController(IUnitofWork service)  
        {
            this.service = service;
        }

        public IList<StockOutDetailEntity> FindDetails(string mainId)
        {
            return service.repository.Where<StockOutDetailEntity>($"{nameof(StockInDetailEntity.MainId)}='{mainId}'", "", "");
        }
        public IList<StockOutEntity> FindAll()
        {
            return service.repository.FindAll<StockOutEntity>("", "");
        }

        public StockOutEntity UpdateStatus(StockOutEntity model)
        {
            return service.repository.AddOrUpdate(model);
            //TODO Save Inventory
            //If not Auto Approve in Stockin
        }

        public string getReference()
        {
            return "SO";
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

    }
}
