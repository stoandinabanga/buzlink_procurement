using Buzlink.Procurement.Domain;
using JDAO2;
using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buzlink.Procurement.Business 
{
    public class ProcurementDataSeeder
    {
        public static void Seed(MysqlContext context)
        {
            using (var command = new UoW(context, true))
            {
                SeedItemType(command);
                SeedClass(command);
                command.Commit();
            }
        }
        private static void SeedItemType (UoW command)
        {
            try
            {
                var found = command.repository.FindAll<ItemTypeEntity>("", "");
                if (found.Count == 0)
                {
                    ItemTypeEntity[] types = new ItemTypeEntity[]
                    {
                         new ItemTypeEntity(){  Description="Inventory"},
                         new ItemTypeEntity(){  Description="Non-Inventory"},
                          new ItemTypeEntity(){  Description="Fixed Assets"},
                    };
                    foreach (var item in types)
                    {
                        command.repository.Add(item);
                    }
                   
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }
        private static void SeedClass(UoW command)
        {
            try 
            {
                var found = command.repository.FindAll<ItemClassEntity>("", "");
                if (found.Count == 0)
                {
                    var types = new ItemClassEntity[]
                    {
                         new ItemClassEntity(){  Description="Others"},
                    };
                    foreach (var item in types)
                    {
                        command.repository.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }

    }
}
