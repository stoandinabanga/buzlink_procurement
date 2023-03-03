using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.UI.Utilities
{
    public class DataManager
    {
        public DataManager()
        {
            InitializedAll();
        }

        void InitializedAll()
        {
            InitializedSuppliers();
        }

        internal void InitializedSuppliers()
        {
            using (var command = new UCommand())
            {
                var controller = new SupplierController(command);
                globalInfo.Suppliers = controller.FindActive();
            }
        }
  
    }

    internal class ItemMasterManager
        {
        internal void InitializedItems()
        {
            using (var command = new UCommand())
            {
                var controller = new ItemMasterController(command);
                globalInfo.Items = controller.FindAllActive();
            }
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
}
