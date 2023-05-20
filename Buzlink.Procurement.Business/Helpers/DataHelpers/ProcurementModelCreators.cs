using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using JDAO2;

namespace Buzlink.Procurement.Business
{
    public class  ProcurementModelCreators
    {
        public static void CreateEntities(MysqlContext context )
        {
            using (var command = new UoW(context))
            {
                command.repository.FindOne<ItemTypeEntity>("", "");
                command.repository.FindOne<PackingEntity>("", "");
                command.repository.FindOne<InventoryEntity>("", "");
                command.repository.FindOne<InventoryDetailEntity>("", "");
                command.repository.FindOne<InventoryDetailEntity>("", "");
                command.repository.FindOne<BeginningEntity>("", "");
                command.repository.FindOne<ItemMasterEntity>("", "");
                command.repository.FindOne<ItemClassEntity>("", "");
                command.repository.FindOne<MaterialRequestEntity>("", "");
                command.repository.FindOne<MaterialRequestDetailEntity>("", "");
                command.repository.FindOne<PurchaseRequestEntity>("", "");
                command.repository.FindOne<PurchaseRequestDetailEntity>("", "");
                command.repository.FindOne<CanvassEntity>("", "");
                command.repository.FindOne<CanvassDetailEntity>("", "");
                command.repository.FindOne<PurchaseOrderEntity>("", "");
                command.repository.FindOne<PurchaseOrderDetailEntity>("", "");
                command.repository.FindOne<StockInEntity>("", "");
                command.repository.FindOne<StockInDetailEntity>("", "");
                command.repository.FindOne<StockOutEntity>("", "");
                command.repository.FindOne<StockOutDetailEntity>("", "");
                command.repository.FindOne<StockAdjustmentEntity>("", "");

                command.repository.FindOne<StockTransferRequestEntity>("", "");
                command.repository.FindOne<StockTransferRequestDetailEntity>("", "");
                command.repository.FindOne<StockTransferEntity>("", "");
                command.repository.FindOne<StockTransferDetailEntity>("", "");
                command.repository.FindOne<StockTransferReceivingEntity>("", "");
                command.repository.FindOne<StockTransferReceivingDetailEntity>("", "");

            }
        }
    }
}
