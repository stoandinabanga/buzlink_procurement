using Buzlink.Common.Domain;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  PurchaseRequestController : IPurchaseRequestController
    {
        private string CompanyId;
        private IUnitofWork service;
        public PurchaseRequestController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as PurchaseRequestEntity;
            model.CompanyId = CompanyId;
            var res = new PurchaseRequestValidator().Validate(entity as PurchaseRequestEntity);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);

            if (model.Id == "") model.Reference = GetReference();
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model); 
            service.repository.Delete<PurchaseRequestDetailEntity>($"{nameof(PurchaseRequestDetailEntity.MainId)}='{model.Id}'");

            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
                item.sorting = counter;
                service.repository.Add(item);
                counter += 1;
            }

            return main as T; 
        }
        public IList<PurchaseRequestEntity> FindAll()
        {
            return service.repository.Where<PurchaseRequestEntity>($"{nameof(PurchaseRequestEntity.CompanyId)}='{CompanyId}'", "", "cat desc");
        }
        public string GetReference()
        {
            var schema = service.repository.GetSchema(new PurchaseRequestEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(PurchaseRequestEntity.Reference)})+1 FROM {schema} WHERE {nameof(PurchaseRequestEntity.CompanyId)}='{CompanyId}' and YEAR(TransDate)=YEAR(NOW());");


            var date = service.repository.GetServerDate();
            return $"PR{date.ToString("yy")}{date.ToString("MM")}{counter.ToString().PadLeft(6, '0')}";
        }
        public IList<PurchaseRequestEntity> Where(string param, string order)
        {
            return service.repository.Where<PurchaseRequestEntity>(param, "", "");
        }
        public IList<PurchaseRequestEntity> FindAllActive()
        {
            return service.repository.Where<PurchaseRequestEntity>($"{nameof(PurchaseRequestEntity.Status)}!='Cancelled'", "", "");
        }
        public IList<PurchaseRequestEntity> FindPage(string param, int skip, int take)
        {
            return service.repository.Where<PurchaseRequestEntity>(skip, take, $"{nameof(PurchaseRequestEntity.Status)}!='Cancelled'", "", "");
        }
        public PurchaseRequestEntity FindOne(string Id)
        {
            return service.repository.FindOne<PurchaseRequestEntity>(Id, "");
        }
        public IList<PurchaseRequestDetailEntity> FindDetail(string mainId)
        {
            return service.repository.Where<PurchaseRequestDetailEntity>($"{nameof(PurchaseRequestDetailEntity.MainId)}='{mainId}'", "", nameof(PurchaseRequestDetailEntity.sorting));
        }
        public PurchaseRequestEntity UpdateStatus(PurchaseRequestEntity model)
        {
            return service.repository.Update(model);
        }
        public  List<PurchaseRequestEntity> FindByStatus(string branchId, string status)
        {
            var models = service.repository.Where<PurchaseRequestEntity>($"{nameof(PurchaseRequestEntity.Status)}='{status}' and {nameof(PurchaseRequestEntity.BranchId)} like '{branchId}'", "", "");
            return models;
        }

        public List<PurchaseRequestEntity> FindPRForCanvass(string branchId)
        {
            return service.repository.Where<PurchaseRequestEntity>($"{nameof(PurchaseRequestEntity.Status)}='Approved' and {nameof(PurchaseRequestEntity.IsOpen)}='True'", "", "");
        }

        public List<PurchaseRequestDetailEntity> FindPRForCanvassDetail(string mainId)
        {
            return FindDetail(mainId).ToList();
        }
    }
}
