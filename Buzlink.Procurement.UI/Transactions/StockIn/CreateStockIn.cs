using Buzlink.Procurement.Business;
using Buzlink.Procurement.Domain;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.BandedGrid;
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
    public partial class CreateStockIn : DevExpress.XtraEditors.XtraForm
    {
        private StockInEntity model;
        private DynamicUoMRepoManager uomManager;

        public CreateStockIn()
        {
            InitializeComponent();
            Clear();
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
        }
        public CreateStockIn(StockInEntity model)
        {
            Clear();
            this.model = model;
            uomManager = new DynamicUoMRepoManager();
            uomManager.UoMSelectedItemChangedEvent += UomManager_UoMSelectedItemChangedEvent;
        }

        private void UomManager_UoMSelectedItemChangedEvent(Domain.PackingEntity packing, Domain.PackingEntity basePacking, Repository.IEntity row)
        {
            try
            {
                var detail = row as PurchaseRequestDetailEntity;
                detail.BaseUoM = basePacking.UoM;
                detail.ConversionFactor = packing.Qty;
                detail.Converted = UnitConverter.ToBase(detail.Qty, packing.Qty);
            }
            catch (Exception ex)
            {
            }
        }

        private void checkEdit3_CheckedChanged(object sender, EventArgs e)
        { 
        }

        private void directOption_CheckedChanged(object sender, EventArgs e)
        {
            if (directOption.Checked)
            {
                bandedGridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
                gridBand1.Visible = !directOption.Checked;
            }
            else
            {
                gridBand1.Visible = directOption.Checked;
                bandedGridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None;
                //TODO clear Grid
            }
        }

        private void bandedGridView1_CustomRowCellEdit(object sender, DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventArgs e)
        {
            try
            {
                BandedGridView view = sender as BandedGridView;
                if (e.Column.FieldName ==  nameof(StockInDetailEntity.ItemId))
                {
                    string ItemId = (string)view.GetRowCellValue(e.RowHandle, "ItemId");
                    e.RepositoryItem = uomManager.FindRepo(ItemId);
                }
                else if (e.Column.FieldName == nameof(StockInDetailEntity.ReceivedQty))
                {
                    var detail = view.GetFocusedRow() as StockInDetailEntity;
                    if (detail == null) return;
                    detail.Converted = UnitConverter.ToBase(detail.ReceivedQty, detail.ConversionFactor);
                }
            }
            catch (Exception ex)
            {
            }
        }



        void Clear()
        {
            model = new StockInEntity();

        }

    } 
}