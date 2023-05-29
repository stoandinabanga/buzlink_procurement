using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  StockTransferReceivingController   : IStockTransferReceivingController
    {
        private string CompanyId;
        private IUnitofWork service;
        public StockTransferReceivingController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as  StockTransferReceivingEntity;
            model.CompanyId = CompanyId;
            var res = new StockTransferReceivingValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);

            if (model.Id == "") model.Reference = GetReference();
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model); 
            service.repository.Delete<StockTransferReceivingDetailEntity>($"{nameof(StockTransferReceivingDetailEntity.MainId)}='{model.Id}'");
            //SAVE DETAILS
            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
                item.sorting = counter;
                service.repository.Add(item);
                counter += 1;
            }
            saveInventory(model, "For Approval");
            return main as T;
        } 

        private void saveInventory(StockTransferReceivingEntity model,string status)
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
            var InventoryModel =  invController.FindByTransId(model.Id, "TransferReceiving");
            if (InventoryModel == null) InventoryModel = new InventoryEntity();
            InventoryModel.TransDate = model.TransDate;
            InventoryModel.BranchId =  model.BranchId;
            InventoryModel.Type = "TransferReceiving";
            InventoryModel.Status = status;
            InventoryModel.TransId = model.Id;
            InventoryModel.Reference = model.Reference;
            InventoryModel.UserId = model.UserId;
            InventoryModel.User = model.User;
            InventoryModel.Remarks = "";
            InventoryModel.Items = invItems;
            Transaction.ValidateAndSaveEntity(invController, InventoryModel);

        }
        public string GetReference()
        {
            var schema = service.repository.GetSchema(new StockTransferReceivingEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(StockTransferReceivingEntity.Reference)})+1 FROM {schema} WHERE {nameof(StockTransferReceivingEntity.CompanyId)}='{CompanyId}' and YEAR(TransDate)=YEAR(NOW());");
            var date = service.repository.GetServerDate();
            return $"STI{date.ToString("yy")}{date.ToString("MM")}{counter.ToString().PadLeft(6, '0')}";
        }
        public  IList<StockTransferReceivingDetailEntity> FindDetail(string mainId)
        {
            return service.repository.Where<StockTransferReceivingDetailEntity>($"{nameof(StockTransferReceivingDetailEntity.MainId)}='{mainId}'", "", nameof(StockTransferReceivingDetailEntity.sorting));
        }

        public IList<StockTransferReceivingEntity> FindPage(string param, int page, int take, string order)
        {
            return service.repository.Where<StockTransferReceivingEntity>(page, take, param, "", order);
        }

        public void Cancel(StockTransferReceivingEntity model)
        {
            model.Status = "Cancelled";
            service.repository.Update(model);
            saveInventory(model, "Cancelled");
        }
        public void Lock(StockTransferReceivingEntity model)
        {
            model.Status = "Locked";
            service.repository.Update(model); 
            saveInventory(model,"Active");
        }
    }
}
