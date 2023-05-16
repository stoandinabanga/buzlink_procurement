using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  StockTransferController : IStockTransferController
    {

        private string CompanyId;
        private IUnitofWork service;
        public StockTransferController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as StockTransferEntity;
            model.CompanyId = CompanyId;
            var res = new StockTransferValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            if (model.Id == "") model.Reference = GetReference();
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model);

            service.repository.Delete<StockTransferDetailEntity>($"{nameof(StockTransferDetailEntity.MainId)}='{model.Id}'");
            //SAVE DETAILS
            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
                item.sorting = counter; 
                service.repository.Add(item);
                counter += 1;
            }

            SaveInventory(model,"For Approval");
            return main as T;

        }

        private void SaveInventory (StockTransferEntity model,string status)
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
            InventoryModel.BranchId = model.FromBranchId;
            InventoryModel.Type = "Transfer";
            InventoryModel.TransId = model.Id;
            InventoryModel.Reference = model.Reference;
            InventoryModel.UserId = model.UserId;
            InventoryModel.User = model.User;
            InventoryModel.Remarks = "";
            InventoryModel.Items = invItems;
            Transaction.ValidateAndSaveEntity(invController, InventoryModel);

        }

        public IList<StockTransferEntity> FindAll()
        {
            return service.repository.Where<StockTransferEntity>($"{nameof(StockTransferEntity.CompanyId)}='{CompanyId}'", "", "cat desc");
 
        }
        public string GetReference()
        {
            var schema = service.repository.GetSchema(new StockTransferEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(StockTransferEntity.Reference)})+1 FROM {schema} WHERE {nameof(StockTransferEntity.CompanyId)}='{CompanyId}' and YEAR(TransDate)=YEAR(NOW());");

            var date = service.repository.GetServerDate();
            return $"STO{date.ToString("yy")}{date.ToString("MM")}{counter.ToString().PadLeft(6, '0')}";
        }
        public IList<StockTransferEntity> Where(string param, string order)
        {
            return service.repository.Where<StockTransferEntity>(param, "", "");
        }
        public IList<StockTransferEntity> FindAllActive()
        {
            return service.repository.Where<StockTransferEntity>($"{nameof(StockTransferEntity.Status)}!='Cancelled'", "", "");
        }
        public IList<StockTransferEntity> FindPage(string param, int skip, int take)
        {
            return service.repository.Where<StockTransferEntity>(skip, take, $"{nameof(StockTransferEntity.Status)}!='Cancelled'", "", "");
        }
        public StockTransferEntity FindOne(string Id)
        {
            return service.repository.FindOne<StockTransferEntity>(Id, "");
        }
        public IList<StockTransferDetailEntity> FindDetail(string mainId)
        {
            return service.repository.Where<StockTransferDetailEntity>($"{nameof(PurchaseOrderDetailEntity.MainId)}='{mainId}'", "", "");
        }
        public StockTransferEntity UpdateStatus(StockTransferEntity model)
        {
            return service.repository.Update(model);
        }
        public  List<StockTransferEntity> FindByStatus(string branchId, string status)
        {
            var models = service.repository.Where<StockTransferEntity>($"{nameof(StockTransferEntity.Status)}='{status}' and {nameof(StockTransferEntity.FromBranchId)} like '{branchId}'", "", "");
            return models;
        }
         
        public List<StockTransferEntity> FindForStockIn(string branchId)
        {
            return service.repository.Where<StockTransferEntity>($"{nameof(StockTransferEntity.IsOpen)}='True' and {nameof(StockTransferEntity.FromBranchId)}='{branchId}'", "", "");
        }

        public List<StockTransferDetailEntity> FindForStockInDetail(string mainId)
        {
            var data = service.repository.Datasource($"call {SCHEMA.PROCUREMENT_SCHEMA}.Transfer_forStockIn_details('{mainId}')");
            return data.ToList<StockTransferDetailEntity>();
        }

        public void Cancel(StockTransferEntity model)
        {
            model.Status = "Cancelled";
            service.repository.Update(model);
            SaveInventory(model, "Cancelled");
        }
        public void Declined(StockTransferEntity model)
        {
            model.Status = "Declined";
            service.repository.Update(model);
            SaveInventory(model, "Cancelled");
        }
        public void Lock(StockTransferEntity model)
        {
            model.Status = "Locked";
            service.repository.Update(model);
            SaveInventory(model, "Active");
        }
        public void Approve(StockTransferEntity model)
        {
            model.Status = "Approved";
            service.repository.Update(model);
            SaveInventory(model, "Active");
        }
    }
}
