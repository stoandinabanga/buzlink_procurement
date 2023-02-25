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
    public partial class TileMenu : DevExpress.XtraEditors.XtraForm
    {
        public TileMenu()
        {
            InitializeComponent();
        }

        private void TileMenu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(e.CloseReason==CloseReason.UserClosing) e.Cancel = true;
        }

        private void TileMenu_Load(object sender, EventArgs e)
        {

        }
    }
}