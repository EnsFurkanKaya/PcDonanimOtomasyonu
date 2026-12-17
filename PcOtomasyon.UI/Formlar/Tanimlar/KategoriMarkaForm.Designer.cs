namespace PcOtomasyon.UI
{
    partial class KategoriMarkaForm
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
            this.chartKategori = new DevExpress.XtraCharts.ChartControl();
            this.grpKategori = new DevExpress.XtraEditors.GroupControl();
            this.gridKategori = new DevExpress.XtraGrid.GridControl();
            this.viewKategori = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colKategoriAd = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKategoriUrunSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKategoriToplamStok = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKategoriStokDegeri = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlKategori = new DevExpress.XtraEditors.PanelControl();
            this.btnKategoriEkle = new DevExpress.XtraEditors.SimpleButton();
            this.btnKategoriDuzenle = new DevExpress.XtraEditors.SimpleButton();
            this.btnKategoriSil = new DevExpress.XtraEditors.SimpleButton();
            this.grpMarka = new DevExpress.XtraEditors.GroupControl();
            this.gridMarka = new DevExpress.XtraGrid.GridControl();
            this.viewMarka = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colMarkaAd = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMarkaUrunSayisi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMarkaToplamStok = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMarkaStokDegeri = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlMarka = new DevExpress.XtraEditors.PanelControl();
            this.btnMarkaEkle = new DevExpress.XtraEditors.SimpleButton();
            this.btnMarkaDuzenle = new DevExpress.XtraEditors.SimpleButton();
            this.btnMarkaSil = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.grpKategori)).BeginInit();
            this.grpKategori.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridKategori)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewKategori)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlKategori)).BeginInit();
            this.pnlKategori.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpMarka)).BeginInit();
            this.grpMarka.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMarka)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewMarka)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlMarka)).BeginInit();
            this.pnlMarka.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartKategori)).BeginInit();
            this.SuspendLayout();
            // 
            // grpKategori
            // 
            this.grpKategori.Controls.Add(this.gridKategori);
            this.grpKategori.Controls.Add(this.chartKategori);
            this.grpKategori.Controls.Add(this.pnlKategori);
            this.grpKategori.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpKategori.Name = "grpKategori";
            this.grpKategori.Size = new System.Drawing.Size(560, 600);
            this.grpKategori.Text = "Kategoriler";
            // 
            // gridKategori
            // 
            this.gridKategori.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridKategori.MainView = this.viewKategori;
            this.gridKategori.Name = "gridKategori";
            this.gridKategori.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewKategori});
            // 
            // viewKategori
            // 
            this.viewKategori.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colKategoriAd,
            this.colKategoriUrunSayisi,
            this.colKategoriToplamStok,
            this.colKategoriStokDegeri});
            this.viewKategori.GridControl = this.gridKategori;
            this.viewKategori.Name = "viewKategori";
            this.viewKategori.DoubleClick += new System.EventHandler(this.btnKategoriDuzenle_Click);
            this.viewKategori.OptionsView.ShowFooter = true;
            // 
            // colKategoriAd
            // 
            this.colKategoriAd.Caption = "Kategori";
            this.colKategoriAd.FieldName = "Ad";
            this.colKategoriAd.Name = "colKategoriAd";
            this.colKategoriAd.Visible = true;
            this.colKategoriAd.VisibleIndex = 0;
            this.colKategoriAd.Width = 160;
            // 
            // colKategoriUrunSayisi
            // 
            this.colKategoriUrunSayisi.Caption = "Ürün Çeşidi";
            this.colKategoriUrunSayisi.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "UrunSayisi", "{0}")});
            this.colKategoriUrunSayisi.FieldName = "UrunSayisi";
            this.colKategoriUrunSayisi.Name = "colKategoriUrunSayisi";
            this.colKategoriUrunSayisi.Visible = true;
            this.colKategoriUrunSayisi.VisibleIndex = 1;
            this.colKategoriUrunSayisi.Width = 90;
            // 
            // colKategoriToplamStok
            // 
            this.colKategoriToplamStok.Caption = "Toplam Stok";
            this.colKategoriToplamStok.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ToplamStok", "{0}")});
            this.colKategoriToplamStok.FieldName = "ToplamStok";
            this.colKategoriToplamStok.Name = "colKategoriToplamStok";
            this.colKategoriToplamStok.Visible = true;
            this.colKategoriToplamStok.VisibleIndex = 2;
            this.colKategoriToplamStok.Width = 90;
            // 
            // colKategoriStokDegeri
            // 
            this.colKategoriStokDegeri.Caption = "Stok Değeri";
            this.colKategoriStokDegeri.DisplayFormat.FormatString = "c0";
            this.colKategoriStokDegeri.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colKategoriStokDegeri.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "StokDegeri", "{0:c0}")});
            this.colKategoriStokDegeri.FieldName = "StokDegeri";
            this.colKategoriStokDegeri.Name = "colKategoriStokDegeri";
            this.colKategoriStokDegeri.Visible = true;
            this.colKategoriStokDegeri.VisibleIndex = 3;
            this.colKategoriStokDegeri.Width = 120;
            // 
            // pnlKategori
            // 
            this.pnlKategori.Controls.Add(this.btnKategoriSil);
            this.pnlKategori.Controls.Add(this.btnKategoriDuzenle);
            this.pnlKategori.Controls.Add(this.btnKategoriEkle);
            this.pnlKategori.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlKategori.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlKategori.Name = "pnlKategori";
            this.pnlKategori.Size = new System.Drawing.Size(560, 52);
            // 
            // btnKategoriEkle
            // 
            this.btnKategoriEkle.ImageOptions.ImageUri.Uri = "Add";
            this.btnKategoriEkle.Location = new System.Drawing.Point(10, 10);
            this.btnKategoriEkle.Name = "btnKategoriEkle";
            this.btnKategoriEkle.Size = new System.Drawing.Size(110, 32);
            this.btnKategoriEkle.TabIndex = 0;
            this.btnKategoriEkle.Text = "Ekle";
            this.btnKategoriEkle.Click += new System.EventHandler(this.btnKategoriEkle_Click);
            // 
            // btnKategoriDuzenle
            // 
            this.btnKategoriDuzenle.ImageOptions.ImageUri.Uri = "Edit";
            this.btnKategoriDuzenle.Location = new System.Drawing.Point(126, 10);
            this.btnKategoriDuzenle.Name = "btnKategoriDuzenle";
            this.btnKategoriDuzenle.Size = new System.Drawing.Size(110, 32);
            this.btnKategoriDuzenle.TabIndex = 1;
            this.btnKategoriDuzenle.Text = "Düzenle";
            this.btnKategoriDuzenle.Click += new System.EventHandler(this.btnKategoriDuzenle_Click);
            // 
            // btnKategoriSil
            // 
            this.btnKategoriSil.ImageOptions.ImageUri.Uri = "Delete";
            this.btnKategoriSil.Location = new System.Drawing.Point(242, 10);
            this.btnKategoriSil.Name = "btnKategoriSil";
            this.btnKategoriSil.Size = new System.Drawing.Size(110, 32);
            this.btnKategoriSil.TabIndex = 2;
            this.btnKategoriSil.Text = "Sil";
            this.btnKategoriSil.Click += new System.EventHandler(this.btnKategoriSil_Click);
            // 
            // grpMarka
            // 
            this.grpMarka.Controls.Add(this.gridMarka);
            this.grpMarka.Controls.Add(this.pnlMarka);
            this.grpMarka.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMarka.Name = "grpMarka";
            this.grpMarka.Size = new System.Drawing.Size(520, 600);
            this.grpMarka.Text = "Markalar";
            // 
            // gridMarka
            // 
            this.gridMarka.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMarka.MainView = this.viewMarka;
            this.gridMarka.Name = "gridMarka";
            this.gridMarka.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewMarka});
            // 
            // viewMarka
            // 
            this.viewMarka.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colMarkaAd,
            this.colMarkaUrunSayisi,
            this.colMarkaToplamStok,
            this.colMarkaStokDegeri});
            this.viewMarka.GridControl = this.gridMarka;
            this.viewMarka.Name = "viewMarka";
            this.viewMarka.DoubleClick += new System.EventHandler(this.btnMarkaDuzenle_Click);
            this.viewMarka.OptionsView.ShowFooter = true;
            // 
            // colMarkaAd
            // 
            this.colMarkaAd.Caption = "Marka";
            this.colMarkaAd.FieldName = "Ad";
            this.colMarkaAd.Name = "colMarkaAd";
            this.colMarkaAd.Visible = true;
            this.colMarkaAd.VisibleIndex = 0;
            this.colMarkaAd.Width = 160;
            // 
            // colMarkaUrunSayisi
            // 
            this.colMarkaUrunSayisi.Caption = "Ürün Çeşidi";
            this.colMarkaUrunSayisi.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "UrunSayisi", "{0}")});
            this.colMarkaUrunSayisi.FieldName = "UrunSayisi";
            this.colMarkaUrunSayisi.Name = "colMarkaUrunSayisi";
            this.colMarkaUrunSayisi.Visible = true;
            this.colMarkaUrunSayisi.VisibleIndex = 1;
            this.colMarkaUrunSayisi.Width = 90;
            // 
            // colMarkaToplamStok
            // 
            this.colMarkaToplamStok.Caption = "Toplam Stok";
            this.colMarkaToplamStok.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ToplamStok", "{0}")});
            this.colMarkaToplamStok.FieldName = "ToplamStok";
            this.colMarkaToplamStok.Name = "colMarkaToplamStok";
            this.colMarkaToplamStok.Visible = true;
            this.colMarkaToplamStok.VisibleIndex = 2;
            this.colMarkaToplamStok.Width = 90;
            // 
            // colMarkaStokDegeri
            // 
            this.colMarkaStokDegeri.Caption = "Stok Değeri";
            this.colMarkaStokDegeri.DisplayFormat.FormatString = "c0";
            this.colMarkaStokDegeri.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colMarkaStokDegeri.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "StokDegeri", "{0:c0}")});
            this.colMarkaStokDegeri.FieldName = "StokDegeri";
            this.colMarkaStokDegeri.Name = "colMarkaStokDegeri";
            this.colMarkaStokDegeri.Visible = true;
            this.colMarkaStokDegeri.VisibleIndex = 3;
            this.colMarkaStokDegeri.Width = 120;
            // 
            // pnlMarka
            // 
            this.pnlMarka.Controls.Add(this.btnMarkaSil);
            this.pnlMarka.Controls.Add(this.btnMarkaDuzenle);
            this.pnlMarka.Controls.Add(this.btnMarkaEkle);
            this.pnlMarka.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlMarka.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlMarka.Name = "pnlMarka";
            this.pnlMarka.Size = new System.Drawing.Size(520, 52);
            // 
            // btnMarkaEkle
            // 
            this.btnMarkaEkle.ImageOptions.ImageUri.Uri = "Add";
            this.btnMarkaEkle.Location = new System.Drawing.Point(10, 10);
            this.btnMarkaEkle.Name = "btnMarkaEkle";
            this.btnMarkaEkle.Size = new System.Drawing.Size(110, 32);
            this.btnMarkaEkle.TabIndex = 0;
            this.btnMarkaEkle.Text = "Ekle";
            this.btnMarkaEkle.Click += new System.EventHandler(this.btnMarkaEkle_Click);
            // 
            // btnMarkaDuzenle
            // 
            this.btnMarkaDuzenle.ImageOptions.ImageUri.Uri = "Edit";
            this.btnMarkaDuzenle.Location = new System.Drawing.Point(126, 10);
            this.btnMarkaDuzenle.Name = "btnMarkaDuzenle";
            this.btnMarkaDuzenle.Size = new System.Drawing.Size(110, 32);
            this.btnMarkaDuzenle.TabIndex = 1;
            this.btnMarkaDuzenle.Text = "Düzenle";
            this.btnMarkaDuzenle.Click += new System.EventHandler(this.btnMarkaDuzenle_Click);
            // 
            // btnMarkaSil
            // 
            this.btnMarkaSil.ImageOptions.ImageUri.Uri = "Delete";
            this.btnMarkaSil.Location = new System.Drawing.Point(242, 10);
            this.btnMarkaSil.Name = "btnMarkaSil";
            this.btnMarkaSil.Size = new System.Drawing.Size(110, 32);
            this.btnMarkaSil.TabIndex = 2;
            this.btnMarkaSil.Text = "Sil";
            this.btnMarkaSil.Click += new System.EventHandler(this.btnMarkaSil_Click);
            // 
            // chartKategori
            // 
            this.chartKategori.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.chartKategori.Name = "chartKategori";
            this.chartKategori.Size = new System.Drawing.Size(556, 300);
            this.chartKategori.TabIndex = 2;
            // 
            // KategoriMarkaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 600);
            this.Controls.Add(this.grpMarka);
            this.Controls.Add(this.grpKategori);
            this.Name = "KategoriMarkaForm";
            this.Text = "Kategori ve Markalar";
            this.Load += new System.EventHandler(this.KategoriMarkaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grpKategori)).EndInit();
            this.grpKategori.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridKategori)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewKategori)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlKategori)).EndInit();
            this.pnlKategori.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpMarka)).EndInit();
            this.grpMarka.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMarka)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewMarka)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlMarka)).EndInit();
            this.pnlMarka.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartKategori)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraCharts.ChartControl chartKategori;
        private DevExpress.XtraEditors.GroupControl grpKategori;
        private DevExpress.XtraGrid.GridControl gridKategori;
        private DevExpress.XtraGrid.Views.Grid.GridView viewKategori;
        private DevExpress.XtraEditors.PanelControl pnlKategori;
        private DevExpress.XtraGrid.Columns.GridColumn colKategoriAd;
        private DevExpress.XtraGrid.Columns.GridColumn colKategoriUrunSayisi;
        private DevExpress.XtraGrid.Columns.GridColumn colKategoriToplamStok;
        private DevExpress.XtraGrid.Columns.GridColumn colKategoriStokDegeri;
        private DevExpress.XtraEditors.SimpleButton btnKategoriEkle;
        private DevExpress.XtraEditors.SimpleButton btnKategoriDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnKategoriSil;
        private DevExpress.XtraEditors.GroupControl grpMarka;
        private DevExpress.XtraGrid.GridControl gridMarka;
        private DevExpress.XtraGrid.Views.Grid.GridView viewMarka;
        private DevExpress.XtraEditors.PanelControl pnlMarka;
        private DevExpress.XtraGrid.Columns.GridColumn colMarkaAd;
        private DevExpress.XtraGrid.Columns.GridColumn colMarkaUrunSayisi;
        private DevExpress.XtraGrid.Columns.GridColumn colMarkaToplamStok;
        private DevExpress.XtraGrid.Columns.GridColumn colMarkaStokDegeri;
        private DevExpress.XtraEditors.SimpleButton btnMarkaEkle;
        private DevExpress.XtraEditors.SimpleButton btnMarkaDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnMarkaSil;
    }
}
