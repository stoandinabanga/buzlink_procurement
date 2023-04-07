using Buzlink.Common.Domain;
using Buzlink.Extensions;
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

        public InventoryEntity  FindByTransId(string transId,string type)
        {
            if (string.IsNullOrWhiteSpace(transId)) return null;
            //var companyId = DataManager.globalInfo.user.Branch.CompanyId;
            return service.repository.Where<InventoryEntity>($"{nameof(InventoryEntity.TransId)}='{transId}' and {nameof(InventoryEntity.Type)}='{type}'", "", "")
                .FirstOrDefault();
        } 
        public IList<InventoryReportModel> FindByBranch(string branchId)
        {
            var companyId = DataManager.globalInfo.user.Branch.CompanyId;
            var data = service.repository.Datasource($"CALL {SCHEMA.PROCUREMENT_SCHEMA}.LoadItemInventory('{companyId}','{branchId}')");
            return data.ToList<InventoryReportModel>();
        }

        public IList<InventoryDetailEntity> FindStockCard(string branchId,string itemId,int page,int take)
        {
            var companyId = DataManager.globalInfo.user.Branch.CompanyId;
            var data = service.repository.Datasource($"CALL {SCHEMA.PROCUREMENT_SCHEMA}.LoadStockCard('{companyId}','{branchId}','{itemId}','{page}','{take}')");
            return data.ToList<InventoryDetailEntity>();
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
            var model=entity as InventoryEntity ;
            model.companyId = DataManager.globalInfo.user.Branch.CompanyId;
            model.BranchName = DataManager.globalInfo.Branches.FirstOrDefault(x => x.Id == model.BranchId)?.Description ?? "";
            var res = new InventoryValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            var main = service.repository.AddOrUpdate(entity);
           
            service.repository.Delete<InventoryDetailEntity>($"{nameof(InventoryDetailEntity.MainId)}='{model.Id}'");
            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
                item.TransDate = model.TransDate;
                item.Reference = model.Reference;
                item.Type = model.Type;
                item.sorting = counter;
                service.repository.Add(item);
                counter += 1;
            }
            return main;
        }

        public double GetCurrentInventory(string ItemId)
        {
            try
            {
                var mainSchema = service.repository.GetSchema(new InventoryEntity());
                var detailSchema = service.repository.GetSchema(new InventoryDetailEntity());

                var main = $"SELECT SUM({nameof(InventoryDetailEntity.Converted)}) FROM {mainSchema} inv";
                var detail = $" INNER JOIN {detailSchema} dtl  ON inv.Id={nameof(InventoryDetailEntity.MainId)} ";
                var conditions = $"  WHERE inv.dat IS NULL AND  {nameof(InventoryDetailEntity.ItemId)}='{ItemId.RSQ()}'";
                
                var data = service.repository.ExecuteScalar( main + detail + conditions);
                //var data = service.repository.ExecuteScalar($"SELECT SUM({nameof(InventoryDetailEntity.Converted)}) FROM {detailSchema} detail INNER JOIN {mainSchema} inv ON inv.Id={nameof(InventoryDetailEntity.MainId)} WHERE inv.dat IS NULL AND  {nameof(InventoryDetailEntity.ItemId)}='{ItemId.RSQ()}'");
                if (string.IsNullOrWhiteSpace(data.ToString())) return 0;
                return double.Parse(data.ToString());
            }
            catch (Exception )
            {
                return 0;
            }
        }
    }
}
