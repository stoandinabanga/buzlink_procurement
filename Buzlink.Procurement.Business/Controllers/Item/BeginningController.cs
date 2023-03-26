using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business 
{
    public class BeginningController : IBeginningController
    {
        private IUnitofWork service;
        public BeginningController(IUnitofWork service) : base()
        {
            this.service = service;
        }

        public List<BeginningEntity> FindAll()
        {
            var data = service.repository.Datasource($"call  ");
            return data.ToList<BeginningEntity>();

        }

        public List<BeginningEntity> FindByBranch(string branchId)
        {
            var data = service.repository.Datasource($"call {SCHEMA.PROCUREMENT_SCHEMA}.loadBeginning('{branchId}')");
            return data.ToList<BeginningEntity>();
        }

        List<T> IValidateAndSaveEntities.ValidateAndSaveEntities<T>(List<T> entities)
        {
            var models = entities as List<BeginningEntity>;
            foreach (var item in models)
            {
                if (string.IsNullOrWhiteSpace(item.Id) && item.Qty == 0) continue;
                service.repository.AddOrUpdate(item);
                saveInventory(item);
            }
            return entities;
        }

        private void saveInventory(BeginningEntity model)
        {
            var invItems = new InventoryDetailEntity
            {
                ItemId = model.ItemId,
                ItemCode = model.Code,
                ItemName = model.Description,
                Total = 0,
                Price = 0,
                Qty =model.Qty ,
                UoM = model.Unit,
                Converted = model.Converted,
                ConversionFactor = model.ConversionFactor,
                BaseUoM = model.BaseUoM,
                Lot = "",
                //Brand = model.Brand,
                //Model = model.Model,
                //Serial = model.Serial
            };

            var controller = new InventoryController(service);
            var InventoryModel = controller.FindByTransId(model.Id, "Beginning");
            if (InventoryModel == null) InventoryModel = new InventoryEntity();
            InventoryModel.TransDate = model.cat == DateTime.MinValue ? DateTime.Today : model.cat;
            InventoryModel.BranchId = model.branchId; 
            InventoryModel.Reference = "Beginning";
            InventoryModel.Type = "Beginning";
            InventoryModel.TransId = model.Id;
            InventoryModel.UserId = DataManager.globalInfo.user.Id;
            InventoryModel.User = DataManager.globalInfo.user.FullName;
            InventoryModel.Remarks = "";
            InventoryModel.Items = new List<InventoryDetailEntity>() { invItems};
            Transaction.ValidateAndSaveEntity(controller, InventoryModel);
        }
    }
}
