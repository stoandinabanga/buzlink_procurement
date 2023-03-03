
namespace Buzlink.Procurement.UI
{
    partial class CanvassSupplierSelection
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CanvassSupplierSelection));
            this.supplier1 = new DevExpress.XtraEditors.LookUpEdit();
            this.supplier2 = new DevExpress.XtraEditors.LookUpEdit();
            this.supplier3 = new DevExpress.XtraEditors.LookUpEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.none1 = new DevExpress.XtraEditors.CheckEdit();
            this.none2 = new DevExpress.XtraEditors.CheckEdit();
            ((System.ComponentModel.ISupportInitialize)(this.supplier1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.supplier2.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.supplier3.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.none1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.none2.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // supplier1
            // 
            this.supplier1.EditValue = "";
            this.supplier1.Location = new System.Drawing.Point(135, 39);
            this.supplier1.Name = "supplier1";
            this.supplier1.Properties.AutoSearchColumnIndex = 1;
            this.supplier1.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.supplier1.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Code", "Code"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("TradeName", "Trade Name")});
            this.supplier1.Properties.DisplayMember = "TradeName";
            this.supplier1.Properties.NullText = "";
            this.supplier1.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            this.supplier1.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            this.supplier1.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.supplier1.Properties.ValueMember = "Id";
            this.supplier1.Size = new System.Drawing.Size(323, 20);
            this.supplier1.TabIndex = 0;
            this.supplier1.EditValueChanged += new System.EventHandler(this.supplier1_EditValueChanged);
            // 
            // supplier2
            // 
            this.supplier2.EditValue = "";
            this.supplier2.Location = new System.Drawing.Point(135, 65);
            this.supplier2.Name = "supplier2";
            this.supplier2.Properties.AutoSearchColumnIndex = 1;
            this.supplier2.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.supplier2.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Code", "Code"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("TradeName", "Trade Name")});
            this.supplier2.Properties.DisplayMember = "TradeName";
            this.supplier2.Properties.NullText = "";
            this.supplier2.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            this.supplier2.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            this.supplier2.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.supplier2.Properties.ValueMember = "Id";
            this.supplier2.Size = new System.Drawing.Size(323, 20);
            this.supplier2.TabIndex = 0;
            // 
            // supplier3
            // 
            this.supplier3.EditValue = "";
            this.supplier3.Location = new System.Drawing.Point(135, 91);
            this.supplier3.Name = "supplier3";
            this.supplier3.Properties.AutoSearchColumnIndex = 1;
            this.supplier3.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.supplier3.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Code", "Code"),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("TradeName", "Trade Name")});
            this.supplier3.Properties.DisplayMember = "TradeName";
            this.supplier3.Properties.NullText = "";
            this.supplier3.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            this.supplier3.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            this.supplier3.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.supplier3.Properties.ValueMember = "Id";
            this.supplier3.Size = new System.Drawing.Size(323, 20);
            this.supplier3.TabIndex = 0;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(39, 46);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(47, 13);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = "Supplier 1";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(39, 72);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(47, 13);
            this.labelControl2.TabIndex = 1;
            this.labelControl2.Text = "Supplier 2";
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(39, 98);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(47, 13);
            this.labelControl3.TabIndex = 1;
            this.labelControl3.Text = "Supplier 3";
            // 
            // simpleButton1
            // 
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(358, 124);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(100, 28);
            this.simpleButton1.TabIndex = 2;
            this.simpleButton1.Text = "OK";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.none2);
            this.panelControl1.Controls.Add(this.none1);
            this.panelControl1.Controls.Add(this.simpleButton1);
            this.panelControl1.Controls.Add(this.labelControl3);
            this.panelControl1.Controls.Add(this.labelControl2);
            this.panelControl1.Controls.Add(this.labelControl1);
            this.panelControl1.Controls.Add(this.supplier3);
            this.panelControl1.Controls.Add(this.supplier2);
            this.panelControl1.Controls.Add(this.supplier1);
            this.panelControl1.Location = new System.Drawing.Point(24, 18);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(520, 176);
            this.panelControl1.TabIndex = 3;
            // 
            // none1
            // 
            this.none1.Location = new System.Drawing.Point(464, 70);
            this.none1.Name = "none1";
            this.none1.Properties.Caption = "None";
            this.none1.Size = new System.Drawing.Size(51, 18);
            this.none1.TabIndex = 3;
            // 
            // none2
            // 
            this.none2.Location = new System.Drawing.Point(464, 93);
            this.none2.Name = "none2";
            this.none2.Properties.Caption = "None";
            this.none2.Size = new System.Drawing.Size(51, 18);
            this.none2.TabIndex = 3;
            // 
            // CanvassSupplierSelection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(574, 225);
            this.Controls.Add(this.panelControl1);
            this.Name = "CanvassSupplierSelection";
            this.Text = "Select Supplier";
            this.Load += new System.EventHandler(this.CanvassSupplierSelection_Load);
            ((System.ComponentModel.ISupportInitialize)(this.supplier1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.supplier2.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.supplier3.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.none1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.none2.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.LookUpEdit supplier1;
        private DevExpress.XtraEditors.LookUpEdit supplier2;
        private DevExpress.XtraEditors.LookUpEdit supplier3;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.CheckEdit none2;
        private DevExpress.XtraEditors.CheckEdit none1;
    }
}