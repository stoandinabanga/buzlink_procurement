using Auth.Business;
using Auth.Domain;
using Buzlink.Common.Domain;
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
    public partial class CreateSignatory : DevExpress.XtraEditors.XtraForm
    {
        private SignatoryEntity model;
        public CreateSignatory()
        {
            InitializeComponent();
            clear();
        }
        public CreateSignatory(SignatoryEntity model)
        {
            InitializeComponent();
            clear();
            barButtonItem5.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.model = model;
            transType.Text = model.TransType;
            userLk.EditValue = model.SignatoryUserId;
            toggleSwitch1.IsOn = model.Status == "Active";
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }

        void clear() {
            model = new  SignatoryEntity();
            userLk.EditValue = null;
            barButtonItem5.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            toggleSwitch1.IsOn = true;
            using (var command=new UCommand())
            {
                var controller = new UserController(command);
                userLk.Properties.DataSource = controller.FindAllActive();
            }
        }
        void save()
        { 
            try
            {
                if (!dxValidationProvider1.Validate()) return;
                if (!Msg.ContinueSaving()) return;
                var user = userLk.GetSelectedDataRow() as User;
                if (user==null)
                {
                    Msg.Critical("select signatory first");
                    return;
                }

                model.TransType =transType.Text;
                model.SignatoryUserId = user.Id;
                model.FullName = user.FullName;
                model.Position = user.Position;
                model.Status = toggleSwitch1.IsOn ? "Active" : "Cancelled";
                using (var command = new UCommand())
                {
                    Transaction.ValidateAndSaveEntity(new SignatoryController(command), model);
                    if (command.Commit()) clear(); 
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
            Cancel();
        }
        void Cancel()
        {
            try
            {
                if (!Msg.ContinueCancelling()) return;
                using (var command = new UCommand())
                {
                    var controller = new SignatoryController(command);
                    model.Status = "Cancelled";
                    Transaction.ValidateAndSaveEntity(controller, model);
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

        private void CreateSignatory_Load(object sender, EventArgs e)
        {

        }
    }
}