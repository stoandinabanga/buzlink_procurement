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

        public static void DrawLine(Graphics g, Point from, Point to)
        {
            var color = Color.FromArgb(41, 57, 85);
            var pen = new Pen(color, 4);
            pen.CustomEndCap = new AdjustableArrowCap(5, 5);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.DrawLine(pen, from, to);
        }

        private void TileMenu_Paint(object sender, PaintEventArgs e)
        {
            //using (Pen p = new Pen(Color.Red,5))
            //using (GraphicsPath capPath = new GraphicsPath())
            //{
            //    p.CustomEndCap = new System.Drawing.Drawing2D.CustomLineCap(null, capPath);
            //   
            //}
            var from = new Point(pictureEdit1.Location.X + pictureEdit1.Width - 20, pictureEdit1.Location.Y + pictureEdit1.Height / 2);
            var to = new Point(pictureEdit2.Location.X + 20, pictureEdit2.Location.Y + pictureEdit2.Height / 2);
            DrawLine(e.Graphics, from, to);
            from = new Point(pictureEdit2.Location.X - 20 + pictureEdit2.Width, pictureEdit2.Location.Y + pictureEdit2.Height / 2);
            to = new Point(pictureEdit3.Location.X + 20, pictureEdit3.Location.Y + pictureEdit3.Height / 2);
            DrawLine(e.Graphics, from, to);
            e.Dispose();
        }

        private void TileMenu_ResizeEnd(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void TileMenu_ParentChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void TileMenu_SizeChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void menuComponent1_Load(object sender, EventArgs e)
        {

        }

        private void menuComponent1_HandleClick(object sender, EventArgs e)
        {
            Msg.Inform("x");
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
             
        }
    }
}