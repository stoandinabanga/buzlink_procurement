
namespace Buzlink.Procurement.UI.Components
{
    partial class SignatoryComponent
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.approvedDate = new DevExpress.XtraEditors.DateEdit();
            this.labelControl16 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl11 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl10 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl9 = new DevExpress.XtraEditors.LabelControl();
            this.approverPosition = new DevExpress.XtraEditors.TextEdit();
            this.approvername = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.approvedDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.approvedDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.approverPosition.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.approvername.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // approvedDate
            // 
            this.approvedDate.EditValue = null;
            this.approvedDate.Location = new System.Drawing.Point(177, 151);
            this.approvedDate.Margin = new System.Windows.Forms.Padding(6);
            this.approvedDate.Name = "approvedDate";
            this.approvedDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.approvedDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.approvedDate.Size = new System.Drawing.Size(565, 40);
            this.approvedDate.TabIndex = 9;
            this.approvedDate.EditValueChanged += new System.EventHandler(this.approvedDate_EditValueChanged);
            // 
            // labelControl16
            // 
            this.labelControl16.Location = new System.Drawing.Point(65, 156);
            this.labelControl16.Margin = new System.Windows.Forms.Padding(6);
            this.labelControl16.Name = "labelControl16";
            this.labelControl16.Size = new System.Drawing.Size(43, 25);
            this.labelControl16.TabIndex = 5;
            this.labelControl16.Text = "Date";
            // 
            // labelControl11
            // 
            this.labelControl11.Location = new System.Drawing.Point(63, 108);
            this.labelControl11.Margin = new System.Windows.Forms.Padding(6);
            this.labelControl11.Name = "labelControl11";
            this.labelControl11.Size = new System.Drawing.Size(72, 25);
            this.labelControl11.TabIndex = 6;
            this.labelControl11.Text = "Position";
            // 
            // labelControl10
            // 
            this.labelControl10.Location = new System.Drawing.Point(63, 60);
            this.labelControl10.Margin = new System.Windows.Forms.Padding(6);
            this.labelControl10.Name = "labelControl10";
            this.labelControl10.Size = new System.Drawing.Size(54, 25);
            this.labelControl10.TabIndex = 7;
            this.labelControl10.Text = "Name";
            // 
            // labelControl9
            // 
            this.labelControl9.Location = new System.Drawing.Point(5, 6);
            this.labelControl9.Margin = new System.Windows.Forms.Padding(6);
            this.labelControl9.Name = "labelControl9";
            this.labelControl9.Size = new System.Drawing.Size(115, 25);
            this.labelControl9.TabIndex = 8;
            this.labelControl9.Text = "Approver By";
            // 
            // approverPosition
            // 
            this.approverPosition.Location = new System.Drawing.Point(177, 99);
            this.approverPosition.Margin = new System.Windows.Forms.Padding(6);
            this.approverPosition.Name = "approverPosition";
            this.approverPosition.Size = new System.Drawing.Size(565, 40);
            this.approverPosition.TabIndex = 4;
            // 
            // approvername
            // 
            this.approvername.Location = new System.Drawing.Point(177, 48);
            this.approvername.Name = "approvername";
            this.approvername.Size = new System.Drawing.Size(565, 40);
            this.approvername.TabIndex = 10;
            // 
            // ApproverComponent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.approvername);
            this.Controls.Add(this.approvedDate);
            this.Controls.Add(this.labelControl16);
            this.Controls.Add(this.labelControl11);
            this.Controls.Add(this.labelControl10);
            this.Controls.Add(this.labelControl9);
            this.Controls.Add(this.approverPosition);
            this.Name = "ApproverComponent";
            this.Size = new System.Drawing.Size(773, 220);
            ((System.ComponentModel.ISupportInitialize)(this.approvedDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.approvedDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.approverPosition.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.approvername.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.DateEdit approvedDate;
        private DevExpress.XtraEditors.LabelControl labelControl16;
        private DevExpress.XtraEditors.LabelControl labelControl11;
        private DevExpress.XtraEditors.LabelControl labelControl10;
        private DevExpress.XtraEditors.LabelControl labelControl9;
        private DevExpress.XtraEditors.TextEdit approverPosition;
        private DevExpress.XtraEditors.TextEdit approvername;
    }
}
