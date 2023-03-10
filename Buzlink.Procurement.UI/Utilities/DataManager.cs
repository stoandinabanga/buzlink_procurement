using Auth.Business;
using Auth.Domain;
using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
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
            itemMasterManager = new ItemMasterManager();
            branchManager = new  BranchManager();
            supplierManager = new  SupplierManager();
            userManager = new UserManager();
            itemMasterManager = new ItemMasterManager();
            itemMasterManager = new ItemMasterManager();
        }
        public void InitializedAll()
        {
            using (var command=new UCommand())
            {
                itemMasterManager.Load(command);
                branchManager.Load(command);
                supplierManager.Load(command);
                userManager.Load(command);
            }
        }
    }

    public class ItemMasterManager
        {
        public void Load(UCommand UoW = null)
        {
            var command = UoW ?? new UCommand();
            var controller = new ItemMasterController(command);
            globalInfo.Items = controller.FindAllActive();
            if (UoW == null) command.Dispose();
        }

        void Add(ItemMasterEntity model)
        {
            globalInfo.Items.Add(model);
        }
        void Remove(ItemMasterEntity model)
        { 
            globalInfo.Items.Remove(model);
        }
    }

    public class BranchManager
    {
        public void Load(UCommand UoW = null)
        {
            var command = UoW ?? new UCommand();
            var controller = new BranchController(command);
            globalInfo.Branches = controller.FindAllActive();
            if (UoW == null) command.Dispose();
        }
        void Add(BranchEntity model)
        {
            globalInfo.Branches.Add(model);
        }
        void Remove(BranchEntity model)
        {
            globalInfo.Branches.Remove(model);
        }
    }
    public class SupplierManager 
    {
        public void Load(UCommand UoW = null)
        {
            var command = UoW ?? new UCommand();
            var controller = new SupplierController(command);
            globalInfo.Suppliers = controller.FindAllActive();
            if (UoW == null) command.Dispose();
        }
        void Add(SupplierEntity model)
        {
            globalInfo.Suppliers.Add(model);
        }
        void Remove(SupplierEntity model)
        {
            globalInfo.Suppliers.Remove(model);
        }
    }

    public class UserManager 
    {
        public void Load(UCommand UoW = null)
        {
            var command = UoW ?? new UCommand();
            var controller = new UserController(command);
            globalInfo.Users = controller.FindAllActive();
            if (UoW == null) command.Dispose();
        }

        public IList<User> FindAllExceptCurrent(UCommand command=null)
        {
            Load(command);
            return globalInfo.Users.Where(x => x.Id != globalInfo.user.Id).ToList();
        }

        void Add(User model)
        {
            globalInfo.Users.Add(model);
        }
        void Remove(User model)
        {
            globalInfo.Users.Remove(model);
        }
    }
}
