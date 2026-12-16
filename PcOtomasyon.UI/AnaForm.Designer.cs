namespace PcOtomasyon.UI
{
    partial class AnaForm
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
            this.icerik = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            this.menu = new DevExpress.XtraBars.Navigation.AccordionControl();
            this.aceAnaSayfa = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.acePano = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.aceStok = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.aceUrunler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.aceKritikStok = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.aceKategoriMarka = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.aceSatis = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.aceYeniSatis = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.aceSatisGecmisi = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.aceMusteriler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.acePerformans = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.aceSistemAnalizi = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.acePcAsistani = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            this.baslikCubugu = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            this.bsiTarih = new DevExpress.XtraBars.BarStaticItem();
            this.temaSecici = new DevExpress.XtraBars.SkinDropDownButtonItem();
            this.paletSecici = new DevExpress.XtraBars.SkinPaletteDropDownButtonItem();
            ((System.ComponentModel.ISupportInitialize)(this.menu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.baslikCubugu)).BeginInit();
            this.SuspendLayout();
            //
            // icerik
            //
            this.icerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.icerik.Location = new System.Drawing.Point(260, 31);
            this.icerik.Name = "icerik";
            this.icerik.Size = new System.Drawing.Size(1020, 769);
            this.icerik.TabIndex = 0;
            //
            // menu
            //
            this.menu.AllowItemSelection = true;
            this.menu.Dock = System.Windows.Forms.DockStyle.Left;
            this.menu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.aceAnaSayfa,
            this.aceStok,
            this.aceSatis,
            this.acePerformans});
            this.menu.Location = new System.Drawing.Point(0, 31);
            this.menu.Name = "menu";
            this.menu.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Touch;
            this.menu.Size = new System.Drawing.Size(260, 769);
            this.menu.TabIndex = 1;
            this.menu.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
            //
            // aceAnaSayfa
            //
            this.aceAnaSayfa.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.acePano});
            this.aceAnaSayfa.Expanded = true;
            this.aceAnaSayfa.Name = "aceAnaSayfa";
            this.aceAnaSayfa.Text = "Ana Sayfa";
            //
            // acePano
            //
            this.acePano.Name = "acePano";
            this.acePano.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.acePano.Text = "Gösterge Paneli";
            this.acePano.Click += new System.EventHandler(this.acePano_Click);
            //
            // aceStok
            //
            this.aceStok.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.aceUrunler,
            this.aceKritikStok,
            this.aceKategoriMarka});
            this.aceStok.Expanded = true;
            this.aceStok.Name = "aceStok";
            this.aceStok.Text = "Stok";
            //
            // aceUrunler
            //
            this.aceUrunler.Name = "aceUrunler";
            this.aceUrunler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.aceUrunler.Text = "Ürünler";
            this.aceUrunler.Click += new System.EventHandler(this.aceUrunler_Click);
            //
            // aceKritikStok
            //
            this.aceKritikStok.Name = "aceKritikStok";
            this.aceKritikStok.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.aceKritikStok.Text = "Kritik Stok";
            this.aceKritikStok.Click += new System.EventHandler(this.aceKritikStok_Click);
            //
            // aceKategoriMarka
            //
            this.aceKategoriMarka.Name = "aceKategoriMarka";
            this.aceKategoriMarka.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.aceKategoriMarka.Text = "Kategori ve Markalar";
            this.aceKategoriMarka.Click += new System.EventHandler(this.aceKategoriMarka_Click);
            //
            // aceSatis
            //
            this.aceSatis.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.aceYeniSatis,
            this.aceSatisGecmisi,
            this.aceMusteriler});
            this.aceSatis.Expanded = true;
            this.aceSatis.Name = "aceSatis";
            this.aceSatis.Text = "Satış";
            //
            // aceYeniSatis
            //
            this.aceYeniSatis.Name = "aceYeniSatis";
            this.aceYeniSatis.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.aceYeniSatis.Text = "Yeni Satış";
            this.aceYeniSatis.Click += new System.EventHandler(this.aceYeniSatis_Click);
            //
            // aceSatisGecmisi
            //
            this.aceSatisGecmisi.Name = "aceSatisGecmisi";
            this.aceSatisGecmisi.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.aceSatisGecmisi.Text = "Satış Geçmişi";
            this.aceSatisGecmisi.Click += new System.EventHandler(this.aceSatisGecmisi_Click);
            //
            // aceMusteriler
            //
            this.aceMusteriler.Name = "aceMusteriler";
            this.aceMusteriler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.aceMusteriler.Text = "Müşteriler";
            this.aceMusteriler.Click += new System.EventHandler(this.aceMusteriler_Click);
            //
            // acePerformans
            //
            this.acePerformans.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            this.aceSistemAnalizi,
            this.acePcAsistani});
            this.acePerformans.Expanded = true;
            this.acePerformans.Name = "acePerformans";
            this.acePerformans.Text = "Performans ve Yapay Zeka";
            //
            // aceSistemAnalizi
            //
            this.aceSistemAnalizi.Name = "aceSistemAnalizi";
            this.aceSistemAnalizi.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.aceSistemAnalizi.Text = "Sistem Analizi";
            this.aceSistemAnalizi.Click += new System.EventHandler(this.aceSistemAnalizi_Click);
            //
            // acePcAsistani
            //
            this.acePcAsistani.Name = "acePcAsistani";
            this.acePcAsistani.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            this.acePcAsistani.Text = "PC Toplama Asistanı";
            this.acePcAsistani.Click += new System.EventHandler(this.acePcAsistani_Click);
            //
            // baslikCubugu
            //
            this.baslikCubugu.FluentDesignForm = this;
            this.baslikCubugu.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.bsiTarih,
            this.temaSecici,
            this.paletSecici});
            this.baslikCubugu.Location = new System.Drawing.Point(0, 0);
            this.baslikCubugu.Name = "baslikCubugu";
            this.baslikCubugu.Size = new System.Drawing.Size(1280, 31);
            this.baslikCubugu.TabIndex = 2;
            this.baslikCubugu.TabStop = false;
            this.baslikCubugu.TitleItemLinks.Add(this.bsiTarih);
            this.baslikCubugu.TitleItemLinks.Add(this.temaSecici);
            this.baslikCubugu.TitleItemLinks.Add(this.paletSecici);
            //
            // bsiTarih
            //
            this.bsiTarih.Caption = "Tarih";
            this.bsiTarih.Id = 0;
            this.bsiTarih.Name = "bsiTarih";
            //
            // temaSecici
            //
            this.temaSecici.Id = 1;
            this.temaSecici.Name = "temaSecici";
            //
            // paletSecici
            //
            this.paletSecici.Id = 2;
            this.paletSecici.Name = "paletSecici";
            //
            // AnaForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.ControlContainer = this.icerik;
            this.Controls.Add(this.icerik);
            this.Controls.Add(this.menu);
            this.Controls.Add(this.baslikCubugu);
            this.FluentDesignFormControl = this.baslikCubugu;
            this.Name = "AnaForm";
            this.NavigationControl = this.menu;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PC Donanım Satış ve Performans Otomasyonu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AnaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.menu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.baslikCubugu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer icerik;
        private DevExpress.XtraBars.Navigation.AccordionControl menu;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl baslikCubugu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceAnaSayfa;
        private DevExpress.XtraBars.Navigation.AccordionControlElement acePano;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceStok;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceUrunler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceKritikStok;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceKategoriMarka;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceSatis;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceYeniSatis;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceSatisGecmisi;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceMusteriler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement acePerformans;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceSistemAnalizi;
        private DevExpress.XtraBars.Navigation.AccordionControlElement acePcAsistani;
        private DevExpress.XtraBars.BarStaticItem bsiTarih;
        private DevExpress.XtraBars.SkinDropDownButtonItem temaSecici;
        private DevExpress.XtraBars.SkinPaletteDropDownButtonItem paletSecici;
    }
}
