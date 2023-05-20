using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  PrintableNameController : IValidateAndSaveEntity
    {
        private string CompanyId;
        private IUnitofWork service;
        public PrintableNameController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as PrintableNameEntity;
            model.CompanyId = CompanyId;
            //service.repository.Delete<PrintableNameEntity>($"{nameof(PrintableNameEntity.Type)}='{model.Type}' and {nameof(PrintableNameEntity.CompanyId)}='{CompanyId}'");
            var main = service.repository.AddOrUpdate(model);
            return main as T ;
        }
        public PrintableNameEntity FindOne(string type)
        {
            return service.repository.FindOneWhere<PrintableNameEntity>($"type='{type}'","","");
        }
    }
}
