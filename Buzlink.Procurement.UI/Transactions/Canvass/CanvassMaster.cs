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
    public partial class CanvassMaster : DevExpress.XtraEditors.XtraForm
    {
        private int take = 50;
        private int page = 0;
        public CanvassMaster()
        {
            InitializeComponent();
        }

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var canvass = new CreateCanvass();
            DisplayForms.ViewFormFloat(canvass);
            loadData();
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page = 0;
            loadData();
        }

        void loadData()
        {
            using (var command = new UCommand())
            {
                gridControl1.DataSource = new CanvassController(command).FindPage($" branchId='{branchComponent1.BranchId}' and Date(TransDate) between '{filterComponent1.FromDate.ToMysqlDate()}' and '{filterComponent1.ToDate.ToMysqlDate()}'", page, take, "TransDate desc");
            }
        }

        private void bandedGridView1_ColumnPositionChanged(object sender, EventArgs e)
        {
            //bandedGridView1.SaveGridLayout("canvass");
        }

        private void barButtonItem15_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //bandedGridView1.RestoreGridLayout("origcanvass");
            //"".RemoveRegistryDeleteSubKeyTree("origcanvass");
            //"".RemoveRegistryDeleteSubKeyTree("canvass");
        }

        private void CanvassMaster_Load(object sender, EventArgs e)
        {
            branchComponent1.Datasource = globalInfo.user().Branches;
            //bandedGridView1.SaveGridLayout("origcanvass");
            //bandedGridView1.RestoreGridLayout("canvass");
            loadData();
        }

        private void bandedGridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            bandedGridView1.CollapseAllDetails();
            var pr = bandedGridView1.GetFocusedRow() as CanvassEntity;
            loadItems(pr);
        }

        private void bandedGridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            var pr = bandedGridView1.GetFocusedRow() as CanvassEntity;
            loadItems(pr);
        }
        void enableControls(CanvassEntity model)
        {

            var app = AppSettingsManager.GetAppSettingsValue("APPROVAL", "CANVASS");
            if (model == null) return;
            //approvalMenu.Visibility =  app   ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never;
            approvalMenu.Enabled = model.Status == "For Approval";
            editMenu.Caption = model.Status == "For Awarding" ? "Edit" : "View";
            if (!app) approvalMenu.Caption = "Lock";

        }
        void loadItems(CanvassEntity model)
        {
            enableControls(model);
            using (var command = new UCommand())
            {
                var controller = new CanvassController(command);
                model = controller.FindDetails(model);
                if (model == null) return;
                IS1.Caption = model.Supplier1Name;
                IS2.Caption = model.Supplier2Name;
                IS3.Caption = model.Supplier3Name;
               
                AS1.Caption = model.Supplier1Name;
                AS2.Caption = model.Supplier2Name;
                AS3.Caption = model.Supplier3Name;

                IS1.Visible = !string.IsNullOrWhiteSpace(model.Supplier1Id);
                IS2.Visible = !string.IsNullOrWhiteSpace(model.Supplier2Id);
                IS3.Visible = !string.IsNullOrWhiteSpace(model.Supplier3Id);

                AS1.Visible = !string.IsNullOrWhiteSpace(model.Supplier1Id);
                AS2.Visible = !string.IsNullOrWhiteSpace(model.Supplier2Id);
                AS3.Visible = !string.IsNullOrWhiteSpace(model.Supplier3Id);

            }
        }

        private void bandedGridView3_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            try
            {
                if (e.Column.FieldName == "Supplier1Awarded" && (double)e.CellValue > 0)
                {
                    e.Appearance.BackColor = Color.FromArgb(31, 166, 187);
                    e.Appearance.ForeColor = Color.White;
                    e.Appearance.Font = new Font(e.Appearance.Font.FontFamily, e.Appearance.Font.Size, FontStyle.Bold);
                }
                else if (e.Column.FieldName == "Supplier2Awarded" && (double)e.CellValue > 0)
                {
                    e.Appearance.BackColor = Color.FromArgb(31, 166, 187);
                    e.Appearance.ForeColor = Color.White;
                }

                else if (e.Column.FieldName == "Supplier3Awarded" && (double)e.CellValue > 0)
                {
                    e.Appearance.BackColor = Color.FromArgb(31, 166, 187);
                    e.Appearance.ForeColor = Color.White;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void bandedGridView1_MasterRowExpanded(object sender, DevExpress.XtraGrid.Views.Grid.CustomMasterRowEventArgs e)
        {
        }

        private void bandedGridView1_MasterRowExpanding(object sender, DevExpress.XtraGrid.Views.Grid.MasterRowCanExpandEventArgs e)
        {
            bandedGridView1.CollapseAllDetails();
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                var pr = bandedGridView1.GetFocusedRow() as CanvassEntity;
                int handler = bandedGridView1.FocusedRowHandle;
                loadItems(pr);
                var frm = new CreateCanvass(pr, pr.Status == "For Awarding" ? ENTRY_TYPE.EDIT : ENTRY_TYPE.VIEW);
                DisplayForms.ViewFormFloat(frm);
                loadData();
                bandedGridView1.FocusedRowHandle = handler;
            }
            catch (Exception ex)
            {
            } 
        }

        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (bandedGridView1.RowCount == 0) return;
            int handler = bandedGridView1.FocusedRowHandle;
            var model = bandedGridView1.GetFocusedRow() as CanvassEntity;
            if (model == null) return;
            if(DisplayForms.ViewFormDialog(new CanvassAwarding(model)) == DialogResult.OK)
            {
                loadData();
                bandedGridView1.FocusedRowHandle = handler;
            }

        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            print();
        }
        void print()
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as CanvassEntity;
                loadItems(model);
                var rpt = new CanvassRpt();
                rpt.DataSource = new List<CanvassEntity>() { model };
                Printer.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem16_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            printQoute();
        }
        void printQoute()
        {
            try
            {
                var model = bandedGridView1.GetFocusedRow() as CanvassEntity;
                loadItems(model);
                var rpt = new CanvassBlankRpt();
                rpt.DataSource = new List<CanvassEntity>() { model };
                Printer.PrintReport(rpt);
            }
            catch (Exception ex)
            {
            }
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
                    case "For Approval":
                        e.Appearance.ForeColor = Color.DeepSkyBlue;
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

        private void approvalmenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var app = AppSettingsManager.GetAppSettingsValue("APPROVAL", "CANVASS");
            if (app) Approve();
            else Lock();
            loadData();
        }
        void Approve()
        {
            try
            {
                var pr = bandedGridView1.GetFocusedRow() as CanvassEntity;
                var canApproved = CommonFunctions.CanSigned(SignatoryTypes.Canvass, pr.BranchId);
                if (!canApproved)
                {
                    Msg.Critical("You are not allowed to approve");
                    return;
                }
                loadItems(pr);
                var frm = new CreateCanvass(pr, ENTRY_TYPE.APPROVAL);
                DisplayForms.ViewFormFloat(frm);
            }
            catch (Exception)
            {
            }
        }
        void Lock()
        {
            var pr = bandedGridView1.GetFocusedRow() as CanvassEntity;
            if (pr == null) return;
            if (!Msg.ContinueLocking()) return;
            using (var command = new UCommand())
            {
                pr.Status = "Locked";
                Transaction.ValidateAndSaveEntity(new CanvassController(command), pr);
                command.Commit();
            }
            enableControls(pr);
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

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            cancel();
        }
        void cancel()
        {
            if (!Msg.ContinueCancelling()) return;
            var model = bandedGridView1.GetFocusedRow() as CanvassEntity;
            using (var command = new UCommand())
            {
                var controller = new CanvassController(command);
                model.Status = "Cancelled";
                Transaction.ValidateAndSaveEntity(controller, model);
                command.Commit();
            }
            enableControls(model);
        }
    }
}