using Buzlink.Procurement.Domain.Entities;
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
    public partial class CreateItem : DevExpress.XtraEditors.XtraForm
    {
        private ItemMasterEntity model;
        public CreateItem()
        {
            InitializeComponent();
        }
        public CreateItem(ItemMasterEntity model)
        {
            this.model = model;
        }

    }
}