using Buzlink.Common.Domain;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI
{
    public partial class ProcurementAppSettings : DevExpress.XtraEditors.XtraForm
    {
        private List<AppSettingsEntity > settings;
        public ProcurementAppSettings(List<AppSettingsEntity > settings)
        {
            InitializeComponent();
            clear();
            this.settings = settings;
            setComponent();
        }
        void clear()
        {
            settings = new List<AppSettingsEntity >();
            settings.Add(new AppSettingsEntity ("Approval", "MRF", false));
            settings.Add(new AppSettingsEntity ("Approval", "PR", false));
            settings.Add(new AppSettingsEntity ("Approval", "Canvass", false));
            settings.Add(new AppSettingsEntity ("Approval", "PO", false));
            settings.Add(new AppSettingsEntity ("Approval", "StockIn", false));
            settings.Add(new AppSettingsEntity ("Approval", "StockOut", false));
            settings.Add(new AppSettingsEntity ("Approval", "InventoryAdjustment", false));
            settings.Add(new AppSettingsEntity ("Approval", "ItemMaster", false));
            settings.Add(new AppSettingsEntity ("Approval", "Supplier", false));

            settings.Add(new AppSettingsEntity ("DirectEntry", "MRF", true));
            settings.Add(new AppSettingsEntity ("DirectEntry", "PR", true));
            settings.Add(new AppSettingsEntity ("DirectEntry", "Canvass", true));
            settings.Add(new AppSettingsEntity ("DirectEntry", "PO", true));
            settings.Add(new AppSettingsEntity ("DirectEntry", "StockIn", true));
            settings.Add(new AppSettingsEntity ("DirectEntry", "StockOut", true));
            settings.Add(new AppSettingsEntity ("Other", "StockInSupplier", true));
            setComponent();

        }
        void setValue(string group,string description,bool value)
        {
            var item  = settings.FirstOrDefault(x => x.group == group && x.Description == description);
            if (item != null) item.value = value;
            if (item == null)
            {
                item = new AppSettingsEntity () { group =  group, Description = description, value = value };
                settings.Add(item);
            }
        }
        void setSettings()
        {
            setValue("Approval", "MRF", approval_MRF.IsOn);
            setValue("Approval", "PR", approval_PR.IsOn);
            setValue("Approval", "Canvass", approval_Canvass.IsOn);
            setValue("Approval", "PO", approval_PO.IsOn);
            setValue("Approval", "StockIn", approval_Stockin.IsOn);
            setValue("Approval", "StockOut", approval_Stockout.IsOn);
            setValue("Approval", "InventoryAdjustment", approval_InventoryAdjustment.IsOn);
            setValue("Approval", "ItemMaster", approval_ItemMaster.IsOn);
            setValue("Approval", "Supplier", approval_Supplier.IsOn);

            setValue("DirectEntry", "MRF", DirectEntry_MRF.IsOn);
            setValue("DirectEntry", "PR", DirectEntry_PR.IsOn);
            setValue("DirectEntry", "Canvass", DirectEntry_Canvass.IsOn);
            setValue("DirectEntry", "PO", DirectEntry_PO.IsOn);
            setValue("DirectEntry", "StockIn", DirectEntry_Stockin.IsOn);
            setValue("DirectEntry", "StockOut", DirectEntry_Stockout.IsOn);

            setValue("Other", "StockInSupplier", StockInSupplierRequired.IsOn);
        }
        void setComponent()
        {
            try
            {
                approval_MRF.IsOn = settings.FirstOrDefault(x => x.group == "Approval" && x.Description == "MRF")?.value ?? false;
                approval_PR.IsOn = settings.FirstOrDefault(x => x.group == "Approval" && x.Description == "PR")?.value ?? false;
                approval_Canvass.IsOn = settings.FirstOrDefault(x => x.group == "Approval" && x.Description == "Canvass")?.value ?? false;
                approval_PO.IsOn = settings.FirstOrDefault(x => x.group == "Approval" && x.Description == "PO")?.value ?? false;
                approval_Stockin.IsOn = settings.FirstOrDefault(x => x.group == "Approval" && x.Description == "StockIn")?.value ?? false;
                approval_Stockout.IsOn = settings.FirstOrDefault(x => x.group == "Approval" && x.Description == "StockOut")?.value ?? false;
                approval_InventoryAdjustment.IsOn = settings.FirstOrDefault(x => x.group == "Approval" && x.Description == "InventoryAdjustment")?.value ?? false;
                approval_ItemMaster.IsOn = settings.FirstOrDefault(x => x.group == "Approval" && x.Description == "ItemMaster")?.value ?? false;
                approval_Supplier.IsOn = settings.FirstOrDefault(x => x.group == "Approval" && x.Description == "Supplier")?.value ?? false;

                DirectEntry_MRF.IsOn = settings.FirstOrDefault(x => x.group == "DirectEntry" && x.Description == "MRF")?.value ?? true;
                DirectEntry_PR.IsOn = settings.FirstOrDefault(x => x.group == "DirectEntry" && x.Description == "PR")?.value ?? true;
                DirectEntry_Canvass.IsOn = settings.FirstOrDefault(x => x.group == "DirectEntry" && x.Description == "Canvass")?.value ?? true;
                DirectEntry_PO.IsOn = settings.FirstOrDefault(x => x.group == "DirectEntry" && x.Description == "PO")?.value ?? true;
                DirectEntry_Stockin.IsOn = settings.FirstOrDefault(x => x.group == "DirectEntry" && x.Description == "StockIn")?.value ?? true;
                DirectEntry_Stockout.IsOn = settings.FirstOrDefault(x => x.group == "DirectEntry" && x.Description == "StockOut")?.value ?? true;

                StockInSupplierRequired.IsOn = settings.FirstOrDefault(x => x.group == "Other" && x.Description == "StockInSupplier")?.value ?? true;

            }
            catch (Exception ex)
            {
            }
        }
        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Save();
        }
        void Save()
        {
            try
            {
                setSettings();
                using (var command = new UCommand())
                {
                    var controller = new AppSettingsController(command);
                    Transaction.ValidateAndSaveEntities(controller, settings);
                    command.Commit();
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }
        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Save();
        }
    }
}