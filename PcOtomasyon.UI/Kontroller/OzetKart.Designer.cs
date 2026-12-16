namespace PcOtomasyon.UI
{
    partial class OzetKart
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblDeger = new DevExpress.XtraEditors.LabelControl();
            this.lblAlt = new DevExpress.XtraEditors.LabelControl();
            this.SuspendLayout();
            //
            // lblBaslik
            //
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBaslik.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Appearance.Options.UseForeColor = true;
            this.lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Başlık";
            //
            // lblDeger
            //
            this.lblDeger.Appearance.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblDeger.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblDeger.Appearance.Options.UseFont = true;
            this.lblDeger.Appearance.Options.UseForeColor = true;
            this.lblDeger.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblDeger.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDeger.Name = "lblDeger";
            this.lblDeger.TabIndex = 1;
            this.lblDeger.Text = "0";
            //
            // lblAlt
            //
            this.lblAlt.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAlt.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.lblAlt.Appearance.Options.UseFont = true;
            this.lblAlt.Appearance.Options.UseForeColor = true;
            this.lblAlt.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblAlt.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAlt.Name = "lblAlt";
            this.lblAlt.TabIndex = 2;
            this.lblAlt.Text = "Alt bilgi";
            //
            // OzetKart
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(136)))), ((int)(((byte)(229)))));
            this.Controls.Add(this.lblAlt);
            this.Controls.Add(this.lblDeger);
            this.Controls.Add(this.lblBaslik);
            this.Name = "OzetKart";
            this.Padding = new System.Windows.Forms.Padding(16, 10, 16, 8);
            this.Size = new System.Drawing.Size(260, 120);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblDeger;
        private DevExpress.XtraEditors.LabelControl lblAlt;
    }
}
