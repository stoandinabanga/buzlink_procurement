using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class StockAdjustmentController : IStockAdjustmentController
    {
        private string CompanyId;
        private IUnitofWork service;
        public StockAdjustmentController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as StockAdjustmentEntity;
            model.CompanyId = CompanyId;
            var res = new StockAdjustmentValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            if (model.Id == "") model.Reference = GetReference();

            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model); 
            saveInventory(model);
            return main as T;
        } 

        private void saveInventory(StockAdjustmentEntity model)
        {
            var invItems = new InventoryDetailEntity
            {
                ItemId = model.ItemId,
                ItemCode = model.ItemCode,
                ItemName = model.ItemName,
                Price = model.Price,
                Qty = model.Qty,
                UoM = model.UoM,
                Total = (decimal)model.Qty * model.Price,
                Converted = model.Converted,
                ConversionFactor = model.ConversionFactor,
                BaseUoM = model.BaseUoM
            };

            var invController = new InventoryController(service);
            var InventoryModel =  invController.FindByTransId(model.Id, "Adjusment");
            if (InventoryModel == null) InventoryModel = new InventoryEntity();
            InventoryModel.TransDate = model.TransDate;
            InventoryModel.  BranchId =  model.BranchId;
            InventoryModel.  Type = "Adjusment";
            InventoryModel.  TransId = model.Id;
            InventoryModel.  Reference = model.Reference;
            InventoryModel.  UserId = model.UserId;
            InventoryModel.  User = model.User;
            InventoryModel.  Remarks = "";
            InventoryModel.Items = new List<InventoryDetailEntity>() { invItems };
            Transaction.ValidateAndSaveEntity(invController, InventoryModel);
        }

        public  List<StockAdjustmentEntity> FindPage(int page,int take,string branchId="%")
        {
              return service.repository.Where<StockAdjustmentEntity>(page,take, $"{nameof(StockAdjustmentEntity.BranchId)} like '{branchId}'","", "cat desc");
        }
        public string GetReference()
        {
            var schema = service.repository.GetSchema(new StockAdjustmentEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(StockAdjustmentEntity.Reference)})+1 FROM {schema} WHERE {nameof(StockAdjustmentEntity.CompanyId)}='{CompanyId}' and YEAR(TransDate)=YEAR(NOW());");

            var date = service.repository.GetServerDate();
                return $"ADJ{date.ToString("yy")}{date.ToString("MM")}{counter.ToString().PadLeft(6, '0')}";
        } 
    }
}
