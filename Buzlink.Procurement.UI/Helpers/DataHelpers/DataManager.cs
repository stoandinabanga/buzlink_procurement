using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.UI
{
    public class DataManager
    {
        public  ItemMasterManager itemMasterManager;
        public  BranchManager branchManager;
        public  SupplierManager supplierManager;
        public  UserManager userManager;
        public DataManager()
        {
            using (var command = new UCommand())
            {
                itemMasterManager = new ItemMasterManager(command);
                branchManager = new BranchManager(command);
                supplierManager = new SupplierManager(command);
                userManager = new UserManager(command);
            }
        }
        public void InitializedAll()
        {

            using (var command=new UCommand())
            {
                itemMasterManager = new ItemMasterManager(command);
                branchManager = new BranchManager(command);
                supplierManager = new SupplierManager(command);
                userManager = new UserManager(command);
                itemMasterManager.Load( );
                branchManager.Load( );
                supplierManager.Load( );
                userManager.Load();
            }
        }
    }
}
