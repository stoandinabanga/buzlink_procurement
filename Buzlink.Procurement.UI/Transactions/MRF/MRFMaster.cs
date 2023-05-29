using Buzlink.Common.Domain;
using Buzlink.Extensions;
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
    public partial class MRFMaster : DevExpress.XtraEditors.XtraForm
    {
        private int take = 50;
        private int page = 0;
        public MRFMaster()
        {
            InitializeComponent();
        }
        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateMRF();
            DisplayForms.ViewFormFloat(frm);
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page = 0;
            loadData();
        }
        void loadData()
        {
            using (var command=new UCommand())
            {
                gridControl1.DataSource = new  MaterialRequestController(command).FindPage($" branchId='{branchComponent1.BranchId}' and Date(TransDate) between '{filterComponent1.FromDate.ToMysqlDate()}' and '{filterComponent1.ToDate.ToMysqlDate()}'",page,take,"TransDate desc");
            }
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var pr = bandedGridView1.GetFocusedRow() as  MaterialRequestEntity;
                loadItems(pr);
                var frm = new CreateMRF(pr, pr.Status == "For Approval" ? ENTRY_TYPE.EDIT : ENTRY_TYPE.VIEW); 
                DisplayForms.ViewFormFloat(frm);
            }
            catch (Exception ex)
            {
            }
        }

        private void bandedGridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            var pr = bandedGridView1.GetFocusedRow() as MaterialRequestEntity;
            loadItems(pr);
        }

        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            var pr = bandedGridView1.GetFocusedRow() as MaterialRequestEntity;
            loadItems(pr);
        } 
       void  loadItems(MaterialRequestEntity prmodel)
        {
            try
            {
                if (prmodel == null) return;
                enableControls(prmodel);
                using (var command = new UCommand())
                {
                    var controller = new MaterialRequestController(command);
                    prmodel.Items = new BindingList<MaterialRequestDetailEntity>(controller.FindDetail(prmodel.Id));
                }
            }
            catch (Exception )
            {
            }
        }

        void enableControls(MaterialRequestEntity model)
        {
            var app = AppSettingsManager.GetAppSettingsValue(AppSettingRole.APPROVAL_MRF.GROUP , AppSettingRole.APPROVAL_MRF.DESCRIPTION);
            if (model == null) return;
            //approvalMenu.Visibility =  app   ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
            approvalMenu.Enabled = model.Status == "For Approval";
            cancelmenu.Enabled = model.Status == "For Approval";
            editMenu.Caption = model.Status == "For Approval" ? "Edit" : "View";
            if (!app) approvalMenu.Caption = "Lock";
        }
        private void PRMaster_Load(object sender, EventArgs e)
        {
            gridView2.BestFitColumns();
            gridView2.OptionsView.ColumnAutoWidth = false;
            branchComponent1.Datasource = globalInfo.user().Branches;
            loadData();
        
        }
        private void gridControl1_Click(object sender, EventArgs e)
        {
        }

        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var app = AppSettingsManager.GetAppSettingsValue(AppSettingRole.APPROVAL_MRF.GROUP, AppSettingRole.APPROVAL_MRF.DESCRIPTION);
            if (app) Approve();
            else Lock();
            loadData();
        }

        void Approve()
        {
            try
            {
                var pr = bandedGridView1.GetFocusedRow() as MaterialRequestEntity;
                var canApproved = CommonFunctions.CanSigned(SignatoryTypes.MRF, pr.BranchId);
                if (!canApproved)
                {
                    Msg.Critical("You are not allowed to approve");
                    return;
                }
                loadItems(pr);
                var frm = new CreateMRF(pr, ENTRY_TYPE.APPROVAL);
                DisplayForms.ViewFormFloat(frm);
            }
            catch (Exception)
            {
            }
        }
        void Lock()
        {
            var pr = bandedGridView1.GetFocusedRow() as MaterialRequestEntity;
            if (pr == null) return;
            if (!Msg.ContinueLocking()) return;
            using (var command = new UCommand())
            {
                pr.Status = "Locked";
                Transaction.ValidateAndSaveEntity(new MaterialRequestController(command), pr);
                command.Commit();
            }
            enableControls(pr);
        }
        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            print();
        }
        void print()
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as MaterialRequestEntity;
                loadItems(model);
                var rpt = new MRFRpt();
                rpt.DataSource = new List<MaterialRequestEntity>() { model };
                Printer.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            ExcelExporter.Export(gridControl1,"MRF");
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            cancel();
        }
        void cancel()
        {
            var pr = bandedGridView1.GetFocusedRow() as MaterialRequestEntity;
            if (pr == null) return;
            if (!Msg.ContinueCancelling()) return;
            using (var command=new UCommand())
            {
                pr.Status = "Cancelled";
                Transaction.ValidateAndSaveEntity(new MaterialRequestController(command), pr);
                command.Commit();
            }
            enableControls(pr);
        }

        

        private void bandedGridView1_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {

            

        }

        private void bandedGridView1_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            try
            {
                if (e.Column.FieldName != "Status" || e.RowHandle<0) return;
                var status = e.CellValue;
                switch (status)
                {
                    case "Approved":
                        e.Appearance.ForeColor = Color.Green;
                        break;
                    case "Cancelled":
                        e.Appearance.ForeColor = Color.IndianRed;
                        break;
                    case "Declined":
                        e.Appearance.ForeColor = Color.Red;
                        break;
                    default:
                        break;
                }
            }
            catch (Exception)
            {
            }
        }

        private void branchComponent1_Load(object sender, EventArgs e)
        {

        }

        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page -= take;
            if (page < 0) page = 0;
            loadData();
            barHeaderItem1.Caption = (page + 1).ToString();
        }

        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page += take;
            if (page < 0) page = 0;
            loadData();
            if (bandedGridView1.RowCount < take)
            {
                page -= take;
            }
            barHeaderItem1.Caption = (page + 1).ToString();
        }

        private void filterComponent1_OnFilterChange(DateRange range)
        {
            loadData();
        }
         

        private void branchComponent1_OnBrachSelection(BranchEntity branch, bool all)
        {
            loadData();
        }
    }
}