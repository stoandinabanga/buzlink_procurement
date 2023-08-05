using Buzlink.Common.Domain;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DataManager;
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
    public partial class CreateSupplier : DevExpress.XtraEditors.XtraForm
    {
        public delegate void OnAddOrUpdateHandler(SupplierEntity supplier);
        public event OnAddOrUpdateHandler OnAddOrUpdate;

        private SupplierEntity model;
        private ENTRY_TYPE type;
        public CreateSupplier()
        {
            InitializeComponent();
            clear();
        }
        public CreateSupplier(SupplierEntity model,ENTRY_TYPE type)
        {
            InitializeComponent();
            clear();
            this.type = type;
            EnableControls();
            
            this.model = model;
            code.Text = model.Code;
            tradename.Text = model.TradeName;
           
            contactName.Text = model.ContactName;
            contactNo.Text = model.ContactNo;
            email.Text = model.Email;
            termType.Text = model.TermType;
            TermDays.EditValue = model.TermDays;
            CredtiLimit.Value = (decimal) model.CreditLimit;
            accredited.Checked = model.Accredited;
            vatType.Text = model.VatName;
            vatPercent.Value =(decimal) model.VatPercent;
            TIN.Text = model.TIN;
            SEC.Text = model.SEC;
            Reg2303.Text = model.Reg2303;
            address.Text = model.Address;

        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }
        void EnableControls()
        { 

            statuslabel.Visible = model.Status != "For Approval";
            statusToggle.Visible = model.Status != "For Approval";

            switch (type)
            {
                case ENTRY_TYPE.CREATE:
                    approvecommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    cancelcommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savecommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newcommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.EDIT:
                    approvecommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    cancelcommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    savecommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    newcommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.VIEW:
                    approvecommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    cancelcommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savecommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newcommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    break;
                case ENTRY_TYPE.APPROVAL:
                    approvecommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    cancelcommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    savecommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    newcommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    break;
                default:
                    break;

            }
        }

        void clear() {
            model = new SupplierEntity();
            type = ENTRY_TYPE.CREATE;
            EnableControls();
            tradename.Text = "";
         
            contactName.Text = "";
            contactNo.Text = "";
            email.Text = "";
            termType.Text = model.TermType;
            TermDays.EditValue = model.TermDays;
            CredtiLimit.Value = 0;
            accredited.Checked = true;
            vatType.Text = "VAT";
            vatPercent.Value = 0;
            TIN.Text = "";
            SEC.Text = "";
            Reg2303.Text = "";
            address.Text = "";
            cancelcommand.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            using (var command=new UCommand())
            {
                var controller = new SupplierController(command);
                code.Text = controller.getCode();
            }
        }

        void save()
        { 
            try
            {
                if (!dxValidationProvider1.Validate()) return;
                if (!Msg.ContinueSaving()) return;
                if (string.IsNullOrWhiteSpace(model.Id))
                {
                    var app = AppSettingsManager.GetAppSettingsValue(AppSettingRole.APPROVAL_SUPPLIER.GROUP, AppSettingRole.APPROVAL_SUPPLIER.DESCRIPTION);
                    if (app)  model.Status = "For Approval";
                }
                model.Code = code.Text;
                model.TradeName = tradename.Text;
                model.BusinessName = model.TradeName;
              
                model.ContactName = contactName.Text;
                model.ContactNo = contactNo.Text;
                model.Email = email.Text;
                model.TermType = termType.Text;
                model.TermDays = (int)TermDays.Value;
                model.CreditLimit = (double)CredtiLimit.Value;
                model.Accredited = accredited.Checked;
                model.VatName = vatType.Text;
                model.VatPercent = (double)vatPercent.Value;
                model.TIN = TIN.Text;
                model.SEC = SEC.Text;
                model.Reg2303 = Reg2303.Text;
                model.Address = address.Text;

                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new SupplierController(command), model);
                    if (command.Commit())
                    {
                        OnAddOrUpdate?.Invoke(model);
                        new ProcurementDataManager().LoadSupplier(command.context);
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }

        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            clear();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            cancel();
        }

        void cancel()
        {
            try
            {
                if (!Msg.ContinueCancelling()) return;
                using (var command = new UCommand())
                {
                    var controller = new SupplierController(command);
                    model.Status = "Cancelled";
                    controller.UpdateStatus(model);
                    if (command.Commit()) clear();
                }
            }
            catch (Exception ex)
            {
            }
        }

        void approve()
        {
            try
            {
                if (!Msg.ContinueCancelling()) return;
                using (var command = new UCommand())
                {
                    var controller = new SupplierController(command);
                    model.Status = "Active";
                    controller.UpdateStatus(model);
                    if (command.Commit()) clear();
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void CreateSupplier_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{TAB}");
        }

        private void approvecommand_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            approve();
        }
    }
}