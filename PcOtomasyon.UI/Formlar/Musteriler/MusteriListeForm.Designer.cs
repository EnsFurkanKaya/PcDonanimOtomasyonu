namespace PcOtomasyon.UI
{
    partial class MusteriListeForm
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
            this.btnEkle = new DevExpress.XtraEditors.SimpleButton();
            this.btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnYenile = new DevExpress.XtraEditors.SimpleButton();
            this.btnExcel = new DevExpress.XtraEditors.SimpleButton();
            this.btnPdf = new DevExpress.XtraEditors.SimpleButton();
            this.gridMusteriler = new DevExpress.XtraGrid.GridControl();
            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colAdSoyad = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTelefon = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEposta = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAdres = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSatisSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colToplamHarcama = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSonAlisveris = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKayitTarihi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grpSatislar = new DevExpress.XtraEditors.GroupControl();
            this.gridSatislar = new DevExpress.XtraGrid.GridControl();
            this.viewSatislar = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colSFisNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSOdeme = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSAdet = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSToplam = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSUrunler = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMusteriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpSatislar)).BeginInit();
            this.grpSatislar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSatislar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewSatislar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.Controls.Add(this.btnPdf);
            this.pnlUst.Controls.Add(this.btnExcel);
            this.pnlUst.Controls.Add(this.btnYenile);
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
            this.btnEkle.Text = "Yeni Müşteri";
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
            // btnYenile
            // 
            this.btnYenile.ImageOptions.ImageUri.Uri = "Refresh";
            this.btnYenile.Location = new System.Drawing.Point(358, 10);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(110, 32);
            this.btnYenile.TabIndex = 3;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // btnExcel
            // 
            this.btnExcel.ImageOptions.ImageUri.Uri = "ExportToXLSX";
            this.btnExcel.Location = new System.Drawing.Point(474, 10);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(110, 32);
            this.btnExcel.TabIndex = 4;
            this.btnExcel.Text = "Excel";
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // btnPdf
            // 
            this.btnPdf.ImageOptions.ImageUri.Uri = "ExportToPDF";
            this.btnPdf.Location = new System.Drawing.Point(590, 10);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(110, 32);
            this.btnPdf.TabIndex = 5;
            this.btnPdf.Text = "PDF";
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            // 
            // gridMusteriler
            // 
            this.gridMusteriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMusteriler.Location = new System.Drawing.Point(0, 52);
            this.gridMusteriler.MainView = this.gridView;
            this.gridMusteriler.Name = "gridMusteriler";
            this.gridMusteriler.Size = new System.Drawing.Size(1100, 628);
            this.gridMusteriler.TabIndex = 1;
            this.gridMusteriler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView});
            // 
            // gridView
            // 
            this.gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colAdSoyad,
            this.colTelefon,
            this.colEposta,
            this.colAdres,
            this.colSatisSayisi,
            this.colToplamHarcama,
            this.colSonAlisveris,
            this.colKayitTarihi});
            this.gridView.GridControl = this.gridMusteriler;
            this.gridView.Name = "gridView";
            this.gridView.OptionsView.ShowFooter = true;
            this.gridView.DoubleClick += new System.EventHandler(this.gridView_DoubleClick);
            this.gridView.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView_FocusedRowChanged);
            // 
            // colAdSoyad
            // 
            this.colAdSoyad.Caption = "Müşteri";
            this.colAdSoyad.FieldName = "AdSoyad";
            this.colAdSoyad.Name = "colAdSoyad";
            this.colAdSoyad.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "AdSoyad", "{0} müşteri")});
            this.colAdSoyad.Visible = true;
            this.colAdSoyad.VisibleIndex = 0;
            this.colAdSoyad.Width = 170;
            // 
            // colTelefon
            // 
            this.colTelefon.Caption = "Telefon";
            this.colTelefon.FieldName = "Telefon";
            this.colTelefon.Name = "colTelefon";
            this.colTelefon.Visible = true;
            this.colTelefon.VisibleIndex = 1;
            this.colTelefon.Width = 110;
            // 
            // colEposta
            // 
            this.colEposta.Caption = "E-posta";
            this.colEposta.FieldName = "Eposta";
            this.colEposta.Name = "colEposta";
            this.colEposta.Visible = true;
            this.colEposta.VisibleIndex = 2;
            this.colEposta.Width = 170;
            // 
            // colAdres
            // 
            this.colAdres.Caption = "Adres";
            this.colAdres.FieldName = "Adres";
            this.colAdres.Name = "colAdres";
            this.colAdres.Visible = true;
            this.colAdres.VisibleIndex = 3;
            this.colAdres.Width = 120;
            // 
            // colSatisSayisi
            // 
            this.colSatisSayisi.Caption = "Satış Sayısı";
            this.colSatisSayisi.FieldName = "SatisSayisi";
            this.colSatisSayisi.Name = "colSatisSayisi";
            this.colSatisSayisi.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "SatisSayisi", "{0} satış")});
            this.colSatisSayisi.Visible = true;
            this.colSatisSayisi.VisibleIndex = 4;
            this.colSatisSayisi.Width = 90;
            // 
            // colToplamHarcama
            // 
            this.colToplamHarcama.Caption = "Toplam Harcama";
            this.colToplamHarcama.DisplayFormat.FormatString = "c0";
            this.colToplamHarcama.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colToplamHarcama.FieldName = "ToplamHarcama";
            this.colToplamHarcama.Name = "colToplamHarcama";
            this.colToplamHarcama.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ToplamHarcama", "{0:c0}")});
            this.colToplamHarcama.Visible = true;
            this.colToplamHarcama.VisibleIndex = 5;
            this.colToplamHarcama.Width = 120;
            // 
            // colSonAlisveris
            // 
            this.colSonAlisveris.Caption = "Son Alışveriş";
            this.colSonAlisveris.DisplayFormat.FormatString = "dd.MM.yyyy";
            this.colSonAlisveris.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colSonAlisveris.FieldName = "SonAlisveris";
            this.colSonAlisveris.Name = "colSonAlisveris";
            this.colSonAlisveris.Visible = true;
            this.colSonAlisveris.VisibleIndex = 6;
            this.colSonAlisveris.Width = 110;
            // 
            // colKayitTarihi
            // 
            this.colKayitTarihi.Caption = "Kayıt Tarihi";
            this.colKayitTarihi.DisplayFormat.FormatString = "dd.MM.yyyy";
            this.colKayitTarihi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colKayitTarihi.FieldName = "KayitTarihi";
            this.colKayitTarihi.Name = "colKayitTarihi";
            this.colKayitTarihi.Visible = true;
            this.colKayitTarihi.VisibleIndex = 7;
            this.colKayitTarihi.Width = 100;
            // 
            // grpSatislar
            // 
            this.grpSatislar.Controls.Add(this.gridSatislar);
            this.grpSatislar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpSatislar.Name = "grpSatislar";
            this.grpSatislar.Size = new System.Drawing.Size(1100, 260);
            this.grpSatislar.TabIndex = 2;
            this.grpSatislar.Text = "Seçili Müşterinin Alışverişleri";
            // 
            // gridSatislar
            // 
            this.gridSatislar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSatislar.MainView = this.viewSatislar;
            this.gridSatislar.Name = "gridSatislar";
            this.gridSatislar.TabIndex = 0;
            this.gridSatislar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewSatislar});
            // 
            // viewSatislar
            // 
            this.viewSatislar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colSFisNo,
            this.colSTarih,
            this.colSOdeme,
            this.colSAdet,
            this.colSToplam,
            this.colSUrunler});
            this.viewSatislar.GridControl = this.gridSatislar;
            this.viewSatislar.Name = "viewSatislar";
            this.viewSatislar.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.viewSatislar_CustomColumnDisplayText);
            // 
            // colSFisNo
            // 
            this.colSFisNo.Caption = "Fiş No";
            this.colSFisNo.FieldName = "FisNo";
            this.colSFisNo.Name = "colSFisNo";
            this.colSFisNo.Visible = true;
            this.colSFisNo.VisibleIndex = 0;
            this.colSFisNo.Width = 70;
            // 
            // colSTarih
            // 
            this.colSTarih.Caption = "Tarih";
            this.colSTarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.colSTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colSTarih.FieldName = "Tarih";
            this.colSTarih.Name = "colSTarih";
            this.colSTarih.Visible = true;
            this.colSTarih.VisibleIndex = 1;
            this.colSTarih.Width = 130;
            // 
            // colSOdeme
            // 
            this.colSOdeme.Caption = "Ödeme";
            this.colSOdeme.FieldName = "OdemeTipi";
            this.colSOdeme.Name = "colSOdeme";
            this.colSOdeme.Visible = true;
            this.colSOdeme.VisibleIndex = 2;
            this.colSOdeme.Width = 100;
            // 
            // colSAdet
            // 
            this.colSAdet.Caption = "Ürün Adedi";
            this.colSAdet.FieldName = "UrunAdedi";
            this.colSAdet.Name = "colSAdet";
            this.colSAdet.Visible = true;
            this.colSAdet.VisibleIndex = 3;
            this.colSAdet.Width = 80;
            // 
            // colSToplam
            // 
            this.colSToplam.Caption = "Tutar";
            this.colSToplam.DisplayFormat.FormatString = "c2";
            this.colSToplam.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSToplam.FieldName = "ToplamTutar";
            this.colSToplam.Name = "colSToplam";
            this.colSToplam.Visible = true;
            this.colSToplam.VisibleIndex = 4;
            this.colSToplam.Width = 110;
            // 
            // colSUrunler
            // 
            this.colSUrunler.Caption = "Ürünler";
            this.colSUrunler.FieldName = "Urunler";
            this.colSUrunler.Name = "colSUrunler";
            this.colSUrunler.Visible = true;
            this.colSUrunler.VisibleIndex = 5;
            this.colSUrunler.Width = 520;
            // 
            // MusteriListeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.gridMusteriler);
            this.Controls.Add(this.grpSatislar);
            this.Controls.Add(this.pnlUst);
            this.Name = "MusteriListeForm";
            this.Text = "Müşteriler";
            this.Load += new System.EventHandler(this.MusteriListeForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            this.pnlUst.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMusteriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpSatislar)).EndInit();
            this.grpSatislar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSatislar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewSatislar)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.GroupControl grpSatislar;
        private DevExpress.XtraGrid.GridControl gridSatislar;
        private DevExpress.XtraGrid.Views.Grid.GridView viewSatislar;
        private DevExpress.XtraGrid.Columns.GridColumn colSFisNo;
        private DevExpress.XtraGrid.Columns.GridColumn colSTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colSOdeme;
        private DevExpress.XtraGrid.Columns.GridColumn colSAdet;
        private DevExpress.XtraGrid.Columns.GridColumn colSToplam;
        private DevExpress.XtraGrid.Columns.GridColumn colSUrunler;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnYenile;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraEditors.SimpleButton btnPdf;
        private DevExpress.XtraGrid.GridControl gridMusteriler;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraGrid.Columns.GridColumn colAdSoyad;
        private DevExpress.XtraGrid.Columns.GridColumn colTelefon;
        private DevExpress.XtraGrid.Columns.GridColumn colEposta;
        private DevExpress.XtraGrid.Columns.GridColumn colAdres;
        private DevExpress.XtraGrid.Columns.GridColumn colSatisSayisi;
        private DevExpress.XtraGrid.Columns.GridColumn colToplamHarcama;
        private DevExpress.XtraGrid.Columns.GridColumn colSonAlisveris;
        private DevExpress.XtraGrid.Columns.GridColumn colKayitTarihi;
    }
}
