using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business 
{
    public  class ItemClassController  :  IItemClassController
    {
        private string CompanyId;
        private IUnitofWork service;
        public ItemClassController(IUnitofWork service) : base()
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as ItemClassEntity;
            model.CompanyId = CompanyId;
            var res = new ItemClassValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            return service.repository.AddOrUpdate(entity);
        }

        public IList<ItemClassEntity> Where(string param, string order)
        {
            return service.repository.Where<ItemClassEntity>(param, "", order);
        }

        public IList<ItemClassEntity> FindAll()
        {
            return service.repository.Where<ItemClassEntity>($"{nameof(ItemClassEntity.CompanyId)}='{CompanyId}'", "", "");
        }

        public IList<ItemClassEntity> FindAllActive()
        {
            return FindAll();
        }

        public IList<ItemClassEntity> FindPage(string param, int skip, int take)
        {
            throw new System.NotImplementedException();
        }

        public ItemClassEntity FindOne(string Id)
        {
            return service.repository.FindOne<ItemClassEntity>(Id, "");
        }

    }
}
