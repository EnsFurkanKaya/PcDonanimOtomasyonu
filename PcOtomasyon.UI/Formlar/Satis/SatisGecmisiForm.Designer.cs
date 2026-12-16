namespace PcOtomasyon.UI
{
    partial class SatisGecmisiForm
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
            this.lblBaslangic = new DevExpress.XtraEditors.LabelControl();
            this.dtBaslangic = new DevExpress.XtraEditors.DateEdit();
            this.lblBitis = new DevExpress.XtraEditors.LabelControl();
            this.dtBitis = new DevExpress.XtraEditors.DateEdit();
            this.btnFiltrele = new DevExpress.XtraEditors.SimpleButton();
            this.btnTumu = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            this.btnExcel = new DevExpress.XtraEditors.SimpleButton();
            this.btnPdf = new DevExpress.XtraEditors.SimpleButton();
            this.gridSatislar = new DevExpress.XtraGrid.GridControl();
            this.viewSatislar = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colFisNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMusteri = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colOdeme = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colToplam = new DevExpress.XtraGrid.Columns.GridColumn();
            this.grpDetay = new DevExpress.XtraEditors.GroupControl();
            this.gridDetay = new DevExpress.XtraGrid.GridControl();
            this.viewDetay = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colDUrun = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDAdet = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDFiyat = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDAraToplam = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtBaslangic.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtBitis.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSatislar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewSatislar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDetay)).BeginInit();
            this.grpDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewDetay)).BeginInit();
            this.SuspendLayout();
            //
            // pnlUst
            //
            this.pnlUst.Controls.Add(this.btnPdf);
            this.pnlUst.Controls.Add(this.btnExcel);
            this.pnlUst.Controls.Add(this.btnIptal);
            this.pnlUst.Controls.Add(this.btnTumu);
            this.pnlUst.Controls.Add(this.btnFiltrele);
            this.pnlUst.Controls.Add(this.dtBitis);
            this.pnlUst.Controls.Add(this.lblBitis);
            this.pnlUst.Controls.Add(this.dtBaslangic);
            this.pnlUst.Controls.Add(this.lblBaslangic);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1100, 52);
            this.pnlUst.TabIndex = 0;
            //
            // lblBaslangic
            //
            this.lblBaslangic.Location = new System.Drawing.Point(12, 20);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslangic.Size = new System.Drawing.Size(54, 13);
            this.lblBaslangic.TabIndex = 0;
            this.lblBaslangic.Text = "Başlangıç:";
            //
            // dtBaslangic
            //
            this.dtBaslangic.EditValue = null;
            this.dtBaslangic.Location = new System.Drawing.Point(74, 16);
            this.dtBaslangic.Name = "dtBaslangic";
            this.dtBaslangic.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtBaslangic.Size = new System.Drawing.Size(120, 20);
            this.dtBaslangic.TabIndex = 1;
            //
            // lblBitis
            //
            this.lblBitis.Location = new System.Drawing.Point(206, 20);
            this.lblBitis.Name = "lblBitis";
            this.lblBitis.Size = new System.Drawing.Size(27, 13);
            this.lblBitis.TabIndex = 2;
            this.lblBitis.Text = "Bitiş:";
            //
            // dtBitis
            //
            this.dtBitis.EditValue = null;
            this.dtBitis.Location = new System.Drawing.Point(242, 16);
            this.dtBitis.Name = "dtBitis";
            this.dtBitis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtBitis.Size = new System.Drawing.Size(120, 20);
            this.dtBitis.TabIndex = 3;
            //
            // btnFiltrele
            //
            this.btnFiltrele.ImageOptions.ImageUri.Uri = "Filter";
            this.btnFiltrele.Location = new System.Drawing.Point(374, 10);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new System.Drawing.Size(110, 32);
            this.btnFiltrele.TabIndex = 4;
            this.btnFiltrele.Text = "Filtrele";
            this.btnFiltrele.Click += new System.EventHandler(this.btnFiltrele_Click);
            //
            // btnTumu
            //
            this.btnTumu.ImageOptions.ImageUri.Uri = "Refresh";
            this.btnTumu.Location = new System.Drawing.Point(490, 10);
            this.btnTumu.Name = "btnTumu";
            this.btnTumu.Size = new System.Drawing.Size(110, 32);
            this.btnTumu.TabIndex = 5;
            this.btnTumu.Text = "Tümü";
            this.btnTumu.Click += new System.EventHandler(this.btnTumu_Click);
            //
            // btnIptal
            //
            this.btnIptal.ImageOptions.ImageUri.Uri = "Cancel";
            this.btnIptal.Location = new System.Drawing.Point(616, 10);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(140, 32);
            this.btnIptal.TabIndex = 6;
            this.btnIptal.Text = "Satışı İptal Et";
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            //
            // btnExcel
            //
            this.btnExcel.ImageOptions.ImageUri.Uri = "ExportToXLSX";
            this.btnExcel.Location = new System.Drawing.Point(772, 10);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(110, 32);
            this.btnExcel.TabIndex = 7;
            this.btnExcel.Text = "Excel";
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            //
            // btnPdf
            //
            this.btnPdf.ImageOptions.ImageUri.Uri = "ExportToPDF";
            this.btnPdf.Location = new System.Drawing.Point(888, 10);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(110, 32);
            this.btnPdf.TabIndex = 8;
            this.btnPdf.Text = "PDF";
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            //
            // gridSatislar
            //
            this.gridSatislar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSatislar.Location = new System.Drawing.Point(0, 52);
            this.gridSatislar.MainView = this.viewSatislar;
            this.gridSatislar.Name = "gridSatislar";
            this.gridSatislar.Size = new System.Drawing.Size(1100, 308);
            this.gridSatislar.TabIndex = 1;
            this.gridSatislar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewSatislar});
            //
            // viewSatislar
            //
            this.viewSatislar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colFisNo,
            this.colTarih,
            this.colMusteri,
            this.colOdeme,
            this.colToplam});
            this.viewSatislar.GridControl = this.gridSatislar;
            this.viewSatislar.Name = "viewSatislar";
            this.viewSatislar.OptionsView.ShowFooter = true;
            this.viewSatislar.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.viewSatislar_FocusedRowChanged);
            this.viewSatislar.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.viewSatislar_CustomColumnDisplayText);
            //
            // colFisNo
            //
            this.colFisNo.Caption = "Fiş No";
            this.colFisNo.FieldName = "Id";
            this.colFisNo.Name = "colFisNo";
            this.colFisNo.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "Id", "{0} satış")});
            this.colFisNo.Visible = true;
            this.colFisNo.VisibleIndex = 0;
            this.colFisNo.Width = 80;
            //
            // colTarih
            //
            this.colTarih.Caption = "Tarih";
            this.colTarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            this.colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colTarih.FieldName = "Tarih";
            this.colTarih.Name = "colTarih";
            this.colTarih.Visible = true;
            this.colTarih.VisibleIndex = 1;
            this.colTarih.Width = 140;
            //
            // colMusteri
            //
            this.colMusteri.Caption = "Müşteri";
            this.colMusteri.FieldName = "Musteri.AdSoyad";
            this.colMusteri.Name = "colMusteri";
            this.colMusteri.Visible = true;
            this.colMusteri.VisibleIndex = 2;
            this.colMusteri.Width = 200;
            //
            // colOdeme
            //
            this.colOdeme.Caption = "Ödeme";
            this.colOdeme.FieldName = "OdemeTipi";
            this.colOdeme.Name = "colOdeme";
            this.colOdeme.Visible = true;
            this.colOdeme.VisibleIndex = 3;
            this.colOdeme.Width = 110;
            //
            // colToplam
            //
            this.colToplam.Caption = "Toplam Tutar";
            this.colToplam.DisplayFormat.FormatString = "c2";
            this.colToplam.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colToplam.FieldName = "ToplamTutar";
            this.colToplam.Name = "colToplam";
            this.colToplam.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "ToplamTutar", "Ciro: {0:c2}")});
            this.colToplam.Visible = true;
            this.colToplam.VisibleIndex = 4;
            this.colToplam.Width = 140;
            //
            // grpDetay
            //
            this.grpDetay.Controls.Add(this.gridDetay);
            this.grpDetay.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpDetay.Location = new System.Drawing.Point(0, 360);
            this.grpDetay.Name = "grpDetay";
            this.grpDetay.Size = new System.Drawing.Size(1100, 240);
            this.grpDetay.TabIndex = 2;
            this.grpDetay.Text = "Satış Detayı";
            //
            // gridDetay
            //
            this.gridDetay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDetay.MainView = this.viewDetay;
            this.gridDetay.Name = "gridDetay";
            this.gridDetay.TabIndex = 0;
            this.gridDetay.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.viewDetay});
            //
            // viewDetay
            //
            this.viewDetay.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colDUrun,
            this.colDAdet,
            this.colDFiyat,
            this.colDAraToplam});
            this.viewDetay.GridControl = this.gridDetay;
            this.viewDetay.Name = "viewDetay";
            this.viewDetay.CustomUnboundColumnData += new DevExpress.XtraGrid.Views.Base.CustomColumnDataEventHandler(this.viewDetay_CustomUnboundColumnData);
            //
            // colDUrun
            //
            this.colDUrun.Caption = "Ürün";
            this.colDUrun.FieldName = "UrunAdiMetni";
            this.colDUrun.Name = "colDUrun";
            this.colDUrun.UnboundDataType = typeof(string);
            this.colDUrun.Visible = true;
            this.colDUrun.VisibleIndex = 0;
            this.colDUrun.Width = 300;
            //
            // colDAdet
            //
            this.colDAdet.Caption = "Adet";
            this.colDAdet.FieldName = "Adet";
            this.colDAdet.Name = "colDAdet";
            this.colDAdet.Visible = true;
            this.colDAdet.VisibleIndex = 1;
            this.colDAdet.Width = 80;
            //
            // colDFiyat
            //
            this.colDFiyat.Caption = "Birim Fiyat";
            this.colDFiyat.DisplayFormat.FormatString = "c2";
            this.colDFiyat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colDFiyat.FieldName = "BirimFiyat";
            this.colDFiyat.Name = "colDFiyat";
            this.colDFiyat.Visible = true;
            this.colDFiyat.VisibleIndex = 2;
            this.colDFiyat.Width = 120;
            //
            // colDAraToplam
            //
            this.colDAraToplam.Caption = "Ara Toplam";
            this.colDAraToplam.DisplayFormat.FormatString = "c2";
            this.colDAraToplam.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colDAraToplam.FieldName = "AraToplam";
            this.colDAraToplam.Name = "colDAraToplam";
            this.colDAraToplam.Visible = true;
            this.colDAraToplam.VisibleIndex = 3;
            this.colDAraToplam.Width = 120;
            //
            // SatisGecmisiForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.gridSatislar);
            this.Controls.Add(this.grpDetay);
            this.Controls.Add(this.pnlUst);
            this.Name = "SatisGecmisiForm";
            this.Text = "Satış Geçmişi";
            this.Load += new System.EventHandler(this.SatisGecmisiForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtBaslangic.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtBitis.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSatislar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewSatislar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpDetay)).EndInit();
            this.grpDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDetay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewDetay)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblBaslangic;
        private DevExpress.XtraEditors.DateEdit dtBaslangic;
        private DevExpress.XtraEditors.LabelControl lblBitis;
        private DevExpress.XtraEditors.DateEdit dtBitis;
        private DevExpress.XtraEditors.SimpleButton btnFiltrele;
        private DevExpress.XtraEditors.SimpleButton btnTumu;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraEditors.SimpleButton btnPdf;
        private DevExpress.XtraGrid.GridControl gridSatislar;
        private DevExpress.XtraGrid.Views.Grid.GridView viewSatislar;
        private DevExpress.XtraGrid.Columns.GridColumn colFisNo;
        private DevExpress.XtraGrid.Columns.GridColumn colTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colMusteri;
        private DevExpress.XtraGrid.Columns.GridColumn colOdeme;
        private DevExpress.XtraGrid.Columns.GridColumn colToplam;
        private DevExpress.XtraEditors.GroupControl grpDetay;
        private DevExpress.XtraGrid.GridControl gridDetay;
        private DevExpress.XtraGrid.Views.Grid.GridView viewDetay;
        private DevExpress.XtraGrid.Columns.GridColumn colDUrun;
        private DevExpress.XtraGrid.Columns.GridColumn colDAdet;
        private DevExpress.XtraGrid.Columns.GridColumn colDFiyat;
        private DevExpress.XtraGrid.Columns.GridColumn colDAraToplam;
    }
}
