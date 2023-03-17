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
               new BranchManager(command).Load();
               new SupplierManager(command).Load();
            }
        }

    }
}
