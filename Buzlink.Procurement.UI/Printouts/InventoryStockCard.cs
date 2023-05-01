using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Buzlink.Procurement.UI
{
    public partial class InventoryStockCard  : DevExpress.XtraReports.UI.XtraReport
    {
        public InventoryStockCard()
        {
            InitializeComponent();
        }


        public InventoryStockCard(DateTime date,string Branch )
        {
            InitializeComponent();
            fromDate.Text =$"As of { date.ToString("MMM dd")}";
            branch.Text = Branch;
        }

        private void TopProductsQty_DataSourceDemanded(object sender, EventArgs e)
        {
            try
            {
                companyName.Text = globalInfo.user().Company.Description.ToUpper();
                companyAddress.Text = globalInfo.user().Company.Address.ToUpper();
                companyContact.Text = globalInfo.user().Company.Contact.ToUpper();
            }
            catch (Exception ex)
            {
            }
        }

    }
}
