using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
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
            return service.repository.FindAll<ItemMasterEntity>("", $" Code ASC,Description ASC");
        }
        public IList<ItemMasterEntity> FindAllActive()
        {
            return service.repository.Where<ItemMasterEntity>($"{nameof(ItemMasterEntity.Status)}='Active'", "",$" Code ASC,Description ASC");
        }
        public IList<PackingEntity> FindDetail(string mainId)
        {
             return service.repository.Where<PackingEntity>($"{nameof(PackingEntity.ItemId)}='{mainId}'", "", "");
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
            var model = entity as ItemMasterEntity;
            var res = new ItemMasterValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            
            var checkItem = service.repository.Where<ItemMasterEntity>($"Id!='{model.Id}' and (Code='{model.Code.Trim().ToLower()}' or Description='{model.Description.Trim().ToLower()}')", "Code", "");
            if (checkItem.Count > 0) throw new System.Exception("Code or Description is already exist", null);
            
            var main = service.repository.AddOrUpdate(entity);
           
            if (model.Packings.Count == 0)
            {
                model.Packings = new List<PackingEntity>();
                model.Packings.Add(new PackingEntity { isBase = true, ItemId = model.Id, Qty = 1, UoM = model.UoM });
            }
            model.Packings.ForEach(packing => service.repository.AddOrUpdate(packing));
            return main;

        } 

    }
}
