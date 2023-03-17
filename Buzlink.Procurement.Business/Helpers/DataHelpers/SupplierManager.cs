using Buzlink.Procurement.Domain;
using DataManager;
using Repository;

namespace Buzlink.Procurement.Business
{
    public class SupplierManager :SupplierController
    {
        public SupplierManager(IUnitofWork command) : base(command)
        {
        }

        public void Load() 
        {
            try
            {
                globalInfo.Suppliers = FindAllActive();
            }
            catch (System.Exception ex)
            {
            }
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
}
