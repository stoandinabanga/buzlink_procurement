using JDAO2;

namespace Buzlink.Procurement.Business
{
    public class ProcurementDataManager 
    {
        public void InitializedAll(MysqlContext context)
        {
            using (var command=new UoW(context))
            {
               new ItemMasterManager(command).Load();
               new BranchManager(command,DataManager.globalInfo.user.Branch.CompanyId).Load();
               new SupplierManager(command).Load();
            }
        }

        public void LoadSupplier(MysqlContext context)
        {
            using (var command = new UoW(context))
            {
                new SupplierManager(command).Load();
            }
        }
        public void LoadItemMaster(MysqlContext context)
        {
            using (var command = new UoW(context))
            {
                new ItemMasterManager(command).Load();
            }
        } 

    }
}
