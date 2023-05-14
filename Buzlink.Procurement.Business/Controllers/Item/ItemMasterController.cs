using Buzlink.Common.Domain;
using Buzlink.Extensions;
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
        private string CompanyId;
        private IUnitofWork service;
        public ItemMasterController(IUnitofWork service) : base()
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }

        public IList<ItemMasterEntity> FindAll()
        {
            return service.repository.Where<ItemMasterEntity>($"{nameof(ItemMasterEntity.CompanyId)}='{CompanyId}'","", $"{nameof(ItemMasterEntity.Type)},{nameof(ItemMasterEntity.Code)},{nameof(ItemMasterEntity.Description)}");
        }

        public IList<ItemMasterEntity> FindAllActive()
        {
            return service.repository.Where<ItemMasterEntity>($"{nameof(ItemMasterEntity.Status)}='Active'", "", $"{nameof(ItemMasterEntity.Type)},{nameof(ItemMasterEntity.Code)},{nameof(ItemMasterEntity.Description)}");
        }

        public void FindDetail(ItemMasterEntity model )
        {
            if (model == null) return;
            FindPacking(model);
            FindComponents(model);
        }

        public void UpdateStatus(ItemMasterEntity model)
        { 
            if (model == null) return;
            service.repository.Update(model);
        }

        public void FindPacking(ItemMasterEntity model)
        {
            if (model == null) return;
            model.Packings = new BindingList<PackingEntity>(service.repository.Where<PackingEntity>($"{nameof(PackingEntity.ItemId)}='{model.Id}'", "", ""));
        }
        public void FindComponents(ItemMasterEntity model)
        {
            if (model == null) return;
            model.Components = new BindingList<ItemMasterComponentEntity>(service.repository.Where<ItemMasterComponentEntity>($"{nameof(ItemMasterComponentEntity.MainItemId)}='{model.Id}'", "", ""));
        }

        public  List<ItemMasterComponentEntity> GetComponents(string ItemId)
        {
             return new List<ItemMasterComponentEntity>(service.repository.Where<ItemMasterComponentEntity>($"{nameof(ItemMasterComponentEntity.MainItemId)}='{ItemId}'", "", ""));
        }

        public ItemMasterEntity FindOne(string Id)
        {
            return service.repository.FindOne<ItemMasterEntity>(Id, "");
        }
        public IList<ItemMasterEntity> FindPage(string param, int page , int take )
        {
            try
            {
                if (string.IsNullOrWhiteSpace(param))
                    return service.repository.Where<ItemMasterEntity>(page, take, $"{nameof(ItemMasterEntity.CompanyId)}='{CompanyId}'", "", $"{nameof(ItemMasterEntity.Description)} ASC");
                else
                    return service.repository.Where<ItemMasterEntity>(page, take, param, "", $"{nameof(ItemMasterEntity.Description)} ASC");

            }
            catch (Exception ex)
            {
                return new List<ItemMasterEntity>();   
            }
        }

        public IList<ItemMasterEntity> Where(string param, string order)
        {
            return service.repository.Where<ItemMasterEntity>(param, "", order);
        }
      
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var packingController = new PackingController(service);
            var model = entity as ItemMasterEntity;
            model.CompanyId = CompanyId;
            if ( string.IsNullOrWhiteSpace(model.Id)  &&  string.IsNullOrWhiteSpace(model.Code))
            {
                model.Code = packingController.getCode();
            }

            var res = new ItemMasterValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var findName = FindByName(model.Description);
            if (findName != null && model.Id != findName.Id) throw new System.Exception($"{nameof(ItemMasterEntity.Description)} is already exist.", null);
            var dbpackings   = packingController.FindUnitCode(model.Code);
            foreach (var findCode in dbpackings)
            {
                if (model.Id != findCode.ItemId) throw new System.Exception($"{nameof(PackingEntity.UnitCode)} is already exist.", null);
                else if (model.UoM!=findCode.UoM)//same item but not same Unit
                    throw new System.Exception($"{nameof(PackingEntity.UnitCode)} is already exist.", null);
            }

            //remove
            service.repository.Delete<ItemMasterComponentEntity>($"{nameof(ItemMasterComponentEntity.MainItemId)}='{model.Id}'");
            foreach (var item in model.Components)
            {
                item.MainItemId = model.Id;
                service.repository.Add(item);
            }

            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model);
            if (model.Packings.Count == 0)
            {
                model.Packings = new BindingList<PackingEntity>();
                model.Packings.Add(new PackingEntity { CompanyId=CompanyId, UnitCode=model.Code,UnitDescription=model.ShortName, isBase = true, Qty = 1, UoM = model.UoM });
            }
            else
            {
                var baseUnit = model.Packings.FirstOrDefault(x => x.isBase);
                if (baseUnit != null)
                {
                    baseUnit.CompanyId = CompanyId;
                    baseUnit.UnitCode = model.Code;
                    baseUnit.UnitDescription = model.ShortName;
                    baseUnit.UoM = model.UoM;
                    //basePacking.Qty = 1;
                }
            }
            foreach (var packing in model.Packings)
            {
                packing.ItemId = model.Id; 
                packing.CompanyId = model.CompanyId; 
                service.repository.AddOrUpdate(packing);
            }
            return main as T;
        } 
        private ItemMasterEntity FindByName(string name)
        {
            return service.repository.Where<ItemMasterEntity>($"{nameof(ItemMasterEntity.Description)}='{name.Trim().RSQ()}' and {nameof(ItemMasterEntity.CompanyId)}='{CompanyId}'", "", "").FirstOrDefault();
        }

    }
}
