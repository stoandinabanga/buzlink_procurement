using Buzlink.Common.Domain;
using Buzlink.Extensions; 
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public  class  StockTransferRequestController  : IStockTransferRequestController
    {
        private string CompanyId;
        private IUnitofWork service;
        public StockTransferRequestController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model = entity as  StockTransferRequestEntity;
            model.CompanyId = CompanyId;
            var res = new StockTransferRequestValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);

            if (model.Id == "") model.Reference = GetReference();
            model.User = DataManager.globalInfo.user.FullName;
            model.UserId = DataManager.globalInfo.user.Id;
            var main = service.repository.AddOrUpdate(model);
            service.repository.Delete<StockTransferRequestDetailEntity>($"{nameof(StockTransferRequestDetailEntity.MainId)}='{model.Id}'");

            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
                item.sorting = counter;
                service.repository.Add(item);
                counter += 1;
            }
            return main   as T;
        }
      
        public List<StockTransferRequestEntity> BrowseApprovedPR(string branchId)
        {
           var models= service.repository.Where<StockTransferRequestEntity>($"Closed='False' and  status='Approved' and branchId like '{branchId}'", "", "");
           return models;
        }

        public string GetReference()
        {
            var schema = service.repository.GetSchema(new StockTransferRequestEntity());
            var counter = service.repository.ExecuteScalar($"SELECT  COUNT(DISTINCT {nameof(StockTransferRequestEntity.Reference)})+1 FROM {schema} WHERE {nameof(StockTransferRequestEntity.CompanyId)}='{CompanyId}' and YEAR(TransDate)=YEAR(NOW());");

            var date = service.repository.GetServerDate();
            return $"STREQ{date.ToString("yy")}{date.ToString("MM")}{counter.ToString().PadLeft(6, '0')}";
        } 

        public IList<StockTransferRequestDetailEntity> FindDetail(string mainId)
        {
            return service.repository.Where<StockTransferRequestDetailEntity>($"{nameof(PurchaseOrderDetailEntity.MainId)}='{mainId}'", "", "");
        } 

        public List<StockTransferRequestEntity> FindStockForTransfer(string branchId)
        {
            return service.repository.Where<StockTransferRequestEntity>($"{nameof(StockTransferRequestEntity.ToBranchId)}='{branchId}' and {nameof(StockTransferRequestEntity.IsOpen)}='True' and status!='Cancelled'", "", "");
        }

        public List<StockTransferRequestDetailEntity> FindForPRORStockOutDetail(string mainId)
        {
            var data = service.repository.Datasource($"call {SCHEMA.PROCUREMENT_SCHEMA}.proc_browse_stock_transfer_detail('{CompanyId}','{mainId}')");
            return data.ToList<StockTransferRequestDetailEntity>();
        }

        public IList<StockTransferRequestEntity> FindPage(string param, int page, int take, string order)
        {
            return service.repository.Where<StockTransferRequestEntity>(page, take, param, "", order);
        }
        public void Cancel(StockTransferRequestEntity model)
        {
            model.Status = "Cancelled";
            service.repository.Update(model);
        }
        public void Declined(StockTransferRequestEntity model)
        {
            model.Status = "Declined";
            service.repository.Update(model);
        }
        public void Lock(StockTransferRequestEntity model)
        {
            model.Status = "Locked";
            service.repository.Update(model);
        }
        public void Approve(StockTransferRequestEntity model)
        {
            model.Status = "Approved";
            service.repository.Update(model);
        }
    }
}
