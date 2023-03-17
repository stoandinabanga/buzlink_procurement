using Buzlink.Procurement.Business;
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
    public partial class CanvassSupplierSelection : DevExpress.XtraEditors.XtraForm
    {
        private List<CanvassSupplierDto> suppliers;
        public delegate void SupplierSelectionHandler(List<CanvassSupplierDto> suppliers);
        public event SupplierSelectionHandler OnSupplierSelection;
        public CanvassSupplierSelection(List<CanvassSupplierDto>  suppliers)
        {
            try
            {
                InitializeComponent();
                loadSuppliers();
                this.suppliers = suppliers;
                supplier1.EditValue = suppliers?.Count>0 ?  suppliers[0]?.SupplierId : "";
                supplier2.EditValue = suppliers?.Count>1 ?  suppliers[1]?.SupplierId : "";
                supplier3.EditValue = suppliers?.Count>2 ?  suppliers[2]?.SupplierId : "";
            }
            catch (Exception ex)
            {
            }
        }

        private void canvassEntityBindingSource_CurrentChanged(object sender, EventArgs e)
        {
        }

        void loadSuppliers()
        {
            using (var command=new UCommand())
            {
                new SupplierManager(command).Load();
            }
            supplier1.Properties.DataSource = globalInfo.Suppliers();
            supplier2.Properties.DataSource = globalInfo.Suppliers();
            supplier3.Properties.DataSource = globalInfo.Suppliers();
        }
        private void CanvassSupplierSelection_Load(object sender, EventArgs e)
        {
            loadSuppliers(); 
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            suppliers.Clear();
            if (!string.IsNullOrWhiteSpace((string)supplier1.EditValue))
            {
                suppliers.Add(new CanvassSupplierDto { SupplierId =  supplier1.EditValue.ToString(), SupplierName = supplier1.Text });
            }
            if (!none1.Checked && !string.IsNullOrWhiteSpace((string)supplier2.EditValue))
            {
                suppliers.Add(new CanvassSupplierDto { SupplierId =  supplier2.EditValue.ToString(), SupplierName = supplier2.Text });
            }
            if (!none2.Checked &&  !string.IsNullOrWhiteSpace((string)supplier3.EditValue))
            {
                suppliers.Add(new CanvassSupplierDto { SupplierId =  supplier3.EditValue.ToString(), SupplierName = supplier3.Text });
            }

            var d = suppliers.GroupBy(x => x.SupplierId).Select(x=> new CanvassSupplierDto {
                SupplierId=x.Key,
                SupplierName=x.FirstOrDefault().SupplierName
            });
            suppliers = d.ToList();
            OnSupplierSelection?.Invoke(suppliers);
        }

        private void supplier1_EditValueChanged(object sender, EventArgs e)
        {
        }
    }
}