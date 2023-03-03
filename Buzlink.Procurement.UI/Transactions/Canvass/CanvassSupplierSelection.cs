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
        public delegate void SupplierSelectionOkDelegate(List<CanvassSupplierDto> suppliers);
        public event SupplierSelectionOkDelegate SupplierSelectionOkEvent;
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
                var controller = new SupplierController(command);
                var suppliers = controller.FindActive();

                supplier1.Properties.DataSource = suppliers;
                supplier2.Properties.DataSource = suppliers;
                supplier3.Properties.DataSource = suppliers;

            }
        }
        private void CanvassSupplierSelection_Load(object sender, EventArgs e)
        {
            loadSuppliers(); 
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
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
            this.SupplierSelectionOkEvent?.Invoke(suppliers);
            DialogResult = DialogResult.OK;
        }

        private void supplier1_EditValueChanged(object sender, EventArgs e)
        {
            
        }
    }
}