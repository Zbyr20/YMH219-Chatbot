namespace Chatbot
{
    partial class AnaForm
    {
        /// <summary>Formun bileşenlerini tutan kap; Dispose'da hepsi birlikte serbest bırakılır.</summary>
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
            pnlUst = new Panel();
            lblModel = new Label();
            cmbModel = new ComboBox();
            btnModelYenile = new Button();
            lblRol = new Label();
            cmbRol = new ComboBox();
            btnKaydet = new Button();
            btnAc = new Button();
            btnTemizle = new Button();
            rtbSohbet = new RichTextBox();
            pnlAlt = new Panel();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            btnIptal = new Button();
            stsDurum = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            prgBekleme = new ToolStripProgressBar();
            pnlUst.SuspendLayout();
            pnlAlt.SuspendLayout();
            stsDurum.SuspendLayout();
            SuspendLayout();
            //
            // pnlUst : model seçimi, rol seçimi ve dosya/temizle butonları
            //
            pnlUst.Controls.Add(lblModel);
            pnlUst.Controls.Add(cmbModel);
            pnlUst.Controls.Add(btnModelYenile);
            pnlUst.Controls.Add(lblRol);
            pnlUst.Controls.Add(cmbRol);
            pnlUst.Controls.Add(btnKaydet);
            pnlUst.Controls.Add(btnAc);
            pnlUst.Controls.Add(btnTemizle);
            pnlUst.Dock = DockStyle.Top;
            // Boyutu açıkça veriyoruz: Anchor'lı butonlar sağ kenara olan uzaklığı bu genişliğe göre hesaplar.
            // Verilmezse panel 200 piksel genişlikte başlar ve sağa yaslı butonlar form dışına kayar.
            pnlUst.Location = new Point(0, 0);
            pnlUst.Size = new Size(880, 44);
            pnlUst.Name = "pnlUst";
            //
            // lblModel
            //
            lblModel.AutoSize = true;
            lblModel.Location = new Point(10, 13);
            lblModel.Name = "lblModel";
            lblModel.Text = "Model:";
            //
            // cmbModel : DropDown stili sayesinde listede olmayan bir model adı da yazılabilir
            //
            cmbModel.DropDownStyle = ComboBoxStyle.DropDown;
            cmbModel.Location = new Point(62, 10);
            cmbModel.Name = "cmbModel";
            cmbModel.Size = new Size(190, 23);
            //
            // btnModelYenile
            //
            btnModelYenile.Location = new Point(256, 9);
            btnModelYenile.Name = "btnModelYenile";
            btnModelYenile.Size = new Size(30, 25);
            btnModelYenile.Text = "↻";
            btnModelYenile.Click += btnModelYenile_Click;
            //
            // lblRol
            //
            lblRol.AutoSize = true;
            lblRol.Location = new Point(300, 13);
            lblRol.Name = "lblRol";
            lblRol.Text = "Rol:";
            //
            // cmbRol : sadece listeden seçim yapılabilir
            //
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.Location = new Point(334, 10);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(210, 23);
            //
            // btnKaydet
            //
            btnKaydet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKaydet.Location = new Point(620, 9);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(80, 25);
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnAc
            //
            btnAc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAc.Location = new Point(705, 9);
            btnAc.Name = "btnAc";
            btnAc.Size = new Size(80, 25);
            btnAc.Text = "Aç";
            btnAc.Click += btnAc_Click;
            //
            // btnTemizle
            //
            btnTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTemizle.Location = new Point(790, 9);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(80, 25);
            btnTemizle.Text = "Temizle";
            btnTemizle.Click += btnTemizle_Click;
            //
            // rtbSohbet : konuşmanın gösterildiği alan (renkli yazı için RichTextBox)
            //
            rtbSohbet.BackColor = Color.White;
            rtbSohbet.BorderStyle = BorderStyle.None;
            rtbSohbet.Dock = DockStyle.Fill;
            rtbSohbet.Location = new Point(0, 44);
            rtbSohbet.Size = new Size(880, 442);
            rtbSohbet.Font = new Font("Segoe UI", 10.5F);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.TabStop = false;
            //
            // pnlAlt : mesaj kutusu ve Gönder / İptal butonları
            //
            pnlAlt.Controls.Add(txtMesaj);
            pnlAlt.Controls.Add(btnGonder);
            pnlAlt.Controls.Add(btnIptal);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(0, 486);
            pnlAlt.Size = new Size(880, 92);
            pnlAlt.Name = "pnlAlt";
            //
            // txtMesaj
            //
            txtMesaj.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMesaj.Font = new Font("Segoe UI", 10.5F);
            txtMesaj.Location = new Point(10, 8);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.PlaceholderText = "Mesajınızı yazın... (Enter: gönder, Shift+Enter: yeni satır, /yardim: komutlar)";
            txtMesaj.ScrollBars = ScrollBars.Vertical;
            txtMesaj.Size = new Size(760, 74);
            txtMesaj.TabIndex = 0;
            txtMesaj.KeyDown += txtMesaj_KeyDown;
            //
            // btnGonder
            //
            btnGonder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGonder.Location = new Point(780, 8);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(90, 38);
            btnGonder.TabIndex = 1;
            btnGonder.Text = "Gönder";
            btnGonder.Click += btnGonder_Click;
            //
            // btnIptal
            //
            btnIptal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnIptal.Enabled = false;
            btnIptal.Location = new Point(780, 52);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(90, 30);
            btnIptal.TabIndex = 2;
            btnIptal.Text = "İptal";
            btnIptal.Click += btnIptal_Click;
            //
            // stsDurum : en alttaki durum çubuğu
            //
            stsDurum.Items.AddRange(new ToolStripItem[] { lblDurum, prgBekleme });
            stsDurum.Name = "stsDurum";
            //
            // lblDurum : Spring=true kalan genişliği kaplar, progress bar sağa yaslanır
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            //
            // prgBekleme : bot cevap yazarken dönen çubuk
            //
            prgBekleme.MarqueeAnimationSpeed = 30;
            prgBekleme.Name = "prgBekleme";
            prgBekleme.Size = new Size(120, 16);
            prgBekleme.Style = ProgressBarStyle.Marquee;
            prgBekleme.Visible = false;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 600);
            // Dock sırası önemlidir: Fill olan kontrol ilk eklenir, kenarlara yaslananlar sonra.
            Controls.Add(rtbSohbet);
            Controls.Add(pnlAlt);
            Controls.Add(pnlUst);
            Controls.Add(stsDurum);
            MinimumSize = new Size(700, 450);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot";
            FormClosing += AnaForm_FormClosing;
            Load += AnaForm_Load;
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            stsDurum.ResumeLayout(false);
            stsDurum.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlUst;
        private Label lblModel;
        private ComboBox cmbModel;
        private Button btnModelYenile;
        private Label lblRol;
        private ComboBox cmbRol;
        private Button btnKaydet;
        private Button btnAc;
        private Button btnTemizle;
        private RichTextBox rtbSohbet;
        private Panel pnlAlt;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnIptal;
        private StatusStrip stsDurum;
        private ToolStripStatusLabel lblDurum;
        private ToolStripProgressBar prgBekleme;
    }
}
