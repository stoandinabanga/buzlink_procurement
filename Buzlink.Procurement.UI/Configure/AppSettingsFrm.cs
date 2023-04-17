using Buzlink.Common.Domain;
using Buzlink.Extensions;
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
    public partial class AppSettingsFrm : DevExpress.XtraEditors.XtraForm
    {
        private List<AppSettingsEntity > settings;
        private List<AppSettingResult > results ;
        public AppSettingsFrm(List<AppSettingsEntity > settings)
        {
            InitializeComponent();
            clear();
            this.settings = settings;
            setComponent();
        }
        void clear()
        {
            settings = new List<AppSettingsEntity >();
            settings.Add(new AppSettingsEntity ( APP_SETTING_GROUP.APPROVAL, APP_SETTING_DESCRIPTION.MRF, false));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.APPROVAL, APP_SETTING_DESCRIPTION.PR, false));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.APPROVAL,  APP_SETTING_DESCRIPTION.CANVASS, false));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.APPROVAL,  APP_SETTING_DESCRIPTION.PO, false));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.APPROVAL,  APP_SETTING_DESCRIPTION.STOCKOUT, false));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.APPROVAL,  APP_SETTING_DESCRIPTION.INVENTORY_ADJUSTMENT, false));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.APPROVAL,  APP_SETTING_DESCRIPTION.STOCK_REQUEST, false));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.APPROVAL,  APP_SETTING_DESCRIPTION.STOCK_TRANSFER, false));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.APPROVAL,  APP_SETTING_DESCRIPTION.ITEM_MASTER, false));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.APPROVAL,  APP_SETTING_DESCRIPTION.SUPPLIER, false));

            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.DIRECT_ENTRY, APP_SETTING_DESCRIPTION.PR, true));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.DIRECT_ENTRY, APP_SETTING_DESCRIPTION.CANVASS, true));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.DIRECT_ENTRY, APP_SETTING_DESCRIPTION.PO, true));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.DIRECT_ENTRY, APP_SETTING_DESCRIPTION.STOCKIN, true));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.DIRECT_ENTRY, APP_SETTING_DESCRIPTION.STOCKOUT, true));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.DIRECT_ENTRY, APP_SETTING_DESCRIPTION.RECEIVED_TRANSFER, true));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.DIRECT_ENTRY, APP_SETTING_DESCRIPTION.STOCK_TRANSFER, true));
            settings.Add(new AppSettingsEntity (APP_SETTING_GROUP.OTHER,  APP_SETTING_DESCRIPTION.STOCKIN_SUPPLIER , true));
            setComponent();
            results = new List<AppSettingResult>();
        }
        
        void setSettings()
        {
          
            setValue(APP_SETTING_GROUP.APPROVAL, APP_SETTING_DESCRIPTION.MRF , approval_MRF.IsOn);
            setValue(APP_SETTING_GROUP.APPROVAL, APP_SETTING_DESCRIPTION.PR  , approval_PR.IsOn);
            setValue(APP_SETTING_GROUP.APPROVAL, APP_SETTING_DESCRIPTION.CANVASS , approval_Canvass.IsOn);
            setValue(APP_SETTING_GROUP.APPROVAL, APP_SETTING_DESCRIPTION.PO , approval_PO.IsOn);
            setValue(APP_SETTING_GROUP.APPROVAL, APP_SETTING_DESCRIPTION.STOCKOUT , approval_Stockout.IsOn);
            setValue(APP_SETTING_GROUP.APPROVAL, APP_SETTING_DESCRIPTION.STOCK_REQUEST , approval_Stockout.IsOn);
            setValue(APP_SETTING_GROUP.APPROVAL, APP_SETTING_DESCRIPTION.STOCK_TRANSFER , approval_Stockout.IsOn);
            setValue(APP_SETTING_GROUP.APPROVAL, APP_SETTING_DESCRIPTION.ITEM_MASTER  , approval_ItemMaster.IsOn);
            setValue(APP_SETTING_GROUP.APPROVAL, APP_SETTING_DESCRIPTION.SUPPLIER , approval_Supplier.IsOn);

            setValue(APP_SETTING_GROUP.DIRECT_ENTRY, APP_SETTING_DESCRIPTION.PR, DirectEntry_PR.IsOn);
            setValue(APP_SETTING_GROUP.DIRECT_ENTRY,  APP_SETTING_DESCRIPTION.CANVASS, DirectEntry_Canvass.IsOn);
            setValue(APP_SETTING_GROUP.DIRECT_ENTRY, APP_SETTING_DESCRIPTION.PO, DirectEntry_PO.IsOn);
            setValue(APP_SETTING_GROUP.DIRECT_ENTRY,  APP_SETTING_DESCRIPTION.STOCKIN, DirectEntry_Stockin.IsOn);
            setValue(APP_SETTING_GROUP.DIRECT_ENTRY,  APP_SETTING_DESCRIPTION.STOCKOUT, DirectEntry_Stockout.IsOn);
            setValue(APP_SETTING_GROUP.DIRECT_ENTRY,  APP_SETTING_DESCRIPTION.STOCK_TRANSFER, DirectEntry_Stockout.IsOn);
            setValue(APP_SETTING_GROUP.DIRECT_ENTRY,  APP_SETTING_DESCRIPTION.RECEIVED_TRANSFER, DirectEntry_Stockout.IsOn);
            setValue(APP_SETTING_GROUP.OTHER, APP_SETTING_DESCRIPTION.STOCKIN_SUPPLIER, StockInSupplierRequired.IsOn);
        }
        void setValue(APP_SETTING_GROUP APP_SETTING_GROUP, APP_SETTING_DESCRIPTION description, bool value)
        {
            var data = results.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.ToString() && x.SETTING_DESCRIPTION == description.ToString());
            if (data == null)
            {
                var item = new AppSettingsEntity() { SETTING_GROUP = APP_SETTING_GROUP, SETTING_DESCRIPTION = description, value = value };
                settings.Add(item);
            }
            else
            {
                var item = settings.FirstOrDefault(x => x.Id == data.Id);
                if (item == null) return;
                item.value = value;
            }
        }

        void setComponent()
        {
            try
            {
                approval_MRF.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP  ==   APP_SETTING_GROUP.APPROVAL && x.SETTING_DESCRIPTION ==  APP_SETTING_DESCRIPTION.MRF)?.value ?? false;
                approval_PR.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.APPROVAL && x.SETTING_DESCRIPTION ==  APP_SETTING_DESCRIPTION.PR)?.value ?? false;
                approval_Canvass.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.APPROVAL && x.SETTING_DESCRIPTION == APP_SETTING_DESCRIPTION.CANVASS)?.value ?? false;
                approval_PO.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.APPROVAL && x.SETTING_DESCRIPTION == APP_SETTING_DESCRIPTION.PO)?.value ?? false;
                approval_Stockout.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.APPROVAL && x.SETTING_DESCRIPTION == APP_SETTING_DESCRIPTION.STOCKOUT)?.value ?? false;
                approval_stockTransfer_request.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.APPROVAL && x.SETTING_DESCRIPTION == APP_SETTING_DESCRIPTION.STOCK_REQUEST)?.value ?? false;
                approval_stockTransfer.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.APPROVAL && x.SETTING_DESCRIPTION == APP_SETTING_DESCRIPTION.STOCK_TRANSFER)?.value ?? false;
                approval_ItemMaster.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.APPROVAL && x.SETTING_DESCRIPTION ==APP_SETTING_DESCRIPTION.ITEM_MASTER)?.value ?? false;
                approval_Supplier.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.APPROVAL  && x.SETTING_DESCRIPTION == APP_SETTING_DESCRIPTION.SUPPLIER)?.value ?? false;

                DirectEntry_PR.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.DIRECT_ENTRY && x.SETTING_DESCRIPTION ==  APP_SETTING_DESCRIPTION.PR)?.value ?? true;
                DirectEntry_Canvass.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.DIRECT_ENTRY && x.SETTING_DESCRIPTION == APP_SETTING_DESCRIPTION.CANVASS)?.value ?? true;
                DirectEntry_PO.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.DIRECT_ENTRY && x.SETTING_DESCRIPTION == APP_SETTING_DESCRIPTION.PO)?.value ?? true;
                DirectEntry_Stockin.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.DIRECT_ENTRY && x.SETTING_DESCRIPTION == APP_SETTING_DESCRIPTION.STOCKIN)?.value ?? true;
                DirectEntry_Stockout.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.DIRECT_ENTRY && x.SETTING_DESCRIPTION == APP_SETTING_DESCRIPTION.STOCKOUT)?.value ?? true;
                Direct_StockTransfer.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.DIRECT_ENTRY && x.SETTING_DESCRIPTION == APP_SETTING_DESCRIPTION.STOCK_TRANSFER)?.value ?? true;
                direct_transferReceiving.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP == APP_SETTING_GROUP.DIRECT_ENTRY && x.SETTING_DESCRIPTION == APP_SETTING_DESCRIPTION.RECEIVED_TRANSFER)?.value ?? true;
                StockInSupplierRequired.IsOn = settings.FirstOrDefault(x => x.SETTING_GROUP ==  APP_SETTING_GROUP.OTHER && x.SETTING_DESCRIPTION ==  APP_SETTING_DESCRIPTION.STOCKIN_SUPPLIER)?.value ?? true;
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
                
                using (var command = new UCommand())
                {
                    var schema = command.repository.GetSchema(new AppSettingsEntity());
                    var data = command.repository.Datasource($"select Id,SETTING_GROUP,SETTING_DESCRIPTION from {schema}");
                    results = data.ToList<AppSettingResult>();
                    setSettings();
                    var controller = new AppSettingsController(command);
                    Transaction.ValidateAndSaveEntities(controller, settings);
                    command.Commit();
                    DataManager.globalInfo.AppSettings = controller.FindAll(globalInfo.user().Branch.CompanyId);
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

        private void hyperlinkLabelControl1_Click(object sender, EventArgs e)
        {

        }
    }
}