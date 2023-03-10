using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class PackingController  : IValidateAndSaveEntity
    {
        private IUnitofWork service;
        public PackingController (IUnitofWork service)  
        {
            this.service = service;
        }
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as PackingEntity;
            var res = new PackingValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var checkItem = service.repository.Where<PackingEntity>($"Id!='{model.Id}'and itemId='{model.ItemId}' and UoM='{model.UoM}'", "UoM", "");
            if (checkItem.Count > 0) throw new System.Exception("UoM is already exist", null);
            return service.repository.AddOrUpdate(entity);
        }

        public IList<PackingEntity> LoadByItem(string ItemId)
        {
            return service.repository.Where<PackingEntity>($"ItemId='{ItemId}'","", "");
        }
    }
}
