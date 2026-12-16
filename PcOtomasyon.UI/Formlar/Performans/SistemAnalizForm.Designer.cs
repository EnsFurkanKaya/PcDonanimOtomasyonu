namespace PcOtomasyon.UI
{
    partial class SistemAnalizForm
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
            this.pnlSecim = new DevExpress.XtraEditors.PanelControl();
            this.lblIslemci = new DevExpress.XtraEditors.LabelControl();
            this.lkpIslemci = new DevExpress.XtraEditors.LookUpEdit();
            this.lblEkranKarti = new DevExpress.XtraEditors.LabelControl();
            this.lkpEkranKarti = new DevExpress.XtraEditors.LookUpEdit();
            this.lblRam = new DevExpress.XtraEditors.LabelControl();
            this.lkpRam = new DevExpress.XtraEditors.LookUpEdit();
            this.btnAnaliz = new DevExpress.XtraEditors.SimpleButton();
            this.btnYapayZeka = new DevExpress.XtraEditors.SimpleButton();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.tlpGostergeler = new System.Windows.Forms.TableLayoutPanel();
            this.grpGIslemci = new DevExpress.XtraEditors.GroupControl();
            this.halkaIslemci = new PcOtomasyon.UI.PuanHalkasi();
            this.grpGEkranKarti = new DevExpress.XtraEditors.GroupControl();
            this.halkaEkranKarti = new PcOtomasyon.UI.PuanHalkasi();
            this.grpGRam = new DevExpress.XtraEditors.GroupControl();
            this.halkaRam = new PcOtomasyon.UI.PuanHalkasi();
            this.grpGToplam = new DevExpress.XtraEditors.GroupControl();
            this.halkaToplam = new PcOtomasyon.UI.PuanHalkasi();
            this.tlpAlt = new System.Windows.Forms.TableLayoutPanel();
            this.grpDegerlendirme = new DevExpress.XtraEditors.GroupControl();
            this.lblFiyat = new DevExpress.XtraEditors.LabelControl();
            this.lblUyarilar = new DevExpress.XtraEditors.LabelControl();
            this.lblDarbogaz = new DevExpress.XtraEditors.LabelControl();
            this.lblSeviye = new DevExpress.XtraEditors.LabelControl();
            this.lblParcalar = new DevExpress.XtraEditors.LabelControl();
            this.lblKullanim = new DevExpress.XtraEditors.LabelControl();
            this.grpYorum = new DevExpress.XtraEditors.GroupControl();
            this.memoYorum = new DevExpress.XtraEditors.MemoEdit();
            this.prgYapayZeka = new DevExpress.XtraEditors.MarqueeProgressBarControl();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSecim)).BeginInit();
            this.pnlSecim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpIslemci.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpEkranKarti.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpRam.Properties)).BeginInit();
            this.tlpGostergeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpGIslemci)).BeginInit();
            this.grpGIslemci.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpGEkranKarti)).BeginInit();
            this.grpGEkranKarti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpGRam)).BeginInit();
            this.grpGRam.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpGToplam)).BeginInit();
            this.grpGToplam.SuspendLayout();
            this.tlpAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpDegerlendirme)).BeginInit();
            this.grpDegerlendirme.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpYorum)).BeginInit();
            this.grpYorum.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.memoYorum.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.prgYapayZeka.Properties)).BeginInit();
            this.SuspendLayout();
            //
            // pnlSecim
            //
            this.pnlSecim.Controls.Add(this.btnKaydet);
            this.pnlSecim.Controls.Add(this.btnYapayZeka);
            this.pnlSecim.Controls.Add(this.btnAnaliz);
            this.pnlSecim.Controls.Add(this.lkpRam);
            this.pnlSecim.Controls.Add(this.lblRam);
            this.pnlSecim.Controls.Add(this.lkpEkranKarti);
            this.pnlSecim.Controls.Add(this.lblEkranKarti);
            this.pnlSecim.Controls.Add(this.lkpIslemci);
            this.pnlSecim.Controls.Add(this.lblIslemci);
            this.pnlSecim.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSecim.Location = new System.Drawing.Point(0, 0);
            this.pnlSecim.Name = "pnlSecim";
            this.pnlSecim.Size = new System.Drawing.Size(1280, 76);
            this.pnlSecim.TabIndex = 0;
            //
            // lblIslemci
            //
            this.lblIslemci.Location = new System.Drawing.Point(14, 12);
            this.lblIslemci.Name = "lblIslemci";
            this.lblIslemci.TabIndex = 0;
            this.lblIslemci.Text = "İşlemci";
            //
            // lkpIslemci
            //
            this.lkpIslemci.Location = new System.Drawing.Point(14, 32);
            this.lkpIslemci.Name = "lkpIslemci";
            this.lkpIslemci.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkpIslemci.Size = new System.Drawing.Size(280, 20);
            this.lkpIslemci.TabIndex = 1;
            //
            // lblEkranKarti
            //
            this.lblEkranKarti.Location = new System.Drawing.Point(306, 12);
            this.lblEkranKarti.Name = "lblEkranKarti";
            this.lblEkranKarti.TabIndex = 2;
            this.lblEkranKarti.Text = "Ekran Kartı";
            //
            // lkpEkranKarti
            //
            this.lkpEkranKarti.Location = new System.Drawing.Point(306, 32);
            this.lkpEkranKarti.Name = "lkpEkranKarti";
            this.lkpEkranKarti.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkpEkranKarti.Size = new System.Drawing.Size(300, 20);
            this.lkpEkranKarti.TabIndex = 3;
            //
            // lblRam
            //
            this.lblRam.Location = new System.Drawing.Point(618, 12);
            this.lblRam.Name = "lblRam";
            this.lblRam.TabIndex = 4;
            this.lblRam.Text = "RAM";
            //
            // lkpRam
            //
            this.lkpRam.Location = new System.Drawing.Point(618, 32);
            this.lkpRam.Name = "lkpRam";
            this.lkpRam.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkpRam.Size = new System.Drawing.Size(260, 20);
            this.lkpRam.TabIndex = 5;
            //
            // btnAnaliz
            //
            this.btnAnaliz.ImageOptions.ImageUri.Uri = "Find";
            this.btnAnaliz.Location = new System.Drawing.Point(892, 22);
            this.btnAnaliz.Name = "btnAnaliz";
            this.btnAnaliz.Size = new System.Drawing.Size(120, 36);
            this.btnAnaliz.TabIndex = 6;
            this.btnAnaliz.Text = "Analiz Et";
            this.btnAnaliz.Click += new System.EventHandler(this.btnAnaliz_Click);
            //
            // btnYapayZeka
            //
            this.btnYapayZeka.ImageOptions.ImageUri.Uri = "Lightbulb";
            this.btnYapayZeka.Location = new System.Drawing.Point(1018, 22);
            this.btnYapayZeka.Name = "btnYapayZeka";
            this.btnYapayZeka.Size = new System.Drawing.Size(160, 36);
            this.btnYapayZeka.TabIndex = 7;
            this.btnYapayZeka.Text = "Yapay Zeka Yorumu";
            this.btnYapayZeka.Click += new System.EventHandler(this.btnYapayZeka_Click);
            //
            // btnKaydet
            //
            this.btnKaydet.ImageOptions.ImageUri.Uri = "Save";
            this.btnKaydet.Location = new System.Drawing.Point(1184, 22);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(130, 36);
            this.btnKaydet.TabIndex = 8;
            this.btnKaydet.Text = "Analizi Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            //
            // tlpGostergeler
            //
            this.tlpGostergeler.ColumnCount = 4;
            this.tlpGostergeler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpGostergeler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpGostergeler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpGostergeler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpGostergeler.Controls.Add(this.grpGIslemci, 0, 0);
            this.tlpGostergeler.Controls.Add(this.grpGEkranKarti, 1, 0);
            this.tlpGostergeler.Controls.Add(this.grpGRam, 2, 0);
            this.tlpGostergeler.Controls.Add(this.grpGToplam, 3, 0);
            this.tlpGostergeler.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpGostergeler.Location = new System.Drawing.Point(0, 76);
            this.tlpGostergeler.Name = "tlpGostergeler";
            this.tlpGostergeler.Padding = new System.Windows.Forms.Padding(4);
            this.tlpGostergeler.RowCount = 1;
            this.tlpGostergeler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpGostergeler.Size = new System.Drawing.Size(1280, 300);
            this.tlpGostergeler.TabIndex = 1;
            //
            // grpGIslemci
            //
            this.grpGIslemci.Controls.Add(this.halkaIslemci);
            this.grpGIslemci.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGIslemci.Margin = new System.Windows.Forms.Padding(6);
            this.grpGIslemci.Name = "grpGIslemci";
            this.grpGIslemci.ShowCaption = false;
            this.grpGIslemci.TabIndex = 0;
            this.grpGIslemci.Text = "İşlemci";
            //
            // halkaIslemci
            //
            this.halkaIslemci.Dock = System.Windows.Forms.DockStyle.Fill;
            this.halkaIslemci.Name = "halkaIslemci";
            this.halkaIslemci.TabIndex = 0;
            //
            // grpGEkranKarti
            //
            this.grpGEkranKarti.Controls.Add(this.halkaEkranKarti);
            this.grpGEkranKarti.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGEkranKarti.Margin = new System.Windows.Forms.Padding(6);
            this.grpGEkranKarti.Name = "grpGEkranKarti";
            this.grpGEkranKarti.ShowCaption = false;
            this.grpGEkranKarti.TabIndex = 1;
            this.grpGEkranKarti.Text = "Ekran Kartı";
            //
            // halkaEkranKarti
            //
            this.halkaEkranKarti.Dock = System.Windows.Forms.DockStyle.Fill;
            this.halkaEkranKarti.Name = "halkaEkranKarti";
            this.halkaEkranKarti.TabIndex = 0;
            //
            // grpGRam
            //
            this.grpGRam.Controls.Add(this.halkaRam);
            this.grpGRam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGRam.Margin = new System.Windows.Forms.Padding(6);
            this.grpGRam.Name = "grpGRam";
            this.grpGRam.ShowCaption = false;
            this.grpGRam.TabIndex = 2;
            this.grpGRam.Text = "RAM";
            //
            // halkaRam
            //
            this.halkaRam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.halkaRam.Name = "halkaRam";
            this.halkaRam.TabIndex = 0;
            //
            // grpGToplam
            //
            this.grpGToplam.Controls.Add(this.halkaToplam);
            this.grpGToplam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGToplam.Margin = new System.Windows.Forms.Padding(6);
            this.grpGToplam.Name = "grpGToplam";
            this.grpGToplam.ShowCaption = false;
            this.grpGToplam.TabIndex = 3;
            this.grpGToplam.Text = "Toplam Puan";
            //
            // halkaToplam
            //
            this.halkaToplam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.halkaToplam.Name = "halkaToplam";
            this.halkaToplam.TabIndex = 0;
            //
            // tlpAlt
            //
            this.tlpAlt.ColumnCount = 2;
            this.tlpAlt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpAlt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpAlt.Controls.Add(this.grpDegerlendirme, 0, 0);
            this.tlpAlt.Controls.Add(this.grpYorum, 1, 0);
            this.tlpAlt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAlt.Location = new System.Drawing.Point(0, 346);
            this.tlpAlt.Name = "tlpAlt";
            this.tlpAlt.Padding = new System.Windows.Forms.Padding(4, 0, 4, 4);
            this.tlpAlt.RowCount = 1;
            this.tlpAlt.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAlt.Size = new System.Drawing.Size(1280, 374);
            this.tlpAlt.TabIndex = 2;
            //
            // grpDegerlendirme
            //
            this.grpDegerlendirme.Controls.Add(this.lblUyarilar);
            this.grpDegerlendirme.Controls.Add(this.lblFiyat);
            this.grpDegerlendirme.Controls.Add(this.lblParcalar);
            this.grpDegerlendirme.Controls.Add(this.lblKullanim);
            this.grpDegerlendirme.Controls.Add(this.lblDarbogaz);
            this.grpDegerlendirme.Controls.Add(this.lblSeviye);
            this.grpDegerlendirme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDegerlendirme.Margin = new System.Windows.Forms.Padding(6);
            this.grpDegerlendirme.Name = "grpDegerlendirme";
            this.grpDegerlendirme.Padding = new System.Windows.Forms.Padding(8);
            this.grpDegerlendirme.TabIndex = 0;
            this.grpDegerlendirme.Text = "Değerlendirme";
            //
            // lblSeviye
            //
            this.lblSeviye.Appearance.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSeviye.Appearance.Options.UseFont = true;
            this.lblSeviye.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblSeviye.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Padding = new System.Windows.Forms.Padding(4, 6, 4, 10);
            this.lblSeviye.TabIndex = 0;
            this.lblSeviye.Text = "Parçaları seçip \"Analiz Et\" düğmesine basın";
            //
            // lblDarbogaz
            //
            this.lblDarbogaz.Appearance.Font = new System.Drawing.Font("Segoe UI", 12.5F);
            this.lblDarbogaz.Appearance.Options.UseFont = true;
            this.lblDarbogaz.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblDarbogaz.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDarbogaz.Name = "lblDarbogaz";
            this.lblDarbogaz.Padding = new System.Windows.Forms.Padding(4, 0, 4, 10);
            this.lblDarbogaz.TabIndex = 1;
            //
            // lblUyarilar
            //
            this.lblUyarilar.Appearance.Font = new System.Drawing.Font("Segoe UI", 11.5F);
            this.lblUyarilar.Appearance.Options.UseFont = true;
            this.lblUyarilar.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblUyarilar.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblUyarilar.Name = "lblUyarilar";
            this.lblUyarilar.Padding = new System.Windows.Forms.Padding(4, 0, 4, 10);
            this.lblUyarilar.TabIndex = 2;
            //
            // lblFiyat
            //
            this.lblFiyat.Appearance.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblFiyat.Appearance.Options.UseFont = true;
            this.lblFiyat.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblFiyat.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Padding = new System.Windows.Forms.Padding(4, 0, 4, 12);
            this.lblFiyat.TabIndex = 3;
            //
            // grpYorum
            //
            this.grpYorum.Controls.Add(this.memoYorum);
            this.grpYorum.Controls.Add(this.prgYapayZeka);
            this.grpYorum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpYorum.Margin = new System.Windows.Forms.Padding(6);
            this.grpYorum.Name = "grpYorum";
            this.grpYorum.TabIndex = 1;
            this.grpYorum.Text = "Yapay Zeka Yorumu (Gemini)";
            //
            // memoYorum
            //
            this.memoYorum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoYorum.Name = "memoYorum";
            this.memoYorum.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.memoYorum.Properties.Appearance.Options.UseFont = true;
            this.memoYorum.Properties.ReadOnly = true;
            this.memoYorum.TabIndex = 1;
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
            // SistemAnalizForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.tlpAlt);
            this.Controls.Add(this.tlpGostergeler);
            this.Controls.Add(this.pnlSecim);
            this.Name = "SistemAnalizForm";
            this.Text = "Sistem Analizi";
            this.Load += new System.EventHandler(this.SistemAnalizForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlSecim)).EndInit();
            this.pnlSecim.ResumeLayout(false);
            this.pnlSecim.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpIslemci.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpEkranKarti.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lkpRam.Properties)).EndInit();
            this.tlpGostergeler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpGIslemci)).EndInit();
            this.grpGIslemci.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpGEkranKarti)).EndInit();
            this.grpGEkranKarti.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpGRam)).EndInit();
            this.grpGRam.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpGToplam)).EndInit();
            this.grpGToplam.ResumeLayout(false);
            this.tlpAlt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpDegerlendirme)).EndInit();
            this.grpDegerlendirme.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpYorum)).EndInit();
            this.grpYorum.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.memoYorum.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.prgYapayZeka.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlSecim;
        private DevExpress.XtraEditors.LabelControl lblIslemci;
        private DevExpress.XtraEditors.LookUpEdit lkpIslemci;
        private DevExpress.XtraEditors.LabelControl lblEkranKarti;
        private DevExpress.XtraEditors.LookUpEdit lkpEkranKarti;
        private DevExpress.XtraEditors.LabelControl lblRam;
        private DevExpress.XtraEditors.LookUpEdit lkpRam;
        private DevExpress.XtraEditors.SimpleButton btnAnaliz;
        private DevExpress.XtraEditors.SimpleButton btnYapayZeka;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private System.Windows.Forms.TableLayoutPanel tlpGostergeler;
        private DevExpress.XtraEditors.GroupControl grpGIslemci;
        private PcOtomasyon.UI.PuanHalkasi halkaIslemci;
        private DevExpress.XtraEditors.GroupControl grpGEkranKarti;
        private PcOtomasyon.UI.PuanHalkasi halkaEkranKarti;
        private DevExpress.XtraEditors.GroupControl grpGRam;
        private PcOtomasyon.UI.PuanHalkasi halkaRam;
        private DevExpress.XtraEditors.GroupControl grpGToplam;
        private PcOtomasyon.UI.PuanHalkasi halkaToplam;
        private System.Windows.Forms.TableLayoutPanel tlpAlt;
        private DevExpress.XtraEditors.GroupControl grpDegerlendirme;
        private DevExpress.XtraEditors.LabelControl lblSeviye;
        private DevExpress.XtraEditors.LabelControl lblDarbogaz;
        private DevExpress.XtraEditors.LabelControl lblUyarilar;
        private DevExpress.XtraEditors.LabelControl lblFiyat;
        private DevExpress.XtraEditors.LabelControl lblParcalar;
        private DevExpress.XtraEditors.LabelControl lblKullanim;
        private DevExpress.XtraEditors.GroupControl grpYorum;
        private DevExpress.XtraEditors.MemoEdit memoYorum;
        private DevExpress.XtraEditors.MarqueeProgressBarControl prgYapayZeka;
    }
}
