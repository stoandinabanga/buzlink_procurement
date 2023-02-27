using Auth.Business;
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
    public partial class CreateCanvass : DevExpress.XtraEditors.XtraForm
    {
        private CanvassEntity model;
        private BranchController branchController = new BranchController(new UCommand());
        private CanvassController controller = new CanvassController(new UCommand());
        private ItemMasterController itemController = new ItemMasterController(new UCommand());
        private UserController userController = new UserController(new UCommand());

        public CreateCanvass()
        {
            InitializeComponent();
        }
         
        public CreateCanvass(CanvassEntity model)
        {
            try
            {
                InitializeComponent();
                clear();
                this.model = model;
                transDate.DateTime = model.TransDate;
                reference.Text = model.Reference;
                branch.EditValue = model.BranchId;
                remarks.Text = model.Remarks;
                gridControl1.DataSource = new BindingList<CanvassDetailEntity>(model.Items);

                preparedBy.Text = model.PreparedBy;
                preparedPosition.Text = model.PreparedPosition;
                preparedDate.DateTime = model.PreparedDate;

                approvername.EditValue = model.ApprovedById;
                approverposition.Text = model.ApprovedPosition;
                approverDate.DateTime = model.ApprovedDate;

                if (model.Status == "Approved")
                {
                    approvername.Enabled = false;
                    approverposition.Enabled = false;
                }

            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //clear and browse PR
            clear();
        }
        void clear()
        {
            model = new CanvassEntity();
            gridControl1.DataSource = new BindingList<CanvassDetailEntity>(model.Items);
            branch.EditValue = "";
            prReference.Text = "";

            reference.EditValue = generateReference();
            transDate.DateTime = DateTime.Today;
            remarks.Text = "";


            preparedBy.Text = globalInfo.user.FullName;
            preparedPosition.Text = globalInfo.user.Position;
            preparedDate.DateTime = DateTime.Today;

            userController = new UserController(new UCommand());

            approvername.Properties.DataSource = userController.FindAllByStatus();
            approverDate.DateTime = DateTime.Today;

            approvername.Enabled = true;
            approverposition.Enabled = true;

        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }
        void save()
        {
            try
            {
                gridView1.CloseEditor();
                gridView1.UpdateCurrentRow();
                if (!Msg.ContinueSaving()) return;
                model.Reference = reference.Text;
                model.TransDate = transDate.DateTime;
                model.BranchId = (string)branch.EditValue;
                model.PRId = (string)reference.EditValue;
                model.Remarks = remarks.Text;

                model.PreparedBy = globalInfo.user.FullName;
                model.PreparedPosition = globalInfo.user.Position;
                model.PreparedDate = preparedDate.DateTime;
                model.PreparedById = globalInfo.user.Id;

                if (approvername.ItemIndex > -1 && model.Status == "For Approval")
                {
                    model.ApprovedBy = approvername.Text;
                    model.ApprovedPosition = approverposition.Text;
                    model.ApprovedDate = approverDate.DateTime;
                    model.ApprovedById = (string)approvername.EditValue;
                }

                using (var command = new UCommand())
                {
                    var controller = new PurchaseRequestController(command);
                    controller.AddOrUpdate(model);
                    command.repository.Delete<CanvassDetailEntity>($"PRId='{model.Id}'");

                    foreach (var item in model.Items)
                    {
                        item.cat = DateTime.MinValue;
                        item.CanvassId = model.Id;
                        command.repository.AddOrUpdate(item);
                    }
                    if (command.Commit()) clear();

                }
            }
            catch (Exception ex)
            {
                Msg.Error(ex);
            }
        }
        string generateReference()
        {
            return "CS23-00001";
        }


        private void CreateCanvass_Load(object sender, EventArgs e)
        {

        }

        private void barButtonItem17_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new BrowsePR();
            if( DisplayForms.ViewFormDialog(frm) ==DialogResult.OK)
            {

            }
        }
    }
}