using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.UI 
{
   public class ModelCreators
    {
        public static void CreateEntities()
        {
            if (!Properties.Settings.Default.AutoCreateEntities) return;
            using (var command = new UCommand())
            {
                command.repository.FindOne<MaterialRequestEntity>("","");
                command.repository.FindOne<MaterialRequestDetailEntity>("","");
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
            }
        }
    }
}
