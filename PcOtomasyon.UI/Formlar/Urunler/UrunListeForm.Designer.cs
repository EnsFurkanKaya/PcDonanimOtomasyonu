namespace PcOtomasyon.UI
{
    partial class UrunListeForm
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
            this.pnlUst = new DevExpress.XtraEditors.PanelControl();
            this.chkKritik = new DevExpress.XtraEditors.CheckEdit();
            this.btnPdf = new DevExpress.XtraEditors.SimpleButton();
            this.btnExcel = new DevExpress.XtraEditors.SimpleButton();
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();
            this.btnStokEkle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            this.btnEkle = new DevExpress.XtraEditors.SimpleButton();
            this.gridUrunler = new DevExpress.XtraGrid.GridControl();
            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colTur = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAd = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMarka = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKategori = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colOzet = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFiyat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colStok = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKritikStok = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPuan = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkKritik.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridUrunler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            this.SuspendLayout();
            //
            // pnlUst
            //
            this.pnlUst.Controls.Add(this.chkKritik);
            this.pnlUst.Controls.Add(this.btnPdf);
            this.pnlUst.Controls.Add(this.btnExcel);
            this.pnlUst.Controls.Add(this.btnYenile);
            this.pnlUst.Controls.Add(this.btnStokEkle);
            this.pnlUst.Controls.Add(this.btnSil);
            this.pnlUst.Controls.Add(this.btnDuzenle);
            this.pnlUst.Controls.Add(this.btnEkle);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1100, 52);
            this.pnlUst.TabIndex = 0;
            //
            // btnEkle
            //
            this.btnEkle.ImageOptions.ImageUri.Uri = "Add";
            this.btnEkle.Location = new System.Drawing.Point(10, 10);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(110, 32);
            this.btnEkle.TabIndex = 0;
            this.btnEkle.Text = "Yeni Ürün";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            //
            // btnDuzenle
            //
            this.btnDuzenle.ImageOptions.ImageUri.Uri = "Edit";
            this.btnDuzenle.Location = new System.Drawing.Point(126, 10);
            this.btnDuzenle.Name = "btnDuzenle";
            this.btnDuzenle.Size = new System.Drawing.Size(110, 32);
            this.btnDuzenle.TabIndex = 1;
            this.btnDuzenle.Text = "Düzenle";
            this.btnDuzenle.Click += new System.EventHandler(this.btnDuzenle_Click);
            //
            // btnSil
            //
            this.btnSil.ImageOptions.ImageUri.Uri = "Delete";
            this.btnSil.Location = new System.Drawing.Point(242, 10);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(110, 32);
            this.btnSil.TabIndex = 2;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            //
            // btnStokEkle
            //
            this.btnStokEkle.ImageOptions.ImageUri.Uri = "AddItem";
            this.btnStokEkle.Location = new System.Drawing.Point(358, 10);
            this.btnStokEkle.Name = "btnStokEkle";
            this.btnStokEkle.Size = new System.Drawing.Size(110, 32);
            this.btnStokEkle.TabIndex = 3;
            this.btnStokEkle.Text = "Stok Ekle";
            this.btnStokEkle.Click += new System.EventHandler(this.btnStokEkle_Click);
            //
            // btnYenile
            //
            this.btnYenile.ImageOptions.ImageUri.Uri = "Refresh";
            this.btnYenile.Location = new System.Drawing.Point(474, 10);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(110, 32);
            this.btnYenile.TabIndex = 4;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            //
            // btnExcel
            //
            this.btnExcel.ImageOptions.ImageUri.Uri = "ExportToXLSX";
            this.btnExcel.Location = new System.Drawing.Point(590, 10);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(110, 32);
            this.btnExcel.TabIndex = 5;
            this.btnExcel.Text = "Excel";
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            //
            // btnPdf
            //
            this.btnPdf.ImageOptions.ImageUri.Uri = "ExportToPDF";
            this.btnPdf.Location = new System.Drawing.Point(706, 10);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(110, 32);
            this.btnPdf.TabIndex = 6;
            this.btnPdf.Text = "PDF";
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            //
            // chkKritik
            //
            this.chkKritik.Location = new System.Drawing.Point(836, 16);
            this.chkKritik.Name = "chkKritik";
            this.chkKritik.Properties.Caption = "Sadece kritik stok";
            this.chkKritik.Size = new System.Drawing.Size(160, 20);
            this.chkKritik.TabIndex = 7;
            this.chkKritik.CheckedChanged += new System.EventHandler(this.chkKritik_CheckedChanged);
            //
            // gridUrunler
            //
            this.gridUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridUrunler.Location = new System.Drawing.Point(0, 52);
            this.gridUrunler.MainView = this.gridView;
            this.gridUrunler.Name = "gridUrunler";
            this.gridUrunler.Size = new System.Drawing.Size(1100, 548);
            this.gridUrunler.TabIndex = 1;
            this.gridUrunler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView});
            //
            // gridView
            //
            this.gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colTur,
            this.colAd,
            this.colMarka,
            this.colKategori,
            this.colOzet,
            this.colFiyat,
            this.colStok,
            this.colKritikStok,
            this.colPuan});
            this.gridView.GridControl = this.gridUrunler;
            this.gridView.Name = "gridView";
            this.gridView.OptionsView.ShowFooter = true;
            this.gridView.RowStyle += new DevExpress.XtraGrid.Views.Grid.RowStyleEventHandler(this.gridView_RowStyle);
            this.gridView.CustomUnboundColumnData += new DevExpress.XtraGrid.Views.Base.CustomColumnDataEventHandler(this.gridView_CustomUnboundColumnData);
            this.gridView.DoubleClick += new System.EventHandler(this.gridView_DoubleClick);
            //
            // colTur
            //
            this.colTur.Caption = "Tür";
            this.colTur.FieldName = "UrunTipiAdi";
            this.colTur.Name = "colTur";
            this.colTur.Visible = true;
            this.colTur.VisibleIndex = 0;
            this.colTur.Width = 90;
            //
            // colAd
            //
            this.colAd.Caption = "Ürün Adı";
            this.colAd.FieldName = "Ad";
            this.colAd.Name = "colAd";
            this.colAd.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "Ad", "{0} ürün")});
            this.colAd.Visible = true;
            this.colAd.VisibleIndex = 1;
            this.colAd.Width = 230;
            //
            // colMarka
            //
            this.colMarka.Caption = "Marka";
            this.colMarka.FieldName = "Marka.Ad";
            this.colMarka.Name = "colMarka";
            this.colMarka.Visible = true;
            this.colMarka.VisibleIndex = 2;
            this.colMarka.Width = 100;
            //
            // colKategori
            //
            this.colKategori.Caption = "Kategori";
            this.colKategori.FieldName = "Kategori.Ad";
            this.colKategori.Name = "colKategori";
            this.colKategori.Visible = true;
            this.colKategori.VisibleIndex = 3;
            this.colKategori.Width = 110;
            //
            // colOzet
            //
            this.colOzet.Caption = "Teknik Özellikler";
            this.colOzet.FieldName = "TeknikOzetMetni";
            this.colOzet.Name = "colOzet";
            this.colOzet.UnboundDataType = typeof(string);
            this.colOzet.Visible = true;
            this.colOzet.VisibleIndex = 4;
            this.colOzet.Width = 220;
            //
            // colFiyat
            //
            this.colFiyat.Caption = "Fiyat";
            this.colFiyat.DisplayFormat.FormatString = "c2";
            this.colFiyat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colFiyat.FieldName = "Fiyat";
            this.colFiyat.Name = "colFiyat";
            this.colFiyat.Visible = true;
            this.colFiyat.VisibleIndex = 5;
            this.colFiyat.Width = 100;
            //
            // colStok
            //
            this.colStok.Caption = "Stok";
            this.colStok.FieldName = "StokMiktari";
            this.colStok.Name = "colStok";
            this.colStok.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "StokMiktari", "Toplam: {0}")});
            this.colStok.Visible = true;
            this.colStok.VisibleIndex = 6;
            this.colStok.Width = 80;
            //
            // colKritikStok
            //
            this.colKritikStok.Caption = "Kritik Seviye";
            this.colKritikStok.FieldName = "KritikStok";
            this.colKritikStok.Name = "colKritikStok";
            this.colKritikStok.Visible = true;
            this.colKritikStok.VisibleIndex = 7;
            this.colKritikStok.Width = 80;
            //
            // colPuan
            //
            this.colPuan.Caption = "Performans Puanı";
            this.colPuan.FieldName = "PerformansPuani";
            this.colPuan.Name = "colPuan";
            this.colPuan.Visible = true;
            this.colPuan.VisibleIndex = 8;
            this.colPuan.Width = 100;
            //
            // UrunListeForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.gridUrunler);
            this.Controls.Add(this.pnlUst);
            this.Name = "UrunListeForm";
            this.Text = "Ürünler";
            this.Load += new System.EventHandler(this.UrunListeForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            this.pnlUst.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chkKritik.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridUrunler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnStokEkle;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraEditors.SimpleButton btnPdf;
        private DevExpress.XtraEditors.CheckEdit chkKritik;
        private DevExpress.XtraGrid.GridControl gridUrunler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraGrid.Columns.GridColumn colTur;
        private DevExpress.XtraGrid.Columns.GridColumn colAd;
        private DevExpress.XtraGrid.Columns.GridColumn colMarka;
        private DevExpress.XtraGrid.Columns.GridColumn colKategori;
        private DevExpress.XtraGrid.Columns.GridColumn colOzet;
        private DevExpress.XtraGrid.Columns.GridColumn colFiyat;
        private DevExpress.XtraGrid.Columns.GridColumn colStok;
        private DevExpress.XtraGrid.Columns.GridColumn colKritikStok;
        private DevExpress.XtraGrid.Columns.GridColumn colPuan;
    }
}
