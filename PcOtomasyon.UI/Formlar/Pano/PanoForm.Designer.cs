namespace PcOtomasyon.UI
{
    partial class PanoForm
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
            this.pnlBaslik = new DevExpress.XtraEditors.PanelControl();
            this.lblBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblAltBaslik = new DevExpress.XtraEditors.LabelControl();
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();
            this.tlpKartlar = new System.Windows.Forms.TableLayoutPanel();
            this.kartBugun = new PcOtomasyon.UI.OzetKart();
            this.kartAy = new PcOtomasyon.UI.OzetKart();
            this.kartStok = new PcOtomasyon.UI.OzetKart();
            this.kartKritik = new PcOtomasyon.UI.OzetKart();
            this.tlpGrafikler = new System.Windows.Forms.TableLayoutPanel();
            this.grpAylik = new DevExpress.XtraEditors.GroupControl();
            this.chartAylik = new DevExpress.XtraCharts.ChartControl();
            this.grpKategori = new DevExpress.XtraEditors.GroupControl();
            this.chartKategori = new DevExpress.XtraCharts.ChartControl();
            this.grpEnCok = new DevExpress.XtraEditors.GroupControl();
            this.chartEnCok = new DevExpress.XtraCharts.ChartControl();
            this.grpKritik = new DevExpress.XtraEditors.GroupControl();
            this.gridKritik = new DevExpress.XtraGrid.GridControl();
            this.viewKritik = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colKAd = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKMarka = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKStok = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKKritik = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.pnlBaslik)).BeginInit();
            this.pnlBaslik.SuspendLayout();
            this.tlpKartlar.SuspendLayout();
            this.tlpGrafikler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpAylik)).BeginInit();
            this.grpAylik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartAylik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpKategori)).BeginInit();
            this.grpKategori.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartKategori)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpEnCok)).BeginInit();
            this.grpEnCok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartEnCok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpKritik)).BeginInit();
            this.grpKritik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridKritik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewKritik)).BeginInit();
            this.SuspendLayout();
            //
            // pnlBaslik
            //
            this.pnlBaslik.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlBaslik.Controls.Add(this.btnYenile);
            this.pnlBaslik.Controls.Add(this.lblAltBaslik);
            this.pnlBaslik.Controls.Add(this.lblBaslik);
            this.pnlBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnlBaslik.Name = "pnlBaslik";
            this.pnlBaslik.Size = new System.Drawing.Size(1100, 66);
            this.pnlBaslik.TabIndex = 0;
            //
            // lblBaslik
            //
            this.lblBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Appearance.Options.UseFont = true;
            this.lblBaslik.Location = new System.Drawing.Point(16, 6);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(190, 32);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Gösterge Paneli";
            //
            // lblAltBaslik
            //
            this.lblAltBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAltBaslik.Appearance.Options.UseFont = true;
            this.lblAltBaslik.Location = new System.Drawing.Point(18, 42);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(200, 17);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Mağazanın güncel durumu";
            //
            // btnYenile
            //
            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.ImageOptions.ImageUri.Uri = "Refresh";
            this.btnYenile.Location = new System.Drawing.Point(974, 16);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(110, 34);
            this.btnYenile.TabIndex = 2;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            //
            // tlpKartlar
            //
            this.tlpKartlar.ColumnCount = 4;
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKartlar.Controls.Add(this.kartBugun, 0, 0);
            this.tlpKartlar.Controls.Add(this.kartAy, 1, 0);
            this.tlpKartlar.Controls.Add(this.kartStok, 2, 0);
            this.tlpKartlar.Controls.Add(this.kartKritik, 3, 0);
            this.tlpKartlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKartlar.Location = new System.Drawing.Point(0, 66);
            this.tlpKartlar.Name = "tlpKartlar";
            this.tlpKartlar.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.tlpKartlar.RowCount = 1;
            this.tlpKartlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKartlar.Size = new System.Drawing.Size(1100, 140);
            this.tlpKartlar.TabIndex = 1;
            //
            // kartBugun
            //
            this.kartBugun.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kartBugun.Margin = new System.Windows.Forms.Padding(8);
            this.kartBugun.Name = "kartBugun";
            this.kartBugun.TabIndex = 0;
            //
            // kartAy
            //
            this.kartAy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kartAy.Margin = new System.Windows.Forms.Padding(8);
            this.kartAy.Name = "kartAy";
            this.kartAy.TabIndex = 1;
            //
            // kartStok
            //
            this.kartStok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kartStok.Margin = new System.Windows.Forms.Padding(8);
            this.kartStok.Name = "kartStok";
            this.kartStok.TabIndex = 2;
            //
            // kartKritik
            //
            this.kartKritik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kartKritik.Margin = new System.Windows.Forms.Padding(8);
            this.kartKritik.Name = "kartKritik";
            this.kartKritik.TabIndex = 3;
            //
            // tlpGrafikler
            //
            this.tlpGrafikler.ColumnCount = 2;
            this.tlpGrafikler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpGrafikler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpGrafikler.Controls.Add(this.grpAylik, 0, 0);
            this.tlpGrafikler.Controls.Add(this.grpKategori, 1, 0);
            this.tlpGrafikler.Controls.Add(this.grpEnCok, 0, 1);
            this.tlpGrafikler.Controls.Add(this.grpKritik, 1, 1);
            this.tlpGrafikler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpGrafikler.Location = new System.Drawing.Point(0, 190);
            this.tlpGrafikler.Name = "tlpGrafikler";
            this.tlpGrafikler.Padding = new System.Windows.Forms.Padding(8, 0, 8, 8);
            this.tlpGrafikler.RowCount = 2;
            this.tlpGrafikler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpGrafikler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpGrafikler.Size = new System.Drawing.Size(1100, 510);
            this.tlpGrafikler.TabIndex = 2;
            //
            // grpAylik
            //
            this.grpAylik.Controls.Add(this.chartAylik);
            this.grpAylik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAylik.Margin = new System.Windows.Forms.Padding(8);
            this.grpAylik.Name = "grpAylik";
            this.grpAylik.TabIndex = 0;
            this.grpAylik.Text = "Son 6 Ayın Cirosu";
            //
            // chartAylik
            //
            this.chartAylik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartAylik.Name = "chartAylik";
            this.chartAylik.TabIndex = 0;
            //
            // grpKategori
            //
            this.grpKategori.Controls.Add(this.chartKategori);
            this.grpKategori.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKategori.Margin = new System.Windows.Forms.Padding(8);
            this.grpKategori.Name = "grpKategori";
            this.grpKategori.TabIndex = 1;
            this.grpKategori.Text = "Kategorilere Göre Satış";
            //
            // chartKategori
            //
            this.chartKategori.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartKategori.Name = "chartKategori";
            this.chartKategori.TabIndex = 0;
            //
            // grpEnCok
            //
            this.grpEnCok.Controls.Add(this.chartEnCok);
            this.grpEnCok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpEnCok.Margin = new System.Windows.Forms.Padding(8);
            this.grpEnCok.Name = "grpEnCok";
            this.grpEnCok.TabIndex = 2;
            this.grpEnCok.Text = "En Çok Satan 5 Ürün (adet)";
            //
            // chartEnCok
            //
            this.chartEnCok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartEnCok.Name = "chartEnCok";
            this.chartEnCok.TabIndex = 0;
            //
            // grpKritik
            //
            this.grpKritik.Controls.Add(this.gridKritik);
            this.grpKritik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKritik.Margin = new System.Windows.Forms.Padding(8);
            this.grpKritik.Name = "grpKritik";
            this.grpKritik.TabIndex = 3;
            this.grpKritik.Text = "Kritik Stoktaki Ürünler";
            //
            // gridKritik
            //
            this.gridKritik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridKritik.MainView = this.viewKritik;
            this.gridKritik.Name = "gridKritik";
            this.gridKritik.TabIndex = 0;
            this.gridKritik.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewKritik});
            //
            // viewKritik
            //
            this.viewKritik.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colKAd,
            this.colKMarka,
            this.colKStok,
            this.colKKritik});
            this.viewKritik.GridControl = this.gridKritik;
            this.viewKritik.Name = "viewKritik";
            //
            // colKAd
            //
            this.colKAd.Caption = "Ürün";
            this.colKAd.FieldName = "Ad";
            this.colKAd.Name = "colKAd";
            this.colKAd.Visible = true;
            this.colKAd.VisibleIndex = 0;
            this.colKAd.Width = 200;
            //
            // colKMarka
            //
            this.colKMarka.Caption = "Marka";
            this.colKMarka.FieldName = "Marka.Ad";
            this.colKMarka.Name = "colKMarka";
            this.colKMarka.Visible = true;
            this.colKMarka.VisibleIndex = 1;
            this.colKMarka.Width = 90;
            //
            // colKStok
            //
            this.colKStok.Caption = "Stok";
            this.colKStok.FieldName = "StokMiktari";
            this.colKStok.Name = "colKStok";
            this.colKStok.Visible = true;
            this.colKStok.VisibleIndex = 2;
            this.colKStok.Width = 60;
            //
            // colKKritik
            //
            this.colKKritik.Caption = "Kritik Seviye";
            this.colKKritik.FieldName = "KritikStok";
            this.colKKritik.Name = "colKKritik";
            this.colKKritik.Visible = true;
            this.colKKritik.VisibleIndex = 3;
            this.colKKritik.Width = 80;
            //
            // PanoForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.tlpGrafikler);
            this.Controls.Add(this.tlpKartlar);
            this.Controls.Add(this.pnlBaslik);
            this.Name = "PanoForm";
            this.Text = "Gösterge Paneli";
            this.Load += new System.EventHandler(this.PanoForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlBaslik)).EndInit();
            this.pnlBaslik.ResumeLayout(false);
            this.pnlBaslik.PerformLayout();
            this.tlpKartlar.ResumeLayout(false);
            this.tlpGrafikler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpAylik)).EndInit();
            this.grpAylik.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartAylik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpKategori)).EndInit();
            this.grpKategori.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartKategori)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpEnCok)).EndInit();
            this.grpEnCok.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartEnCok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpKritik)).EndInit();
            this.grpKritik.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridKritik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewKritik)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlBaslik;
        private DevExpress.XtraEditors.LabelControl lblBaslik;
        private DevExpress.XtraEditors.LabelControl lblAltBaslik;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private System.Windows.Forms.TableLayoutPanel tlpKartlar;
        private PcOtomasyon.UI.OzetKart kartBugun;
        private PcOtomasyon.UI.OzetKart kartAy;
        private PcOtomasyon.UI.OzetKart kartStok;
        private PcOtomasyon.UI.OzetKart kartKritik;
        private System.Windows.Forms.TableLayoutPanel tlpGrafikler;
        private DevExpress.XtraEditors.GroupControl grpAylik;
        private DevExpress.XtraCharts.ChartControl chartAylik;
        private DevExpress.XtraEditors.GroupControl grpKategori;
        private DevExpress.XtraCharts.ChartControl chartKategori;
        private DevExpress.XtraEditors.GroupControl grpEnCok;
        private DevExpress.XtraCharts.ChartControl chartEnCok;
        private DevExpress.XtraEditors.GroupControl grpKritik;
        private DevExpress.XtraGrid.GridControl gridKritik;
        private DevExpress.XtraGrid.Views.Grid.GridView viewKritik;
        private DevExpress.XtraGrid.Columns.GridColumn colKAd;
        private DevExpress.XtraGrid.Columns.GridColumn colKMarka;
        private DevExpress.XtraGrid.Columns.GridColumn colKStok;
        private DevExpress.XtraGrid.Columns.GridColumn colKKritik;
    }
}
