using Buzlink.Common.Domain;
using Buzlink.Extensions;
using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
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
    public partial class CreateBeginning : DevExpress.XtraEditors.XtraForm
    {
        private DynamicUoMRepoManager uomManager;
        private BindingList<BeginningEntity> items;

        

        public CreateBeginning()
        {
            InitializeComponent();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
            branch.Properties.DataSource = globalInfo.Branches();
            branch.Enabled = true;
            branch.EditValue = globalInfo.user().Branch.Id;
        }

        void initializedData()
        {
            try
            {
                //repoItemCode.DataSource = globalInfo.Items();
                //repoItemDescription.DataSource = globalInfo.Items();
                
                 
            }
            catch (Exception ex)
            {
            }
        }
        private void UomManager_UoMSelectedItemChangedEvent(Domain.PackingEntity packing, Domain.PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as BeginningEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
                detail.Converted = UnitConverter.ToBase(detail.Qty, packing.Qty);
            }
            catch (Exception ex)
            {
            }
        }
        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName != "Qty") return;
            var detail = gridView1.GetFocusedRow() as BeginningEntity;
            detail.Converted = UnitConverter.ToBase(detail.Qty, detail.ConversionFactor);
        }

        private void Beginning_Load(object sender, EventArgs e)
        {

        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        void save()
        {
            gridView1.EndEdit();
            if (items.Count == 0) return;
            foreach (var item in items)
            {
                item.branchId = branch.EditValue.ToStringObject();
            }
            using (var command=new UCommand())
            {
                var controller = new BeginningController(command);
                Transaction.ValidateAndSaveEntities(controller, items.ToList());
                if (command.Commit())
                {
                   
                }  
            }
        }
        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }

        void findData()
        {

            using (var command=new UCommand())
            {
                var controller = new BeginningController(command);
                items = new BindingList<BeginningEntity>(controller.FindByBranch(branch.EditValue.ToStringObject()));
                gridControl1.DataSource = items;
            }
        }
        private void branch_EditValueChanged(object sender, EventArgs e)
        {
            findData();
        }

        private void gridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            try
            {
                GridView view = sender as GridView;
                if (e.Column.FieldName == "Unit")
                {
                    string ItemId = (string)view.GetRowCellValue(e.RowHandle, "ItemId");
                    e.RepositoryItem = uomManager.FindRepo(ItemId);
                }
                else if (e.Column.FieldName == "Qty")
                {
                    var detail = view.GetFocusedRow() as  BeginningEntity;
                    if (detail == null) return;
                    detail.Converted = UnitConverter.ToBase(detail.Qty, detail.ConversionFactor);
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void barButtonItem4_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            findData();
        }
    }
}