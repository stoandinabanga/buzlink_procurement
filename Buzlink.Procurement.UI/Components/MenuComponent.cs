using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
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

        [Bindable(false)]
        [DefaultValue(null)]
        [Description("Sets or gets the image displayed by the editor.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [DXCategory("Appearance")]
        [Editor("DevExpress.Utils.Design.DXImageEditor, DevExpress.Design.v20.1, Version=20.1.4.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a", typeof(UITypeEditor))]
        private Image _picture;
        public Image Picture 
        {
            get { return _picture; }
            set {
                _picture = value;
                pictureEdit1.Image = value; 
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
