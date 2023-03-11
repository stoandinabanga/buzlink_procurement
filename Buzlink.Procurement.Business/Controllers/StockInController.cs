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

        public StockInEntity UpdateStatus(StockInEntity model)
        {
            return service.repository.AddOrUpdate(model);
            //TODO Save Inventory
            //If not Auto Approve in Stockin
        }


        public IList<StockInDetailEntity> FindDetails(string mainId)
        {
            return service.repository.Where<StockInDetailEntity>($"{nameof(StockInDetailEntity.MainId)}='{mainId}'","","");
        }

        public IList<StockInEntity> FindAll( )
        {
            return service.repository.FindAll<StockInEntity>("", "");
        }

        public IList<StockInEntity> FindPage(string param, int skip, int take)
        {
            return service.repository.Where<StockInEntity>(skip, take, param, "", "");
        }

        public string getReference()
        {
            return "ST";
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
