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
                var found = command.repository.Where<ItemTypeEntity>($"{nameof(ItemTypeEntity.CompanyId)}='{DataManager.globalInfo.user.Branch.CompanyId}'","", "");
                if (found.Count == 0)
                {
                    ItemTypeEntity[] types = new ItemTypeEntity[]
                    {
                         //new ItemTypeEntity(){ CompanyId=DataManager.globalInfo.user.Branch.CompanyId, Description="Fixed Assets"},
                         new ItemTypeEntity(){ CompanyId=DataManager.globalInfo.user.Branch.CompanyId, Description="Non-Inventory"},
                         new ItemTypeEntity(){ CompanyId=DataManager.globalInfo.user.Branch.CompanyId,  Description="Inventory"},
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
                var found = command.repository.Where<ItemClassEntity>($"{nameof(ItemClassEntity.CompanyId)}='{DataManager.globalInfo.user.Branch.CompanyId}'", "", "");
                if (found.Count == 0)
                {
                    var types = new ItemClassEntity[]
                    {
                         new ItemClassEntity(){  CompanyId=DataManager.globalInfo.user.Branch.CompanyId,  Description="Others"},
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
