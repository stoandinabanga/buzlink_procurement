using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class PackingController  : IPackingController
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
            var checkItem = service.repository.Where<PackingEntity>($"{nameof(PackingEntity.Id)}!='{model.Id}'and {nameof(PackingEntity.ItemId)}='{model.ItemId}' and {nameof(PackingEntity.UoM)}='{model.UoM}'", $"{nameof(PackingEntity.UoM)}", "");
            if (checkItem.Count > 0) throw new System.Exception("UoM is already exist", null);
            return service.repository.AddOrUpdate(entity);
        }
         
        public IList<PackingEntity> Where(string param, string order)
        {
            return service.repository.Where<PackingEntity>(param, "", order);
        }

        public IList<PackingEntity> FindAll()
        {
            return service.repository.FindAll<PackingEntity>($"", "");
        }

        public IList<PackingEntity> FindAllActive()
        {
            return FindAll();
        }

        public IList<PackingEntity> FindPage(string param, int skip, int take)
        {
            throw new System.NotImplementedException();
        }

        public PackingEntity FindOne(string Id)
        {
            return service.repository.FindOne<PackingEntity>(Id, "");
        }
        public IList<PackingEntity> FindDetail(string mainId)
        {
            return service.repository.Where<PackingEntity>($"{{nameof(PackingEntity.ItemId)}}='{mainId}'", "", "");
        }

    }
}
