using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  CanvassController   : GenericController
    {
        private IUnitofWork service;
        public CanvassController(IUnitofWork service)  
        {
            this.service = service;
        }

        public override T ValidateAndSave<T>(T entity)
        {
            var model = entity as CanvassEntity;
            var res = new CanvassValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            return service.repository.AddOrUpdate(entity);
        }

        public void LoadItems(CanvassEntity model)
        {
            try
            {
                if (model == null) return;
                model.Items = this.service.repository.Where<CanvassDetailEntity>($"CanvassId='{model.Id}'", "", "");
            }
            catch (Exception ex)
            {
            }
        }

        public IList<CanvassEntity> FindAll()
        {
            return service.repository.FindAll<CanvassEntity>("", "");
        }
    }
}
