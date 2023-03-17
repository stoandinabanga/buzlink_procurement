using Buzlink.Procurement.Domain;
using DataManager;
using JDAO2;
using Repository;

namespace Buzlink.Procurement.Business
{
    public class ItemMasterManager:ItemMasterController
        {
        public ItemMasterManager(IUnitofWork command) : base(command)
        {}
        public void Load()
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
