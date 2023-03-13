using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;

namespace Buzlink.Procurement.UI
{
    public class ItemMasterManager:ItemMasterController
        {

        private UCommand UoW;
        public ItemMasterManager(UCommand command) : base(command)
        {
            UoW = command;
        }

        public void Load( )
        {
            try
            {
                globalInfo.Items = FindAllActive();
            }
            catch (System.Exception)
            {
            }
        }

        public void Add(ItemMasterEntity model)
        {
            globalInfo.Items.Add(model);
        }
        public void Remove(ItemMasterEntity model)
        { 
            globalInfo.Items.Remove(model);
        }
    }
}
