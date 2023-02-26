using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  PurchaseRequestController   : GenericController
    {
        private IUnitofWork service;
        public PurchaseRequestController(IUnitofWork service) : base(service)
        {
            this.service = service;
        }
        public override T AddOrUpdate<T>(T entity)
        {
            var res = new PurchaseRequestValidator().Validate(entity as PurchaseRequestEntity);
            if (res.Errors.Count > 0)  throw new System.Exception(res.Errors[0].ErrorMessage, null);
            return base.AddOrUpdate(entity);
        }
        public void LoadItems(PurchaseRequestEntity model )
        {
            model.Items = Where<PurchaseRequestDetailEntity>($"PRId='{model.Id}'", "");
            model.Signatories = Where<PurchaseRequestSignatoryEntity>($"PRId='{model.Id}'", "") ;
        }

    }
}
