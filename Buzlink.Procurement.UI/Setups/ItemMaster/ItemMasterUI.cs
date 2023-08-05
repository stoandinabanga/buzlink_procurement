using Buzlink.Extensions;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using JDAO2;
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
    public partial class ItemMasterUI : DevExpress.XtraEditors.XtraForm
    {
        private int page  = 0;
        private int take =50;
        private ItemMasterEntity selectedModel;
        public delegate void OnAddOrUpdateHandler(ItemMasterEntity supplier);
        public event OnAddOrUpdateHandler OnAddOrUpdate;


        public ItemMasterUI()
        {
            InitializeComponent();
            gridView2.BestFitColumns();
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateItem();
            frm.OnAddOrUpdate += Frm_OnAddOrUpdate;
            DisplayForms.ViewFormDialog(frm);
            searchTopWhere(page);
        }

        private void Frm_OnAddOrUpdate(ItemMasterEntity _model)
        {
           OnAddOrUpdate?.Invoke(_model);
        }

        void searchTopWhere(int page )
        {
            string fn = "";
            if (searchTextEdit.EditValue != null) fn = searchTextEdit.EditValue.ToString();
            var companyId = globalInfo.user().Branch.CompanyId;
            using (var command = new UCommand())
            {
                var controller = new ItemMasterController(command);

                if (string.IsNullOrWhiteSpace(fn))
                {
                    var res = controller.FindPage("", page, take);
                    gridControl1.DataSource = res;
                } 
                else
                {
                    var res = controller.FindPage($"CompanyId='{companyId}' and description like '%{fn.RSQ()}%' or code like '%{fn.RSQ()}%'" ,page,take);
                    gridControl1.DataSource = res;
                } 
            }
        } 

        private void barButtonItem2_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (selectedModel == null) return;
                var frm = new CreateItem(selectedModel);
                DisplayForms.ViewFormDialog(frm);
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            ExcelExporter.Export(gridControl1, "ItemMaster");
        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page = 0;
            barHeaderItem1.Caption = 1.ToString(); 
            searchTopWhere(page);
        } 
       
        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page +=take;
            barHeaderItem1.Caption =(page == 0 ? 1 : page / take + 1).ToString();
            searchTopWhere(page);
            if (gridView1.RowCount < take)
            {
                page = page - take;
                //barHeaderItem1.Caption = (int.Parse(barHeaderItem1.Caption) - 1).ToString(); 
            } 
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page -= take;
            if (page <= 0)
            {
                page = 0;
                barHeaderItem1.Caption = 1.ToString();
            }
            barHeaderItem1.Caption = (page == 0 ? 1 : page / take + 1).ToString();
            searchTopWhere(page); 
        }

        private void barButtonItem12_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page = 0;
            barHeaderItem1.Caption = 1.ToString();
            searchTopWhere(page);
        }

        private void ItemMasterUI_Load(object sender, EventArgs e)
        {
            searchTopWhere(page);
            repositoryItemSearchControl1.ButtonClick += RepositoryItemSearchControl1_ButtonClick;
            repositoryItemSearchControl1.KeyDown += RepositoryItemSearchControl1_KeyDown;
        }
        private void RepositoryItemSearchControl1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            barButtonItem12.PerformClick();
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            findDetails();
        }

        private void barButtonItem13_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (selectedModel == null)
            {
                Msg.Inform("Select Item First.");
                return;
            }
            var frm = new AddPacking(selectedModel);
            DisplayForms.ViewFormDialog(frm);

        }

        void findDetails()
        {
            try
            {
                var view = gridView1;
                selectedModel = view.GetFocusedRow() as ItemMasterEntity;
                using (var command = new UCommand())
                {
                    new ItemMasterController(command).FindDetail(selectedModel);
                }
            }
            catch (Exception ex)
            {
            }

        }
        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            findDetails();
        }

        private void gridView1_RowStyle(object sender, RowStyleEventArgs e)
        {
         try
            {
                GridView  view  = sender as GridView;
                if (e.RowHandle < 0) return;
                var status = view.GetRowCellValue(e.RowHandle, "Status").ToString();
                if(status=="For Approval" || status == "For_Approval")
                {
                    e.Appearance.BackColor = Color.Pink;
                    e.Appearance.ForeColor = Color.White;
                }
                else if (status != "Active")
                {
                    e.Appearance.BackColor = Color.Gray;
                    e.Appearance.ForeColor = Color.White;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
             var frm = new CreateBeginning(); 
             DisplayForms.ViewFormFloat(frm,this);
        }

        private void RepositoryItemSearchControl1_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            barButtonItem12.PerformClick();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            DeactivateItem();
        }
        void DeactivateItem()
        {
            if (selectedModel == null) return;
            if (!Msg.ContinueUpdating("item")) return;
            using (var command=new UCommand())
            {
                var controller = new ItemMasterController(command);
                selectedModel.Status = selectedModel.Status=="Active" ? "Deactivated" : "Active";
                controller.UpdateStatus(selectedModel);
                command.Commit();
                barButtonItem5.Caption = selectedModel.Status == "Active" ? "Deactivate" : "Activate";
            }
        }

        private void gridView1_Click(object sender, EventArgs e)
        {
            if (selectedModel == null) return;
            barButtonItem5.Caption = selectedModel.Status == "Active" ? "Deactivate" : "Activate";
        }

        private void barButtonItem16_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            page = 0;
            barHeaderItem1.Caption = 1.ToString();
            searchTopWhere(page);
        }

        private void searchTextEdit_ItemPress(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
        }
        private void gridControl1_Click(object sender, EventArgs e)
        {
        }

        private void ItemMasterUI_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.Enter)
            {
                page = 0;
                barHeaderItem1.Caption = 1.ToString();
                searchTopWhere(page);
            }
        }

        private void gridControl1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.Enter)
            {
                page = 0;
                barHeaderItem1.Caption = 1.ToString();
                searchTopWhere(page);
            }
        }
    }
}