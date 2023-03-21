using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buzlink.Procurement.UI.Components
{
    public partial class MenuComponent : DevExpress.XtraEditors.XtraUserControl
    {
        public event EventHandler HandleClick;

        [Browsable(true)]
        private string _label;
        public string Label
        {
            get { return _label; }
            set { _label = value;
                labelControl1.Text = value;
                Invalidate();
            }
        }

        public MenuComponent()
        {
            InitializeComponent();
        }
         
        private void MenuComponent_Click(object sender, EventArgs e)
        {
            HandleClick?.Invoke(this, EventArgs.Empty);
        }

        private void pictureEdit1_Click(object sender, EventArgs e)
        {
            HandleClick?.Invoke(this, EventArgs.Empty);
        }

        private void labelControl1_Click(object sender, EventArgs e)
        {
            HandleClick?.Invoke(this, EventArgs.Empty);
        }
    }
}
