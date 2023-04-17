using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  StockInController   : IStockInController
    {
        private string CompanyId;
        private IUnitofWork service;
        public StockInController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as StockInEntity;
            model.CompanyId = CompanyId;
            var res = new StockInValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);

            if (model.Id == "") model.Reference = GetReference();
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model); 
             
            service.repository.Delete<StockInDetailEntity>($"{nameof(StockInDetailEntity.MainId)}='{model.Id}'");
            //SAVE DETAILS
            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
                item.sorting = counter;
                service.repository.Add(item);
                counter += 1;
            }
            saveInventory(model);
            return main as T;

        } 

        private void saveInventory(StockInEntity model)
        {
            var invItems = model.Items.Select(x => new InventoryDetailEntity
            {
                ItemId = x.ItemId,
                ItemCode = x.ItemCode,
                ItemName = x.ItemName,
                Price = x.Price,
                Qty = x.ReceivedQty,
                UoM = x.ReceivedUoM,
                Total = (decimal)x.ReceivedQty * x.Price,
                Converted = x.Converted,
                ConversionFactor = x.ConversionFactor,
                BaseUoM = x.BaseUoM,
                Lot=x.Lot,
                Brand=x.Brand,
                Model=x.Model,
                Serial=x.Serial
            }).ToList();

            var invController = new InventoryController(service);
            var InventoryModel =  invController.FindByTransId(model.Id, "StockIn");
            if (InventoryModel == null) InventoryModel = new InventoryEntity();
            InventoryModel.TransDate = model.TransDate;
            InventoryModel.  BranchId =  model.BranchId;
            InventoryModel.  Type = "StockIn";
            InventoryModel.  TransId = model.Id;
            InventoryModel.  Reference = model.Reference;
            InventoryModel.  UserId = model.UserId;
            InventoryModel.  User = model.User;
            InventoryModel.  Remarks = "";
            InventoryModel.Items = invItems;
            Transaction.ValidateAndSaveEntity(invController, InventoryModel);

        }

        public IList<StockInEntity> FindAll()
        {
            return service.repository.Where<StockInEntity>($"{nameof(StockInEntity.CompanyId)}='{CompanyId}'", "", "cat desc");
        }
        public string GetReference()
        {
            var schema = service.repository.GetSchema(new StockInEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(StockInEntity.Reference)})+1 FROM {schema} WHERE {nameof(StockInEntity.CompanyId)}='{CompanyId}' and YEAR(TransDate)=YEAR(NOW());");


            var date = service.repository.GetServerDate();
            return $"STI{date.ToString("yy")}{date.ToString("MM")}{counter.ToString().PadLeft(6, '0')}";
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
            return service.repository.Where<StockInDetailEntity>($"{nameof(PurchaseOrderDetailEntity.MainId)}='{mainId}'", "", nameof(PurchaseOrderDetailEntity.sorting));
        }
        public StockInEntity UpdateStatus(StockInEntity model)
        {
            return service.repository.Update(model);
        }
        public IList<StockInEntity> FindByStatus(string branchId, string status)
        {
            var models = service.repository.Where<StockInEntity>($"{nameof(StockInEntity.Status)}='{status}' and {nameof(StockInEntity.BranchId)} like '{branchId}'", "", "");
            return models;
        }

    }
}
