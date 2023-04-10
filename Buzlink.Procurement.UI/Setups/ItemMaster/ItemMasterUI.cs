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
        private int pageindex= 0, limit=60;
        private ItemMasterEntity selectedModel;

        public ItemMasterUI()
        {
            InitializeComponent();
            gridView2.BestFitColumns();
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var frm = new CreateItem();
            DisplayForms.ViewFormDialog(frm);
            searchTopWhere();
        }

        void searchTopWhere(bool all=false)
        {
            string fn = "";
            if (barEditItem1.EditValue != null)  fn = barEditItem1.EditValue.ToString();

            using (var command=new UCommand())
            {
                if (all)
                {
                    var res =  command.repository.FindAll<ItemMasterEntity>("", "");
                    gridControl1.DataSource = res;
                }
                else if (string.IsNullOrWhiteSpace(fn))
                {
                    var res = command.repository.Where<ItemMasterEntity>(pageindex, limit,"","", "");
                    gridControl1.DataSource = res;
                }
                else
                {
                    var res = command.repository.Where<ItemMasterEntity>(pageindex, limit, $" description like '%{fn.RSQ()}%' or code like '%{fn.RSQ()}%'", "", "");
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
            searchTopWhere();
        } 
       
        private void barButtonItem7_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            pageindex += limit;
            barHeaderItem1.Caption = pageindex - limit + 1 + "-" + pageindex + "";
            searchTopWhere();
        }

        private void barButtonItem6_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            pageindex -= limit;
            barHeaderItem1.Caption = pageindex - limit + 1 + "-" + pageindex + "";
            searchTopWhere();
        }

        private void barButtonItem12_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        { 
            searchTopWhere(true);
        }

        private void ItemMasterUI_Load(object sender, EventArgs e)
        {
            barHeaderItem1.Caption = 1 + "-" + limit.ToString();
            searchTopWhere();
            repositoryItemSearchControl1.ButtonClick += RepositoryItemSearchControl1_ButtonClick;
            repositoryItemSearchControl1.KeyDown += RepositoryItemSearchControl1_KeyDown;
        }
        private void RepositoryItemSearchControl1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            searchTopWhere();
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
            searchTopWhere();
        }
    }
}