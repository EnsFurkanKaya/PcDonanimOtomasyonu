namespace PcOtomasyon.UI
{
    partial class MusteriDuzenleForm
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
            this.layoutControl = new DevExpress.XtraLayout.LayoutControl();
            this.txtAd = new DevExpress.XtraEditors.TextEdit();
            this.lciAd = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtSoyad = new DevExpress.XtraEditors.TextEdit();
            this.lciSoyad = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtTelefon = new DevExpress.XtraEditors.TextEdit();
            this.lciTelefon = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtEposta = new DevExpress.XtraEditors.TextEdit();
            this.lciEposta = new DevExpress.XtraLayout.LayoutControlItem();
            this.memoAdres = new DevExpress.XtraEditors.MemoEdit();
            this.lciMemoAdres = new DevExpress.XtraLayout.LayoutControlItem();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpace = new DevExpress.XtraLayout.EmptySpaceItem();
            this.pnlAlt = new DevExpress.XtraEditors.PanelControl();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciAd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoyad.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciSoyad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTelefon.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTelefon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEposta.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEposta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAdres.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciMemoAdres)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpace)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).BeginInit();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.txtAd);
            this.layoutControl.Controls.Add(this.txtSoyad);
            this.layoutControl.Controls.Add(this.txtTelefon);
            this.layoutControl.Controls.Add(this.txtEposta);
            this.layoutControl.Controls.Add(this.memoAdres);
            this.layoutControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl.Location = new System.Drawing.Point(0, 0);
            this.layoutControl.Name = "layoutControl";
            this.layoutControl.Root = this.Root;
            this.layoutControl.Size = new System.Drawing.Size(460, 186);
            this.layoutControl.TabIndex = 0;
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(110, 12);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(340, 20);
            this.txtAd.StyleController = this.layoutControl;
            this.txtAd.TabIndex = 0;
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(110, 36);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(340, 20);
            this.txtSoyad.StyleController = this.layoutControl;
            this.txtSoyad.TabIndex = 1;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(110, 60);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(340, 20);
            this.txtTelefon.StyleController = this.layoutControl;
            this.txtTelefon.TabIndex = 2;
            // 
            // txtEposta
            // 
            this.txtEposta.Location = new System.Drawing.Point(110, 84);
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(340, 20);
            this.txtEposta.StyleController = this.layoutControl;
            this.txtEposta.TabIndex = 3;
            // 
            // memoAdres
            // 
            this.memoAdres.Location = new System.Drawing.Point(110, 108);
            this.memoAdres.Name = "memoAdres";
            this.memoAdres.Size = new System.Drawing.Size(340, 56);
            this.memoAdres.StyleController = this.layoutControl;
            this.memoAdres.TabIndex = 4;
            // 
            // Root
            // 
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lciAd,
            this.lciSoyad,
            this.lciTelefon,
            this.lciEposta,
            this.lciMemoAdres,
            this.emptySpace});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(460, 186);
            this.Root.TextVisible = false;
            // 
            // lciAd
            // 
            this.lciAd.Control = this.txtAd;
            this.lciAd.Location = new System.Drawing.Point(0, 0);
            this.lciAd.Name = "lciAd";
            this.lciAd.Size = new System.Drawing.Size(440, 24);
            this.lciAd.Text = "Ad";
            this.lciAd.TextSize = new System.Drawing.Size(95, 13);
            // 
            // lciSoyad
            // 
            this.lciSoyad.Control = this.txtSoyad;
            this.lciSoyad.Location = new System.Drawing.Point(0, 24);
            this.lciSoyad.Name = "lciSoyad";
            this.lciSoyad.Size = new System.Drawing.Size(440, 24);
            this.lciSoyad.Text = "Soyad";
            this.lciSoyad.TextSize = new System.Drawing.Size(95, 13);
            // 
            // lciTelefon
            // 
            this.lciTelefon.Control = this.txtTelefon;
            this.lciTelefon.Location = new System.Drawing.Point(0, 48);
            this.lciTelefon.Name = "lciTelefon";
            this.lciTelefon.Size = new System.Drawing.Size(440, 24);
            this.lciTelefon.Text = "Telefon";
            this.lciTelefon.TextSize = new System.Drawing.Size(95, 13);
            // 
            // lciEposta
            // 
            this.lciEposta.Control = this.txtEposta;
            this.lciEposta.Location = new System.Drawing.Point(0, 72);
            this.lciEposta.Name = "lciEposta";
            this.lciEposta.Size = new System.Drawing.Size(440, 24);
            this.lciEposta.Text = "E-posta";
            this.lciEposta.TextSize = new System.Drawing.Size(95, 13);
            // 
            // lciMemoAdres
            // 
            this.lciMemoAdres.Control = this.memoAdres;
            this.lciMemoAdres.Location = new System.Drawing.Point(0, 96);
            this.lciMemoAdres.Name = "lciMemoAdres";
            this.lciMemoAdres.Size = new System.Drawing.Size(440, 60);
            this.lciMemoAdres.Text = "Adres";
            this.lciMemoAdres.TextSize = new System.Drawing.Size(95, 13);
            // 
            // emptySpace
            // 
            this.emptySpace.AllowHotTrack = false;
            this.emptySpace.Location = new System.Drawing.Point(0, 156);
            this.emptySpace.Name = "emptySpace";
            this.emptySpace.Size = new System.Drawing.Size(440, 10);
            this.emptySpace.TextSize = new System.Drawing.Size(0, 0);
            // 
            // pnlAlt
            // 
            this.pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlAlt.Controls.Add(this.btnKaydet);
            this.pnlAlt.Controls.Add(this.btnIptal);
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(0, 186);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Size = new System.Drawing.Size(460, 56);
            this.pnlAlt.TabIndex = 1;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKaydet.ImageOptions.ImageUri.Uri = "Save";
            this.btnKaydet.Location = new System.Drawing.Point(230, 12);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(105, 32);
            this.btnKaydet.TabIndex = 0;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.ImageOptions.ImageUri.Uri = "Cancel";
            this.btnIptal.Location = new System.Drawing.Point(343, 12);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(105, 32);
            this.btnIptal.TabIndex = 1;
            this.btnIptal.Text = "İptal";
            // 
            // MusteriDuzenleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(460, 242);
            this.Controls.Add(this.layoutControl);
            this.Controls.Add(this.pnlAlt);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MusteriDuzenleForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Müşteri";
            this.Load += new System.EventHandler(this.MusteriDuzenleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciAd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoyad.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciSoyad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTelefon.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciTelefon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEposta.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciEposta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memoAdres.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lciMemoAdres)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpace)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAlt)).EndInit();
            this.pnlAlt.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraLayout.LayoutControlItem lciAd;
        private DevExpress.XtraEditors.TextEdit txtSoyad;
        private DevExpress.XtraLayout.LayoutControlItem lciSoyad;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraLayout.LayoutControlItem lciTelefon;
        private DevExpress.XtraEditors.TextEdit txtEposta;
        private DevExpress.XtraLayout.LayoutControlItem lciEposta;
        private DevExpress.XtraEditors.MemoEdit memoAdres;
        private DevExpress.XtraLayout.LayoutControlItem lciMemoAdres;
        private DevExpress.XtraLayout.LayoutControl layoutControl;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpace;
        private DevExpress.XtraEditors.PanelControl pnlAlt;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
