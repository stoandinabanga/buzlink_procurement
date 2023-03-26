using Buzlink.Common.Domain;
using Buzlink.InfrastructureJDAO;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class ItemMasterController  : IItemMasterController
    {
        private IUnitofWork service;
        public ItemMasterController(IUnitofWork service) :base()
        {
            this.service = service;
        }
        public IList<ItemMasterEntity> FindAll( )
        {
            return service.repository.FindAll<ItemMasterEntity>("", $"{nameof(ItemMasterEntity.Type)},{nameof(ItemMasterEntity.Code)},{nameof(ItemMasterEntity.Description)}");
        }
        public IList<ItemMasterEntity> FindAllActive()
        {
            return service.repository.Where<ItemMasterEntity>($"{nameof(ItemMasterEntity.Status)}='Active'", "", $"{nameof(ItemMasterEntity.Type)},{nameof(ItemMasterEntity.Code)},{nameof(ItemMasterEntity.Description)}");
        }

        public void FindDetail(ItemMasterEntity model )
        {
            model.Packings = new BindingList<PackingEntity>(service.repository.Where<PackingEntity>($"{nameof(PackingEntity.ItemId)}='{model.Id}'", "", ""));
            model.Beginning = new BindingList<BeginningEntity>(service.repository.Where<BeginningEntity>($"{nameof(BeginningEntity.ItemId)}='{model.Id}'", "", ""));
        }

        public ItemMasterEntity FindOne(string Id)
        {
            return service.repository.FindOne<ItemMasterEntity>(Id, "");
        }
        public IList<ItemMasterEntity> FindPage(string param, int skip, int take)
        {
            return FindAll();
        }

        public IList<ItemMasterEntity> Where(string param, string order)
        {
            return service.repository.Where<ItemMasterEntity>(param, "", order);
        }

       public string getCode()
        {
            var table = service.repository.GetSchema(new ItemMasterEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(ItemMasterEntity.Code)})+1 FROM {table}");
            return $"{counter.ToString().PadLeft(6, '0')}";
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as ItemMasterEntity; 
            if (model.Id == "" && string.IsNullOrWhiteSpace(model.Code)) 
                model.Code = getCode();

            var res = new ItemMasterValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var findName = FindByName(model.Description);
            if (findName != null && model.Id != findName.Id) throw new System.Exception($"{nameof(ItemMasterEntity.Description)} is already exist.", null);
            var findCode  = FindByCode(model.Code);
            if (findCode != null && model.Id != findCode.Id) throw new System.Exception($"{nameof(ItemMasterEntity.Code)} is already exist.", null);
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model);
            service.repository.Delete<BeginningEntity>($"{nameof(BeginningEntity.ItemId)}='{model.Id}'");
           
            if (model.Packings.Count == 0)
            {
                model.Packings = new BindingList<PackingEntity>();
                model.Packings.Add(new PackingEntity { isBase = true, Qty = 1, UoM = model.UoM });
            }

            foreach (var packing in model.Packings)
            {
                packing.ItemId = model.Id;
                service.repository.AddOrUpdate(packing);
            }

            foreach (var packing in model.Beginning)
            {
                packing.ItemId = model.Id;
                service.repository.Add(packing);
            }

            saveInventory(model );
            return main as T;
        }

        private void saveInventory(ItemMasterEntity model )
        { 
            var invItems = model.Beginning.Select(x => new InventoryDetailEntity
            {
                ItemId = model.Id,
                ItemCode = model.Code,
                ItemName = model.Description,
                Price = 0,
                Qty = x.Qty,
                UoM = x.Unit,
                Total = 0,
                Converted = x.Converted,
                ConversionFactor = x.ConversionFactor,
                BaseUoM = x.BaseUoM,
                Lot = "",
                Brand =model.Brand,
                Model = model.Model,
                Serial = model.Serial
            }).ToList();

            var controller = new InventoryController(service);
            var InventoryModel = controller.FindByTransId(model.Id, "Beginning");
            if (InventoryModel == null) InventoryModel = new InventoryEntity();
            InventoryModel.TransDate = model.cat;
            InventoryModel.BranchId =  DataManager.globalInfo.user.Branch.BranchId;
            InventoryModel.Type = "Beginning";
            InventoryModel.TransId = model.Id;
            InventoryModel.Reference = "";
            InventoryModel.UserId = model.UserId;
            InventoryModel.User = model.User;
            InventoryModel.Remarks = "";
            InventoryModel.Items = invItems;
            Transaction.ValidateAndSaveEntity(controller, InventoryModel);

        }

        private ItemMasterEntity FindByName(string name)
        {
            return service.repository.Where<ItemMasterEntity>($"{nameof(ItemMasterEntity.Description)}='{name.Trim().RSQ()}'", "", "").FirstOrDefault();
        }
        private ItemMasterEntity FindByCode(string code)
        {
            return service.repository.Where<ItemMasterEntity>($"{nameof(ItemMasterEntity.Code)}='{code.Trim().RSQ()}'", "", "").FirstOrDefault();
        }
    }
}
