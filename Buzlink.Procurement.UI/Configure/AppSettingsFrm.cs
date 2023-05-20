using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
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
        public AppSettingsFrm()
        {
            InitializeComponent(); 
            setComponent();
        }
        void setSettings()
        {
            settings = new List<AppSettingsEntity>();
            setValue("APPROVAL", "MRF", approval_MRF.IsOn);
            setValue("APPROVAL", "PR", approval_PR.IsOn);
            setValue("APPROVAL", "CANVASS", approval_Canvass.IsOn);
            setValue("APPROVAL", "PO", approval_PO.IsOn);
            setValue("APPROVAL", "STOCKOUT", approval_Stockout.IsOn);
            setValue("APPROVAL", "STOCK_REQUEST", approval_Stockout.IsOn);
            setValue("APPROVAL", "STOCK_TRANSFER", approval_Stockout.IsOn);
            setValue("APPROVAL", "ITEM_MASTER", approval_ItemMaster.IsOn);
            setValue("APPROVAL", "SUPPLIER", approval_Supplier.IsOn);
          
            setValue("DIRECT_ENTRY", "PR", DirectEntry_PR.IsOn);
            setValue("DIRECT_ENTRY" , "CANVASS", DirectEntry_Canvass.IsOn);
            setValue("DIRECT_ENTRY" , "PO", DirectEntry_PO.IsOn);
            setValue("DIRECT_ENTRY" , "STOCKIN", DirectEntry_Stockin.IsOn);
            setValue("DIRECT_ENTRY" , "STOCKOUT", DirectEntry_Stockout.IsOn);
            setValue("DIRECT_ENTRY" , "STOCK_TRANSFER", DirectEntry_Stockout.IsOn);
            setValue("DIRECT_ENTRY", "RECEIVED_TRANSFER", DirectEntry_Stockout.IsOn);
            setValue("OTHER", "STOCKIN_SUPPLIER", StockInSupplierRequired.IsOn);
        }
        void setValue(string APP_SETTING_GROUP, string description, bool value)
        {
            var item = new AppSettingsEntity() { SETTING_GROUP = APP_SETTING_GROUP, SETTING_DESCRIPTION = description, value = value };
            item.CompanyId = globalInfo.user().Branch.CompanyId;
            settings.Add(item);
        }

        void setComponent()
        {
            try
            {
                this.settings = globalInfo.AppSettings().ToList();
                approval_MRF.IsOn = getValue("APPROVAL", "MRF"); 
                approval_PR.IsOn = getValue("APPROVAL", "PR");  
                approval_Canvass.IsOn = getValue("APPROVAL", "CANVASS"); 
                approval_PO.IsOn = getValue("APPROVAL", "PO"); 
                approval_Stockout.IsOn = getValue("APPROVAL", "STOCKOUT");    
                approval_stockTransfer_request.IsOn = getValue("APPROVAL", "STOCK_REQUEST");  
                approval_stockTransfer.IsOn = getValue("APPROVAL", "STOCK_TRANSFER");    
                approval_ItemMaster.IsOn = getValue("APPROVAL", "ITEM_MASTER"); 
                approval_Supplier.IsOn = getValue("APPROVAL", "SUPPLIER");   
                DirectEntry_PR.IsOn = getValue("DIRECT_ENTRY", "PR");  
                DirectEntry_Canvass.IsOn = getValue("DIRECT_ENTRY", "CANVASS"); 
                DirectEntry_PO.IsOn = getValue("DIRECT_ENTRY", "PO");    
                DirectEntry_Stockin.IsOn = getValue("DIRECT_ENTRY", "STOCKIN");   
                DirectEntry_Stockout.IsOn = getValue("DIRECT_ENTRY", "STOCKOUT");   
                Direct_StockTransfer.IsOn = getValue("DIRECT_ENTRY", "STOCK_TRANSFER");   
                direct_transferReceiving.IsOn = getValue("DIRECT_ENTRY", "RECEIVED_TRANSFER");   
                StockInSupplierRequired.IsOn = getValue("OTHER", "STOCKIN_SUPPLIER");

                using (var command=new UCommand())
                {
                    var printNamecontroller = new PrintableNameController(command);
                    var ee = printNamecontroller.FindOne("PO");
                    if (ee == null) approvername.Tag = "";
                    else
                    {
                        approvername.Tag = ee.Id;
                        approvername.Text = ee.FullName;
                        approverPosition.Text = ee.Position;
                    }
                }

            } 
            catch (Exception ex)
            {
            }
        }
        bool getValue(string group,string description)
        { 
            return settings.Where(x => x.SETTING_GROUP == group && x.SETTING_DESCRIPTION == description).FirstOrDefault().value ;
        }
        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Save();
        }
        void Save()
        {
            try
            {
                if (!Msg.ContinueSaving()) return;

                var po = new PrintableNameEntity();
                po.Type = "PO";
                po.Id = string.IsNullOrWhiteSpace(approvername.Tag.ToString()) ? "" : approvername.Tag.ToString();
                po.FullName = approvername.Text;
                po.Position = approverPosition.Text;

                using (var command = new UCommand())
                {
                    setSettings();
                    var controller = new AppSettingsController(command);
                    var printNamecontroller = new PrintableNameController(command);
                    Transaction.ValidateAndSaveEntities(controller, settings);
                    Transaction.ValidateAndSaveEntity(printNamecontroller, po);
                    command.Commit(); 
                }
                DataManager.globalInfo.AppSettings = settings;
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

        private void AppSettingsFrm_Load(object sender, EventArgs e)
        {

        }
    }
}