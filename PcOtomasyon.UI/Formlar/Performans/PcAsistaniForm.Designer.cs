namespace PcOtomasyon.UI
{
    partial class PcAsistaniForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpOneri = new DevExpress.XtraEditors.GroupControl();
            this.lblButce = new DevExpress.XtraEditors.LabelControl();
            this.spnButce = new DevExpress.XtraEditors.SpinEdit();
            this.lblAmac = new DevExpress.XtraEditors.LabelControl();
            this.cmbAmac = new DevExpress.XtraEditors.ComboBoxEdit();
            this.btnOneri = new DevExpress.XtraEditors.SimpleButton();
            this.grpSoru = new DevExpress.XtraEditors.GroupControl();
            this.txtSoru = new DevExpress.XtraEditors.TextEdit();
            this.btnSor = new DevExpress.XtraEditors.SimpleButton();
            this.btnTemizle = new DevExpress.XtraEditors.SimpleButton();
            this.grpOrnekler = new DevExpress.XtraEditors.GroupControl();
            this.grpCevap = new DevExpress.XtraEditors.GroupControl();
            this.memoCevap = new DevExpress.XtraEditors.MemoEdit();
            this.prgYapayZeka = new DevExpress.XtraEditors.MarqueeProgressBarControl();
            ((System.ComponentModel.ISupportInitialize)(this.grpOneri)).BeginInit();
            this.grpOneri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spnButce.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbAmac.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpSoru)).BeginInit();
            this.grpSoru.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoru.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpOrnekler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpCevap)).BeginInit();
            this.grpCevap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoCevap.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.prgYapayZeka.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // grpOneri
            //
            this.grpOneri.Controls.Add(this.btnOneri);
            this.grpOneri.Controls.Add(this.cmbAmac);
            this.grpOneri.Controls.Add(this.lblAmac);
            this.grpOneri.Controls.Add(this.spnButce);
            this.grpOneri.Controls.Add(this.lblButce);
            this.grpOneri.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpOneri.Location = new System.Drawing.Point(0, 0);
            this.grpOneri.Name = "grpOneri";
            this.grpOneri.Size = new System.Drawing.Size(1100, 96);
            this.grpOneri.TabIndex = 0;
            this.grpOneri.Text = "PC Toplama: bütçeni ve amacını yaz, stoktaki ürünlerden sana uygun sistemi önersin";
            //
            // lblButce
            //
            this.lblButce.Location = new System.Drawing.Point(14, 36);
            this.lblButce.Name = "lblButce";
            this.lblButce.TabIndex = 0;
            this.lblButce.Text = "Bütçe (TL)";
            //
            // spnButce
            //
            this.spnButce.EditValue = new decimal(new int[] {
            40000,
            0,
            0,
            0});
            this.spnButce.Location = new System.Drawing.Point(14, 56);
            this.spnButce.Name = "spnButce";
            this.spnButce.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnButce.Size = new System.Drawing.Size(150, 20);
            this.spnButce.TabIndex = 1;
            //
            // lblAmac
            //
            this.lblAmac.Location = new System.Drawing.Point(180, 36);
            this.lblAmac.Name = "lblAmac";
            this.lblAmac.TabIndex = 2;
            this.lblAmac.Text = "Kullanım amacı";
            //
            // cmbAmac
            //
            this.cmbAmac.Location = new System.Drawing.Point(180, 56);
            this.cmbAmac.Name = "cmbAmac";
            this.cmbAmac.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbAmac.Size = new System.Drawing.Size(360, 20);
            this.cmbAmac.TabIndex = 3;
            //
            // btnOneri
            //
            this.btnOneri.ImageOptions.ImageUri.Uri = "Lightbulb";
            this.btnOneri.Location = new System.Drawing.Point(556, 46);
            this.btnOneri.Name = "btnOneri";
            this.btnOneri.Size = new System.Drawing.Size(170, 36);
            this.btnOneri.TabIndex = 4;
            this.btnOneri.Text = "Sistem Öner";
            this.btnOneri.Click += new System.EventHandler(this.btnOneri_Click);
            //
            // grpSoru
            //
            this.grpSoru.Controls.Add(this.btnTemizle);
            this.grpSoru.Controls.Add(this.btnSor);
            this.grpSoru.Controls.Add(this.txtSoru);
            this.grpSoru.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpSoru.Location = new System.Drawing.Point(0, 96);
            this.grpSoru.Name = "grpSoru";
            this.grpSoru.Size = new System.Drawing.Size(1100, 80);
            this.grpSoru.TabIndex = 1;
            this.grpSoru.Text = "Donanım Asistanı: aklına takılan soruyu sor";
            //
            // txtSoru
            //
            this.txtSoru.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSoru.Location = new System.Drawing.Point(14, 42);
            this.txtSoru.Name = "txtSoru";
            this.txtSoru.Size = new System.Drawing.Size(800, 20);
            this.txtSoru.TabIndex = 0;
            this.txtSoru.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSoru_KeyDown);
            //
            // btnSor
            //
            this.btnSor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSor.ImageOptions.ImageUri.Uri = "Find";
            this.btnSor.Location = new System.Drawing.Point(826, 34);
            this.btnSor.Name = "btnSor";
            this.btnSor.Size = new System.Drawing.Size(120, 34);
            this.btnSor.TabIndex = 1;
            this.btnSor.Text = "Sor";
            this.btnSor.Click += new System.EventHandler(this.btnSor_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTemizle.ImageOptions.ImageUri.Uri = "Clear";
            this.btnTemizle.Location = new System.Drawing.Point(954, 34);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(130, 34);
            this.btnTemizle.TabIndex = 2;
            this.btnTemizle.Text = "Sohbeti Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            //
            // grpCevap
            //
            this.grpCevap.Controls.Add(this.memoCevap);
            this.grpCevap.Controls.Add(this.prgYapayZeka);
            this.grpCevap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpCevap.Location = new System.Drawing.Point(0, 176);
            this.grpCevap.Name = "grpCevap";
            this.grpCevap.Size = new System.Drawing.Size(1100, 524);
            this.grpCevap.TabIndex = 2;
            this.grpCevap.Text = "Yapay Zeka (Gemini) Cevapları";
            //
            // grpOrnekler
            // 
            this.grpOrnekler.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpOrnekler.Name = "grpOrnekler";
            this.grpOrnekler.Padding = new System.Windows.Forms.Padding(6);
            this.grpOrnekler.Size = new System.Drawing.Size(330, 524);
            this.grpOrnekler.TabIndex = 3;
            this.grpOrnekler.Text = "Hazır Sorular (tıkla, sorulsun)";
            // 
            // memoCevap
            //
            this.memoCevap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoCevap.Name = "memoCevap";
            this.memoCevap.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.memoCevap.Properties.Appearance.Options.UseFont = true;
            this.memoCevap.Properties.ReadOnly = true;
            this.memoCevap.TabIndex = 1;
            //
            // prgYapayZeka
            //
            this.prgYapayZeka.Dock = System.Windows.Forms.DockStyle.Top;
            this.prgYapayZeka.EditValue = 0;
            this.prgYapayZeka.Name = "prgYapayZeka";
            this.prgYapayZeka.Size = new System.Drawing.Size(100, 10);
            this.prgYapayZeka.TabIndex = 0;
            this.prgYapayZeka.Visible = false;
            //
            // PcAsistaniForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.grpCevap);
            this.Controls.Add(this.grpOrnekler);
            this.Controls.Add(this.grpSoru);
            this.Controls.Add(this.grpOneri);
            this.Name = "PcAsistaniForm";
            this.Text = "PC Toplama Asistanı";
            ((System.ComponentModel.ISupportInitialize)(this.grpOneri)).EndInit();
            this.grpOneri.ResumeLayout(false);
            this.grpOneri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spnButce.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbAmac.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpSoru)).EndInit();
            this.grpSoru.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtSoru.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpOrnekler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpCevap)).EndInit();
            this.grpCevap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memoCevap.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.prgYapayZeka.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.GroupControl grpOneri;
        private DevExpress.XtraEditors.LabelControl lblButce;
        private DevExpress.XtraEditors.SpinEdit spnButce;
        private DevExpress.XtraEditors.LabelControl lblAmac;
        private DevExpress.XtraEditors.ComboBoxEdit cmbAmac;
        private DevExpress.XtraEditors.SimpleButton btnOneri;
        private DevExpress.XtraEditors.GroupControl grpSoru;
        private DevExpress.XtraEditors.TextEdit txtSoru;
        private DevExpress.XtraEditors.SimpleButton btnSor;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
        private DevExpress.XtraEditors.GroupControl grpOrnekler;
        private DevExpress.XtraEditors.GroupControl grpCevap;
        private DevExpress.XtraEditors.MemoEdit memoCevap;
        private DevExpress.XtraEditors.MarqueeProgressBarControl prgYapayZeka;
    }
}
