namespace PcOtomasyon.UI
{
    partial class SatisForm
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
            this.pnlBilgi = new DevExpress.XtraEditors.PanelControl();
            this.lblMusteri = new DevExpress.XtraEditors.LabelControl();
            this.lkpMusteri = new DevExpress.XtraEditors.LookUpEdit();
            this.btnYeniMusteri = new DevExpress.XtraEditors.SimpleButton();
            this.lblOdeme = new DevExpress.XtraEditors.LabelControl();
            this.rgOdeme = new DevExpress.XtraEditors.RadioGroup();
            this.grpUrunler = new DevExpress.XtraEditors.GroupControl();
            this.gridUrunler = new DevExpress.XtraGrid.GridControl();
            this.viewUrunler = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colUAd = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUMarka = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUKategori = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUFiyat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUStok = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlSepeteEkle = new DevExpress.XtraEditors.PanelControl();
            this.lblAdet = new DevExpress.XtraEditors.LabelControl();
            this.spnAdet = new DevExpress.XtraEditors.SpinEdit();
            this.btnSepeteEkle = new DevExpress.XtraEditors.SimpleButton();
            this.grpSepet = new DevExpress.XtraEditors.GroupControl();
            this.gridSepet = new DevExpress.XtraGrid.GridControl();
            this.viewSepet = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colSUrun = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSAdet = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSFiyat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSAraToplam = new DevExpress.XtraGrid.Columns.GridColumn();
            this.pnlUyum = new DevExpress.XtraEditors.GroupControl();
            this.lblUyum = new DevExpress.XtraEditors.LabelControl();
            this.pnlToplam = new DevExpress.XtraEditors.PanelControl();
            this.btnCikar = new DevExpress.XtraEditors.SimpleButton();
            this.btnTemizle = new DevExpress.XtraEditors.SimpleButton();
            this.lblToplam = new DevExpress.XtraEditors.LabelControl();
            this.btnTamamla = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.pnlBilgi)).BeginInit();
            this.pnlBilgi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpMusteri.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rgOdeme.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpUrunler)).BeginInit();
            this.grpUrunler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridUrunler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewUrunler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSepeteEkle)).BeginInit();
            this.pnlSepeteEkle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spnAdet.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpSepet)).BeginInit();
            this.grpSepet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSepet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewSepet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUyum)).BeginInit();
            this.pnlUyum.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlToplam)).BeginInit();
            this.pnlToplam.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlBilgi
            //
            this.pnlBilgi.Controls.Add(this.rgOdeme);
            this.pnlBilgi.Controls.Add(this.lblOdeme);
            this.pnlBilgi.Controls.Add(this.btnYeniMusteri);
            this.pnlBilgi.Controls.Add(this.lkpMusteri);
            this.pnlBilgi.Controls.Add(this.lblMusteri);
            this.pnlBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBilgi.Location = new System.Drawing.Point(0, 0);
            this.pnlBilgi.Name = "pnlBilgi";
            this.pnlBilgi.Size = new System.Drawing.Size(1200, 60);
            this.pnlBilgi.TabIndex = 0;
            //
            // lblMusteri
            //
            this.lblMusteri.Location = new System.Drawing.Point(14, 22);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.Size = new System.Drawing.Size(45, 13);
            this.lblMusteri.TabIndex = 0;
            this.lblMusteri.Text = "Müşteri:";
            //
            // lkpMusteri
            //
            this.lkpMusteri.Location = new System.Drawing.Point(70, 18);
            this.lkpMusteri.Name = "lkpMusteri";
            this.lkpMusteri.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lkpMusteri.Size = new System.Drawing.Size(300, 20);
            this.lkpMusteri.TabIndex = 1;
            //
            // btnYeniMusteri
            //
            this.btnYeniMusteri.ImageOptions.ImageUri.Uri = "Add";
            this.btnYeniMusteri.Location = new System.Drawing.Point(380, 12);
            this.btnYeniMusteri.Name = "btnYeniMusteri";
            this.btnYeniMusteri.Size = new System.Drawing.Size(130, 32);
            this.btnYeniMusteri.TabIndex = 2;
            this.btnYeniMusteri.Text = "Yeni Müşteri";
            this.btnYeniMusteri.Click += new System.EventHandler(this.btnYeniMusteri_Click);
            //
            // lblOdeme
            //
            this.lblOdeme.Location = new System.Drawing.Point(546, 22);
            this.lblOdeme.Name = "lblOdeme";
            this.lblOdeme.Size = new System.Drawing.Size(40, 13);
            this.lblOdeme.TabIndex = 3;
            this.lblOdeme.Text = "Ödeme:";
            //
            // rgOdeme
            //
            this.rgOdeme.Location = new System.Drawing.Point(596, 12);
            this.rgOdeme.Name = "rgOdeme";
            this.rgOdeme.Properties.Columns = 3;
            this.rgOdeme.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Nakit"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Kredi Kartı"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(3, "Havale")});
            this.rgOdeme.Size = new System.Drawing.Size(340, 32);
            this.rgOdeme.TabIndex = 4;
            //
            // grpUrunler
            //
            this.grpUrunler.Controls.Add(this.gridUrunler);
            this.grpUrunler.Controls.Add(this.pnlSepeteEkle);
            this.grpUrunler.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpUrunler.Location = new System.Drawing.Point(0, 60);
            this.grpUrunler.Name = "grpUrunler";
            this.grpUrunler.Size = new System.Drawing.Size(600, 600);
            this.grpUrunler.TabIndex = 1;
            this.grpUrunler.Text = "Stoktaki Ürünler (sepete eklemek için çift tıklayın)";
            //
            // gridUrunler
            //
            this.gridUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridUrunler.MainView = this.viewUrunler;
            this.gridUrunler.Name = "gridUrunler";
            this.gridUrunler.TabIndex = 0;
            this.gridUrunler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewUrunler});
            //
            // viewUrunler
            //
            this.viewUrunler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colUAd,
            this.colUMarka,
            this.colUKategori,
            this.colUFiyat,
            this.colUStok});
            this.viewUrunler.GridControl = this.gridUrunler;
            this.viewUrunler.Name = "viewUrunler";
            this.viewUrunler.DoubleClick += new System.EventHandler(this.viewUrunler_DoubleClick);
            //
            // colUAd
            //
            this.colUAd.Caption = "Ürün";
            this.colUAd.FieldName = "Ad";
            this.colUAd.Name = "colUAd";
            this.colUAd.Visible = true;
            this.colUAd.VisibleIndex = 0;
            this.colUAd.Width = 200;
            //
            // colUMarka
            //
            this.colUMarka.Caption = "Marka";
            this.colUMarka.FieldName = "Marka.Ad";
            this.colUMarka.Name = "colUMarka";
            this.colUMarka.Visible = true;
            this.colUMarka.VisibleIndex = 1;
            this.colUMarka.Width = 90;
            //
            // colUKategori
            //
            this.colUKategori.Caption = "Kategori";
            this.colUKategori.FieldName = "Kategori.Ad";
            this.colUKategori.Name = "colUKategori";
            this.colUKategori.Visible = true;
            this.colUKategori.VisibleIndex = 2;
            this.colUKategori.Width = 100;
            //
            // colUFiyat
            //
            this.colUFiyat.Caption = "Fiyat";
            this.colUFiyat.DisplayFormat.FormatString = "c2";
            this.colUFiyat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colUFiyat.FieldName = "Fiyat";
            this.colUFiyat.Name = "colUFiyat";
            this.colUFiyat.Visible = true;
            this.colUFiyat.VisibleIndex = 3;
            this.colUFiyat.Width = 90;
            //
            // colUStok
            //
            this.colUStok.Caption = "Stok";
            this.colUStok.FieldName = "StokMiktari";
            this.colUStok.Name = "colUStok";
            this.colUStok.Visible = true;
            this.colUStok.VisibleIndex = 4;
            this.colUStok.Width = 60;
            //
            // pnlSepeteEkle
            //
            this.pnlSepeteEkle.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlSepeteEkle.Controls.Add(this.btnSepeteEkle);
            this.pnlSepeteEkle.Controls.Add(this.spnAdet);
            this.pnlSepeteEkle.Controls.Add(this.lblAdet);
            this.pnlSepeteEkle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSepeteEkle.Name = "pnlSepeteEkle";
            this.pnlSepeteEkle.Size = new System.Drawing.Size(636, 56);
            this.pnlSepeteEkle.TabIndex = 1;
            //
            // lblAdet
            //
            this.lblAdet.Location = new System.Drawing.Point(12, 21);
            this.lblAdet.Name = "lblAdet";
            this.lblAdet.Size = new System.Drawing.Size(30, 13);
            this.lblAdet.TabIndex = 0;
            this.lblAdet.Text = "Adet:";
            //
            // spnAdet
            //
            this.spnAdet.EditValue = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.spnAdet.Location = new System.Drawing.Point(52, 17);
            this.spnAdet.Name = "spnAdet";
            this.spnAdet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnAdet.Size = new System.Drawing.Size(80, 20);
            this.spnAdet.TabIndex = 1;
            //
            // btnSepeteEkle
            //
            this.btnSepeteEkle.ImageOptions.ImageUri.Uri = "AddItem";
            this.btnSepeteEkle.Location = new System.Drawing.Point(142, 12);
            this.btnSepeteEkle.Name = "btnSepeteEkle";
            this.btnSepeteEkle.Size = new System.Drawing.Size(140, 32);
            this.btnSepeteEkle.TabIndex = 2;
            this.btnSepeteEkle.Text = "Sepete Ekle";
            this.btnSepeteEkle.Click += new System.EventHandler(this.btnSepeteEkle_Click);
            //
            // grpSepet
            //
            this.grpSepet.Controls.Add(this.gridSepet);
            this.grpSepet.Controls.Add(this.pnlUyum);
            this.grpSepet.Controls.Add(this.pnlToplam);
            this.grpSepet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSepet.Location = new System.Drawing.Point(640, 60);
            this.grpSepet.Name = "grpSepet";
            this.grpSepet.Size = new System.Drawing.Size(560, 600);
            this.grpSepet.TabIndex = 2;
            this.grpSepet.Text = "Sepet";
            //
            // gridSepet
            //
            this.gridSepet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSepet.MainView = this.viewSepet;
            this.gridSepet.Name = "gridSepet";
            this.gridSepet.TabIndex = 0;
            this.gridSepet.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewSepet});
            //
            // viewSepet
            //
            this.viewSepet.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colSUrun,
            this.colSAdet,
            this.colSFiyat,
            this.colSAraToplam});
            this.viewSepet.GridControl = this.gridSepet;
            this.viewSepet.Name = "viewSepet";
            this.viewSepet.OptionsView.ShowFooter = true;
            //
            // colSUrun
            //
            this.colSUrun.Caption = "Ürün";
            this.colSUrun.FieldName = "UrunAdi";
            this.colSUrun.Name = "colSUrun";
            this.colSUrun.Visible = true;
            this.colSUrun.VisibleIndex = 0;
            this.colSUrun.Width = 220;
            //
            // colSAdet
            //
            this.colSAdet.Caption = "Adet";
            this.colSAdet.FieldName = "Adet";
            this.colSAdet.Name = "colSAdet";
            this.colSAdet.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Adet", "{0} adet")});
            this.colSAdet.Visible = true;
            this.colSAdet.VisibleIndex = 1;
            this.colSAdet.Width = 60;
            //
            // colSFiyat
            //
            this.colSFiyat.Caption = "Birim Fiyat";
            this.colSFiyat.DisplayFormat.FormatString = "c2";
            this.colSFiyat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSFiyat.FieldName = "BirimFiyat";
            this.colSFiyat.Name = "colSFiyat";
            this.colSFiyat.Visible = true;
            this.colSFiyat.VisibleIndex = 2;
            this.colSFiyat.Width = 100;
            //
            // colSAraToplam
            //
            this.colSAraToplam.Caption = "Ara Toplam";
            this.colSAraToplam.DisplayFormat.FormatString = "c2";
            this.colSAraToplam.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colSAraToplam.FieldName = "AraToplam";
            this.colSAraToplam.Name = "colSAraToplam";
            this.colSAraToplam.Visible = true;
            this.colSAraToplam.VisibleIndex = 3;
            this.colSAraToplam.Width = 110;
            //
            // pnlUyum
            // 
            this.pnlUyum.Controls.Add(this.lblUyum);
            this.pnlUyum.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlUyum.Name = "pnlUyum";
            this.pnlUyum.Padding = new System.Windows.Forms.Padding(6);
            this.pnlUyum.Size = new System.Drawing.Size(556, 210);
            this.pnlUyum.TabIndex = 2;
            this.pnlUyum.Text = "Uyumluluk ve Değerlendirme";
            // 
            // lblUyum
            // 
            this.lblUyum.AllowHtmlString = true;
            this.lblUyum.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblUyum.Appearance.Options.UseFont = true;
            this.lblUyum.Appearance.Options.UseTextOptions = true;
            this.lblUyum.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblUyum.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblUyum.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblUyum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUyum.Name = "lblUyum";
            this.lblUyum.Padding = new System.Windows.Forms.Padding(4);
            this.lblUyum.TabIndex = 0;
            // 
            // pnlToplam
            //
            this.pnlToplam.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlToplam.Controls.Add(this.btnTamamla);
            this.pnlToplam.Controls.Add(this.lblToplam);
            this.pnlToplam.Controls.Add(this.btnTemizle);
            this.pnlToplam.Controls.Add(this.btnCikar);
            this.pnlToplam.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlToplam.Name = "pnlToplam";
            this.pnlToplam.Size = new System.Drawing.Size(556, 110);
            this.pnlToplam.TabIndex = 1;
            //
            // btnCikar
            //
            this.btnCikar.ImageOptions.ImageUri.Uri = "Delete";
            this.btnCikar.Location = new System.Drawing.Point(10, 10);
            this.btnCikar.Name = "btnCikar";
            this.btnCikar.Size = new System.Drawing.Size(110, 32);
            this.btnCikar.TabIndex = 0;
            this.btnCikar.Text = "Çıkar";
            this.btnCikar.Click += new System.EventHandler(this.btnCikar_Click);
            //
            // btnTemizle
            //
            this.btnTemizle.ImageOptions.ImageUri.Uri = "Clear";
            this.btnTemizle.Location = new System.Drawing.Point(126, 10);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(110, 32);
            this.btnTemizle.TabIndex = 1;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            //
            // lblToplam
            //
            this.lblToplam.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblToplam.Appearance.Options.UseFont = true;
            this.lblToplam.Location = new System.Drawing.Point(12, 62);
            this.lblToplam.Name = "lblToplam";
            this.lblToplam.Size = new System.Drawing.Size(180, 30);
            this.lblToplam.TabIndex = 2;
            this.lblToplam.Text = "Toplam: 0,00 TL";
            //
            // btnTamamla
            //
            this.btnTamamla.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTamamla.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTamamla.Appearance.Options.UseFont = true;
            this.btnTamamla.ImageOptions.ImageUri.Uri = "Apply";
            this.btnTamamla.Location = new System.Drawing.Point(356, 54);
            this.btnTamamla.Name = "btnTamamla";
            this.btnTamamla.Size = new System.Drawing.Size(190, 44);
            this.btnTamamla.TabIndex = 3;
            this.btnTamamla.Text = "Satışı Tamamla";
            this.btnTamamla.Click += new System.EventHandler(this.btnTamamla_Click);
            //
            // SatisForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 660);
            this.Controls.Add(this.grpSepet);
            this.Controls.Add(this.grpUrunler);
            this.Controls.Add(this.pnlBilgi);
            this.Name = "SatisForm";
            this.Text = "Yeni Satış";
            this.Load += new System.EventHandler(this.SatisForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlBilgi)).EndInit();
            this.pnlBilgi.ResumeLayout(false);
            this.pnlBilgi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lkpMusteri.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rgOdeme.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpUrunler)).EndInit();
            this.grpUrunler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridUrunler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewUrunler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSepeteEkle)).EndInit();
            this.pnlSepeteEkle.ResumeLayout(false);
            this.pnlSepeteEkle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spnAdet.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpSepet)).EndInit();
            this.grpSepet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSepet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewSepet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUyum)).EndInit();
            this.pnlUyum.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlToplam)).EndInit();
            this.pnlToplam.ResumeLayout(false);
            this.pnlToplam.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlBilgi;
        private DevExpress.XtraEditors.LabelControl lblMusteri;
        private DevExpress.XtraEditors.LookUpEdit lkpMusteri;
        private DevExpress.XtraEditors.SimpleButton btnYeniMusteri;
        private DevExpress.XtraEditors.LabelControl lblOdeme;
        private DevExpress.XtraEditors.RadioGroup rgOdeme;
        private DevExpress.XtraEditors.GroupControl grpUrunler;
        private DevExpress.XtraGrid.GridControl gridUrunler;
        private DevExpress.XtraGrid.Views.Grid.GridView viewUrunler;
        private DevExpress.XtraGrid.Columns.GridColumn colUAd;
        private DevExpress.XtraGrid.Columns.GridColumn colUMarka;
        private DevExpress.XtraGrid.Columns.GridColumn colUKategori;
        private DevExpress.XtraGrid.Columns.GridColumn colUFiyat;
        private DevExpress.XtraGrid.Columns.GridColumn colUStok;
        private DevExpress.XtraEditors.PanelControl pnlSepeteEkle;
        private DevExpress.XtraEditors.LabelControl lblAdet;
        private DevExpress.XtraEditors.SpinEdit spnAdet;
        private DevExpress.XtraEditors.SimpleButton btnSepeteEkle;
        private DevExpress.XtraEditors.GroupControl grpSepet;
        private DevExpress.XtraGrid.GridControl gridSepet;
        private DevExpress.XtraGrid.Views.Grid.GridView viewSepet;
        private DevExpress.XtraGrid.Columns.GridColumn colSUrun;
        private DevExpress.XtraGrid.Columns.GridColumn colSAdet;
        private DevExpress.XtraGrid.Columns.GridColumn colSFiyat;
        private DevExpress.XtraGrid.Columns.GridColumn colSAraToplam;
        private DevExpress.XtraEditors.GroupControl pnlUyum;
        private DevExpress.XtraEditors.LabelControl lblUyum;
        private DevExpress.XtraEditors.PanelControl pnlToplam;
        private DevExpress.XtraEditors.SimpleButton btnCikar;
        private DevExpress.XtraEditors.SimpleButton btnTemizle;
        private DevExpress.XtraEditors.LabelControl lblToplam;
        private DevExpress.XtraEditors.SimpleButton btnTamamla;
    }
}
