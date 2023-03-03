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
    public partial class CreateCanvass : DevExpress.XtraEditors.XtraForm
    {
        private CanvassEntity model;
        private List<CanvassSupplierDto> suppliers;
        private ItemMasterController itemController = new ItemMasterController(new UCommand());
        public CreateCanvass()
        {
            InitializeComponent();
            clear(); 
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
                GridControl3.DataSource = new BindingList<CanvassDetailEntity>(model.Items);


                preparedBy.Text = model.PreparedBy;
                preparedPosition.Text = model.PreparedPosition;
                preparedDate.DateTime = model.PreparedDate;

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
        void InitData()
        {
            using (var command = new UCommand())
            {
                branch.Properties.DataSource = new BranchController(command).FindActive();
            }
        }

        void clear()
        {
            suppliers = new List<CanvassSupplierDto>();
            model = new CanvassEntity();
            GridControl3.DataSource = new BindingList<CanvassDetailEntity>(model.Items);
            InitData();
            branch.EditValue = "";
            prReference.Text = "";

            reference.EditValue = generateReference();
            transDate.DateTime = DateTime.Today;
            remarks.Text = "";

            preparedBy.Text = globalInfo.user.FullName;
            preparedPosition.Text = globalInfo.user.Position;
            preparedDate.DateTime = DateTime.Today;
        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            save();
        }
        void save()
        {
            try
            {
                BandedGridView1.EndEdit();
                if (!Msg.ContinueSaving()) return;
                model.Reference = reference.Text;
                model.TransDate = transDate.DateTime;
                model.BranchId = (string)branch.EditValue;
                model.Remarks = remarks.Text;

                 

                model.PreparedBy = globalInfo.user.FullName;
                model.PreparedPosition = globalInfo.user.Position;
                model.PreparedDate = preparedDate.DateTime;
                model.PreparedById = globalInfo.user.Id;

                using (var command = new UCommand())
                {
                    new CanvassController(command).ValidateAndSave(model);
                    command.repository.Delete<CanvassDetailEntity>($"CanvassId='{model.Id}'");
                    foreach (var item in model.Items)
                    {
                        item.CanvassId = model.Id;
                        command.repository.Add(item);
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
            InitData();
        }

        private void barButtonItem17_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            browsePR();
        }

        void browsePR()
        {
            var frm = new BrowsePR();
            if (DisplayForms.ViewFormDialog(frm) == DialogResult.OK)
            {
                if (frm?.model == null || frm?.model?.Items==null) return;
                var prmodel = frm.model;
                prReference.Text = prmodel.Reference;
                prDate.DateTime = prmodel.TransDate;
                branch.EditValue = prmodel.BranchId;
                remarks.Text = prmodel.Remarks;


                model.PRId = prmodel.Id;
                model.PRReference = prmodel.Reference;
                model.PRTransDate = prmodel.TransDate;
                model.BranchId=  prmodel.BranchId;

                model.MRFId = prmodel.MRFId;
                model.MRFReference = prmodel.MRFReference;
                model.MRFTransDate = prmodel.MRFTransDate;

                prmodel.Items.ForEach(item =>
                {
                    model.Items.Add(new CanvassDetailEntity
                    {
                            ItemId=item.ItemId,
                            ItemCode=item.ItemCode,
                            ItemName=item.ItemName,
                            Qty=item.Qty,
                            UoM=item.UoM,
                            BaseUoM = item.BaseUoM,
                            ConversionFactor = item.ConversionFactor,
                            Converted = item.Converted,
                            PPU1=0,
                            PPU2 = 0,
                            PPU3 = 0,
                            Total1 = 0,
                            Total2 = 0,
                            Total3 = 0,
                    });
                });
                BandedGridView1.RefreshData();
            }
        }
        private void prReference_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            browsePR();
        }
 

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            var frm=new CanvassSupplierSelection(suppliers);
            frm.SupplierSelectionOkEvent += Frm_SupplierSelectionOkEvent;
            DisplayForms.ViewFormDialog(frm);
        }

        private void Frm_SupplierSelectionOkEvent(List<CanvassSupplierDto> suppliers)
        {
            this.suppliers = suppliers; 
            var dsSource= GridControl3.DataSource as BindingList<CanvassDetailEntity>;

            gridBand1.Caption = suppliers.Count > 0 ? suppliers[0]?.SupplierName : "SUPPLIER 1";
            gridBand2.Caption = suppliers.Count > 1 ? suppliers[1]?.SupplierName : "SUPPLIER 2";
            gridBand3.Caption = suppliers.Count > 2 ? suppliers[2]?.SupplierName : "SUPPLIER 3";

            foreach (var item in dsSource)
            {
                item.Supplier1Id = suppliers.Count > 0 ? suppliers[0]?.SupplierId : "";
                item.Supplier2Id = suppliers.Count > 1 ? suppliers[1]?.SupplierId : "";
                item.Supplier3Id = suppliers.Count > 2 ? suppliers[2]?.SupplierId : "";

                item.Supplier1Name= suppliers.Count > 0 ? suppliers[0]?.SupplierName : "";
                item.Supplier2Name     = suppliers.Count > 1 ? suppliers[1]?.SupplierName : "";
                item.Supplier3Name = suppliers.Count > 2 ? suppliers[2]?.SupplierName : "";
            }

            BandedGridView1.RefreshData();
        }

        private void BandedGridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            try
            {
                var model = BandedGridView1.GetRow(e.RowHandle) as CanvassDetailEntity;
                if (e.Column.FieldName == "PPU1") model.Total1 =(decimal) model.Qty * model.PPU1;
                if (e.Column.FieldName == "PPU2") model.Total2 =(decimal) model.Qty * model.PPU2;
                if (e.Column.FieldName == "PPU3") model.Total3 =(decimal) model.Qty * model.PPU3;
            }
            catch (Exception ex)
            {
            }
        }
    }
}