using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Buzlink.Procurement.Business
{
    public class InventoryController : IInventoryController<InventoryEntity>
    {
        private string CompanyId;
        private IUnitofWork service;
        public InventoryController(IUnitofWork service)
        {
            this.service = service;
            CompanyId = DataManager.globalInfo.user.Branch.CompanyId;
        }


        public InventoryEntity  FindByTransId(string transId,string type)
        {
            if (string.IsNullOrWhiteSpace(transId)) return null;
            //var companyId = DataManager.globalInfo.user.Branch.CompanyId;
            return service.repository
                 .Where<InventoryEntity>($"{nameof(InventoryEntity.TransId)}='{transId}' and {nameof(InventoryEntity.Type)}='{type}' and {nameof(InventoryEntity.CompanyId)}='{CompanyId}' ", "", "")
                .FirstOrDefault();
        } 
        public IList<InventoryReportModel> FindByBranch(string branchId)
        {
            var data = service.repository.Datasource($"CALL {SCHEMA.PROCUREMENT_SCHEMA}.LoadItemInventory('{CompanyId}','{branchId}')");
            return data.ToList<InventoryReportModel>();
        }

        public IList<InventoryDetailEntity> FindStockCard(string branchId,string itemId,int page,int take)
        {
            var data = service.repository.Datasource($"CALL {SCHEMA.PROCUREMENT_SCHEMA}.LoadStockCard('{CompanyId}','{branchId}','{itemId}','{page}','{take}')");
            return data.ToList<InventoryDetailEntity>();
        }

        T IValidateAndSaveEntity.ValidateAndSaveEntity<T>(T entity)
        {
           
            var model =entity as InventoryEntity ;
            model.CompanyId = CompanyId;
            model.BranchName = DataManager.globalInfo.CompanyBranches.FirstOrDefault(x => x.Id == model.BranchId)?.Description ?? "";
            var res = new InventoryValidator().Validate(model);
            if (res.Errors.Count > 0) throw new System.Exception(res.Errors[0].ErrorMessage, null);
            
            var main = service.repository.AddOrUpdate(model);
            service.repository.Delete<InventoryDetailEntity>($"{nameof(InventoryDetailEntity.MainId)}='{model.Id}'");
            var counter = 0;
            foreach (var item in model.Items)
            {
                item.MainId = main.Id;
                item.TransDate = main.TransDate;
                item.Reference = main.Reference;
                item.Type = main.Type;
                item.sorting = counter;
                item.Status = model.Status;
                service.repository.Add(item);
                if (model.Type == "Sales") saveInventoryComponents(item, main,ref counter);
                counter += 1;
            }
            return main as T;
        }

        void saveInventoryComponents(InventoryDetailEntity item,InventoryEntity main,ref int counter)
        {
            var itemController = new ItemMasterController(service);
            var packingController = new PackingController(service);
            var components = itemController.GetComponents(item.ItemId);

            foreach (var component in components)
            {
                counter += 1;
                var ItemInfo = itemController.FindOne(component.ItemId);
                if (ItemInfo == null) continue;
                var packings = packingController.FindDetail(ItemInfo.Id);
                if (packings.Count == 0) continue;
                var currentPacking = packings.Where(x => x.UoM == component.Unit).FirstOrDefault();
                if (currentPacking == null) continue;
                var UoMBase = packings.FirstOrDefault(x => x.isBase == true);
                if (UoMBase == null) continue;

                var invItem = new InventoryDetailEntity();
                invItem.MainId = main.Id;
                invItem.TransDate = main.TransDate;
                invItem.Reference = main.Reference;
                invItem.Type = main.Type;
                invItem.ItemId = component.ItemId;
                invItem.ItemCode = ItemInfo.Code;
                invItem.ItemName = ItemInfo.Description;
                invItem.Price = component.Cost;
                invItem.Qty = component.Qty * item.Qty * -1;
                invItem.UoM = component.Unit;
                invItem.Total = component.Cost * (decimal)item.Qty;
                invItem.Converted = UnitConverter.ToBase(invItem.Qty, currentPacking.Qty);
                invItem.ConversionFactor = currentPacking.Qty;
                invItem.BaseUoM = UoMBase.UoM;
                invItem.Status = main.Status;
                invItem.sorting = counter;
                service.repository.Add(invItem);
            }
        }

        public double GetCurrentInventory(string ItemId)
        {
            try
            {
                var mainSchema = service.repository.GetSchema(new InventoryEntity());
                var detailSchema = service.repository.GetSchema(new InventoryDetailEntity());

                var main = $"SELECT SUM({nameof(InventoryDetailEntity.Converted)}) FROM {mainSchema} inv";
                var detail = $" INNER JOIN {detailSchema} dtl  ON inv.Id={nameof(InventoryDetailEntity.MainId)} ";
                var conditions = $"  WHERE inv.CompanyId='{CompanyId}' and inv.dat IS NULL AND  {nameof(InventoryDetailEntity.ItemId)}='{ItemId.RSQ()}'";
                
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
