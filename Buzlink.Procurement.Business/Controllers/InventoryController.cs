using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business
{
   public class InventoryController : IInventoryController<InventoryEntity>
    {
        private IUnitofWork service;
        public InventoryController(IUnitofWork service)
        {
            this.service = service;
        }
        public IList<InventoryEntity> FindAll(string branchId)
        {
            return service.repository.Where<InventoryEntity>($"{nameof(InventoryEntity.BranchId)}='{branchId}'", "","");
        }
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model=entity as InventoryEntity ;
            model.BaseQty = UnitConverter.ToBase(model.Quantity, model.ConversionFactor);
            var res = new InventoryValidator().Validate(entity as InventoryEntity);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            return service.repository.AddOrUpdate(entity); 
        }  
    }
}
