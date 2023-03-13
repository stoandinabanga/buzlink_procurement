using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;

namespace Buzlink.Procurement.UI
{
    public class SupplierManager :SupplierController
    {
        private UCommand UoW;
        public SupplierManager(UCommand command) : base(command)
        {
            UoW = command;
        }
        public void Load( )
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
