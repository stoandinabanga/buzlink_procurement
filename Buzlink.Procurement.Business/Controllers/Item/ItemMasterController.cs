using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class ItemMasterController  : GenericController
    {
        private IUnitofWork service;
        public ItemMasterController(IUnitofWork service) :base()
        {
            this.service = service;
        }
     
        public IList<ItemMasterEntity> FindAll( )
        {
            return service.repository.FindAll<ItemMasterEntity>("", "");
        }

        public IList<ItemMasterEntity> FindAllActive()
        {
            return service.repository.FindAll<ItemMasterEntity>("Discountinued='False'", "");
        }

        public void LoadPacking(ItemMasterEntity item)
        {
            item.Packings = service.repository.Where<PackingEntity>($"itemId='{item.Id}'", "", "");
        }

        public override T ValidateAndSave<T>(T entity)
        {
            var model = entity as ItemMasterEntity;
            var res = new ItemMasterValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);

            var checkItem = service.repository.Where<ItemMasterEntity>($"Id!='{model.Id}' and (Code='{model.Code.Trim().ToLower()}' or Description='{model.Description.Trim().ToLower()}')", "Code", "");
            if (checkItem.Count > 0) throw new System.Exception("Code or Description is already exist", null);
            return service.repository.AddOrUpdate(entity);

        } 
    }
}
