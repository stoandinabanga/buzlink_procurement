
using Auth.Business;
using Auth.Domain;
using Buzlink.Common.Domain;
using Buzlink.InfrastructureJDAO;
using Buzlink.Procurement.Domain;
using JDAO2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.UI
{
   public class globalInfo
    {
        public static User user() =>   DataManager.globalInfo.user;
        public static IList<User> Users() => DataManager.globalInfo.Users;
        public static IList<SupplierEntity> Suppliers() => DataManager.globalInfo.Suppliers;
        public static IList<ItemMasterEntity> Items() => DataManager.globalInfo.Items;
        public static IList<BranchEntity> Branches() => DataManager.globalInfo.CompanyBranches;
        public static IList<AppSettingsEntity> AppSettings () => DataManager.globalInfo.AppSettings;

        public static MysqlContext ProcurementContext() => new ProcurementContext(Properties.Settings.Default.AutoCreateEntities);
        public static MysqlContext CommonContext() => new CommonContext(Properties.Settings.Default.AutoCreateEntities);
        public static MysqlContext HRContext() => new HRContext(Properties.Settings.Default.AutoCreateEntities);
        //public static MysqlContext SalesContext() => new HRContext(Properties.Settings.Default.AutoCreateEntities);

    }
}
