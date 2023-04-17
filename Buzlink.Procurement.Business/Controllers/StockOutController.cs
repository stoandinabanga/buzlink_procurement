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
        private string CompanyId;
        private IUnitofWork service;
        public StockOutController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as StockOutEntity;
            model.CompanyId = CompanyId;
            var res = new StockOutValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            if (model.Id == "") model.Reference = GetReference();
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model);

            service.repository.Delete<StockOutDetailEntity>($"{nameof(StockOutDetailEntity.MainId)}='{model.Id}'");
            //SAVE DETAILS
            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
                item.sorting = counter; 
                service.repository.Add(item);
                counter += 1;
            }

            SaveInventory(model);
            return main as T;

        }

        private void SaveInventory (StockOutEntity model)
        {
            var invItems = model.Items.Select(x => new InventoryDetailEntity
            {
                ItemId = x.ItemId,
                ItemCode = x.ItemCode,
                ItemName = x.ItemName,
                Price = x.Price,
                Qty = x.Qty*-1,
                UoM = x.UoM,
                Total = (decimal)x.Qty * x.Price,
                Converted = x.Converted * -1,
                ConversionFactor = x.ConversionFactor,
                BaseUoM = x.BaseUoM,
                Lot = x.Lot,
                Brand = x.Brand,
                Model = x.Model,
                Serial = x.Serial
            }).ToList();

            var invController = new InventoryController(service);
            var InventoryModel = invController.FindByTransId(model.Id, "StockOut");
            if (InventoryModel == null) InventoryModel = new InventoryEntity();
            InventoryModel.TransDate = model.TransDate;
            InventoryModel.BranchId = model.BranchId;
            InventoryModel.Type = "StockOut";
            InventoryModel.TransId = model.Id;
            InventoryModel.Reference = model.Reference;
            InventoryModel.UserId = model.UserId;
            InventoryModel.User = model.User;
            InventoryModel.Remarks = "";
            InventoryModel.Items = invItems;
            Transaction.ValidateAndSaveEntity(invController, InventoryModel);
        }

        public IList<StockOutEntity> FindAll()
        {
            return service.repository.Where<StockOutEntity>($"{nameof(StockOutEntity.CompanyId)}='{CompanyId}'", "", "cat desc");
        }
        public string GetReference()
        {
            var schema = service.repository.GetSchema(new StockOutEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(StockOutEntity.Reference)})+1 FROM {schema} WHERE {nameof(StockOutEntity.CompanyId)}='{CompanyId}' and YEAR(TransDate)=YEAR(NOW());");

            var date = service.repository.GetServerDate();
            return $"STO{date.ToString("yy")}{date.ToString("MM")}{counter.ToString().PadLeft(6, '0')}";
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
            return service.repository.Update(model);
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
            var data = service.repository.Datasource($"call {SCHEMA.PROCUREMENT_SCHEMA}.Transfer_forStockIn_details('{mainId}')");
            return data.ToList<StockOutDetailEntity>();
        }

    } 
}
