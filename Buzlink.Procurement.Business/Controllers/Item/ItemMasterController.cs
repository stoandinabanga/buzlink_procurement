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

      
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var packingController = new PackingController(service);
            var model = entity as ItemMasterEntity; 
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
                if (model.Id != findCode.ItemId)
                    throw new System.Exception($"{nameof(PackingEntity.UnitCode)} is already exist.", null);
                else if (model.UoM!=findCode.UoM)//same item but not same Unit
                    throw new System.Exception($"{nameof(PackingEntity.UnitCode)} is already exist.", null);

            }

            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model);
            if (model.Packings.Count == 0)
            {
                model.Packings = new BindingList<PackingEntity>();
                model.Packings.Add(new PackingEntity { UnitCode=model.Code,UnitDescription=model.ShortName, isBase = true, Qty = 1, UoM = model.UoM });
            }
            else
            {
                var basePacking = model.Packings.FirstOrDefault(x => x.isBase);
                if (basePacking != null)
                {
                    basePacking.UnitCode = model.Code;
                    basePacking.UnitDescription = model.ShortName;
                    basePacking.UoM = model.UoM;
                    //basePacking.Qty = 1;
                }
            }
            foreach (var packing in model.Packings)
            {
                packing.ItemId = model.Id; 
                service.repository.AddOrUpdate(packing);
            }
            return main as T;
        } 
        private ItemMasterEntity FindByName(string name)
        {
            return service.repository.Where<ItemMasterEntity>($"{nameof(ItemMasterEntity.Description)}='{name.Trim().RSQ()}'", "", "").FirstOrDefault();
        }
        
    }
}
