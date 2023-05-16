using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Domain;
using Repository;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  PurchaseOrderController : IPurchaseOrderController
    {
        private string CompanyId;
        private IUnitofWork service;
        public PurchaseOrderController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }
        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as PurchaseOrderEntity;
            model.CompanyId = CompanyId;
            if (model.Id == "") model.Reference = GetReference();
            var res = new PurchaseOrderValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);

            if (model.Id == "") model.Reference = GetReference();
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model);
             
            service.repository.Delete<PurchaseOrderDetailEntity>($"{nameof(PurchaseOrderDetailEntity.MainId)}='{model.Id}'");
            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
                item.sorting = counter;
                service.repository.Add(item);
                counter += 1;
            }
            return main as T ;
        }
        public IList<PurchaseOrderEntity> FindAll()
        {
            return service.repository.Where<PurchaseOrderEntity>($"{nameof(PurchaseOrderEntity.CompanyId)}='{CompanyId}'", "", "cat desc");
        }

        public string GetReference()
        {
            var schema = service.repository.GetSchema(new PurchaseOrderEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(PurchaseOrderEntity.Reference)})+1 FROM {schema} WHERE {nameof(PurchaseOrderEntity.CompanyId)}='{CompanyId}' and YEAR(TransDate)=YEAR(NOW());");
            var date = service.repository.GetServerDate();
            return $"PO{date.ToString("yy")}{date.ToString("MM")}{counter.ToString().PadLeft(6, '0')}";
        }  
        public IList<PurchaseOrderDetailEntity> FindDetail(string mainId)
        {
            return service.repository.Where<PurchaseOrderDetailEntity>($"{nameof(PurchaseOrderDetailEntity.MainId)}='{mainId}'", "", nameof(PurchaseOrderDetailEntity.sorting));
        }
        public PurchaseOrderEntity UpdateStatus(PurchaseOrderEntity model)
        {
            return service.repository.Update(model);
        }
        public List<PurchaseOrderEntity> FindForStockIn(string branchId)
        {
            return service.repository.Where<PurchaseOrderEntity>($"{nameof(PurchaseOrderEntity.IsOpen)}='True' and {nameof(PurchaseOrderEntity.BranchId)}='{branchId}'","","");
        }

        public List<PurchaseOrderDetailEntity> FindForStockInDetail(string branchId,string mainId)
        {
            var data = service.repository.Datasource($"call PO_forStockIn_details('{branchId}','{mainId}')");
            return data.ToList<PurchaseOrderDetailEntity>(); 
        }

        public IList<PurchaseOrderEntity> FindPage(string param, int page, int take, string order)
        {
            return service.repository.Where<PurchaseOrderEntity>(page, take, param, "", order);
        }
    }
}
