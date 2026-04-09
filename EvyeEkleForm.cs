using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;

namespace EVYELI4TARAFADA
{
    public partial class EvyeEkleForm : Form
    {
        public EvyeBilgisi YeniEvye { get; private set; }
        private MakineAyarlari _genelAyarlar;
        private double _tasEn;
        private double _tasBoy;
        private double _testerePayi;

        // Mevcut evye listesi (batarya tapası bağlama için)
        private List<EvyeBilgisi> _mevcutEvyeler;

        // Düzenleme modu
        private bool _duzenlemeModu = false;
        private EvyeBilgisi _mevcutEvye;

        // Hizalama seçimleri
        private OlcuNoktasi _olcuNoktasi = OlcuNoktasi.Kenar;
        private YatayYon _yatayYon = YatayYon.Soldan;
        private DikeyYon _dikeyYon = DikeyYon.Arkadan;

        // Toggle butonları
        private Button btnKenar, btnMerkez;
        private Button btnSoldan, btnSagdan;
        private Button btnArkadan, btnOnden;

        // Kontroller
        private ComboBox cmbTip;
        private TextBox txtEn, txtBoy, txtX, txtY, txtRadius;
        private TextBox txtCokertmeGen, txtCokertmeDer;
        private Label lblX, lblY;

        // Çökertme grubu
        private Panel pnlCokertmeGroup;
        private Label lblCokertmeBaslik, lblCokertmeGen, lblCokertmeDer, lblCokertmeBilgi;

        // Radius
        private Label lblRadius;

        // Önizleme
        private Label _lblOzet;

        private Button btnKaydet, btnIptal;

        // ═══════════════════════════════════════
        // BATARYA TAPASI ÖZE PANELİ
        // ═══════════════════════════════════════
        private Panel pnlBataryaKonumGroup;
        private ComboBox cmbBagliEvye;
        private Button btnXMerkez, btnXSoldan, btnXSagdan;
        private TextBox txtBataryaXOfset, txtBataryaYMesafe;
        private Label lblBataryaXOfset;
        private BataryaXKonum _bataryaXModu = BataryaXKonum.EvyeMerkezi;

        // ═══════════════════════════════════════
        // STANDART KONUM PANELİ (Normal evyeler)
        // ═══════════════════════════════════════
        private Panel pnlStandartKonum;

        // ═══════════════════════════════════════
        // CANLI ÖNİZLEME PANELİ
        // ═══════════════════════════════════════
        private Panel pnlOnizleme;

        // Renkler
        private static readonly Color ArkaPlan = Color.FromArgb(25, 25, 30);
        private static readonly Color KartRenk = Color.FromArgb(33, 37, 41);
        private static readonly Color InputRenk = Color.FromArgb(52, 58, 64);
        private static readonly Color PasifRenk = Color.FromArgb(60, 63, 68);
        private static readonly Color AktifKenar = Color.FromArgb(13, 202, 240);
        private static readonly Color AktifMerkez = Color.FromArgb(255, 215, 0);
        private static readonly Color CyanRenk = Color.FromArgb(13, 202, 240);
        private static readonly Color GoldRenk = Color.FromArgb(255, 215, 0);
        private static readonly Color OrangeRenk = Color.FromArgb(255, 165, 0);

        public EvyeEkleForm(double tasEn = 600, double tasBoy = 400, double testerePayi = 3.5, List<EvyeBilgisi> mevcutEvyeler = null)
        {
            _genelAyarlar = AyarYoneticisi.Yukle();
            _tasEn = tasEn;
            _tasBoy = tasBoy;
            _testerePayi = testerePayi;
            _mevcutEvyeler = mevcutEvyeler ?? new List<EvyeBilgisi>();
            InitializeUI();
            UpdateUIState();
        }

        /// <summary>
        /// Düzenleme modu: Mevcut evye verilerini yükler
        /// </summary>
        public EvyeEkleForm(EvyeBilgisi mevcut, double tasEn, double tasBoy, double testerePayi, List<EvyeBilgisi> mevcutEvyeler = null)
            : this(tasEn, tasBoy, testerePayi, mevcutEvyeler)
        {
            _duzenlemeModu = true;
            _mevcutEvye = mevcut;
            this.Text = "Evye Düzenle";
            btnKaydet.Text = "💾 GÜNCELLE";
            MevcutDegerlerYukle();
        }

        private void MevcutDegerlerYukle()
        {
            if (_mevcutEvye == null) return;

            // Tip seç
            for (int i = 0; i < cmbTip.Items.Count; i++)
            {
                if ((EvyeTipi)cmbTip.Items[i] == _mevcutEvye.Tip)
                {
                    cmbTip.SelectedIndex = i;
                    break;
                }
            }

            // Boyutlar
            txtEn.Text = _mevcutEvye.En.ToString();
            txtBoy.Text = _mevcutEvye.Boy.ToString();
            txtRadius.Text = _mevcutEvye.KoseRadiusu.ToString();

            if (_mevcutEvye.Tip == EvyeTipi.BataryaTapasi)
            {
                // Batarya tapası verilerini yükle
                if (_mevcutEvye.BagliEvyeIndex >= 0 && _mevcutEvye.BagliEvyeIndex < cmbBagliEvye.Items.Count)
                    cmbBagliEvye.SelectedIndex = _mevcutEvye.BagliEvyeIndex;
                
                _bataryaXModu = _mevcutEvye.BataryaXModu;
                BataryaXToggleGuncelle();
                
                txtBataryaXOfset.Text = _mevcutEvye.BataryaEvyedenX.ToString("0.##");
                txtBataryaYMesafe.Text = _mevcutEvye.BataryaEvyedenY.ToString("0.##");
            }
            else
            {
                // Konum: Varsayılan Soldan/Arkadan/Kenar ile göster
                // BaslangicX = userX - tp → userX = BaslangicX + tp
                _olcuNoktasi = OlcuNoktasi.Kenar;
                _yatayYon = YatayYon.Soldan;
                _dikeyYon = DikeyYon.Arkadan;
                ToggleGuncelle();

                txtX.Text = (_mevcutEvye.BaslangicX + _testerePayi).ToString("0.##");
                txtY.Text = (_mevcutEvye.BaslangicY + _testerePayi).ToString("0.##");
            }

            // Çökertme
            if (_mevcutEvye.CokertmeGenisligi > 0)
                txtCokertmeGen.Text = _mevcutEvye.CokertmeGenisligi.ToString();
            if (_mevcutEvye.CokertmeDerinligi > 0)
                txtCokertmeDer.Text = _mevcutEvye.CokertmeDerinligi.ToString();

            UpdateUIState();
        }

        private void InitializeUI()
        {
            this.Text = "Yeni Evye Parametreleri";
            this.Size = new Size(820, 760);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = ArkaPlan;
            this.ForeColor = Color.White;

            var fBold = new Font("Segoe UI", 10F, FontStyle.Bold);
            var fNormal = new Font("Segoe UI", 9.5F);
            var fSmall = new Font("Segoe UI", 8.5F);

            int px = 20, py = 12;
            int solPanelGenislik = 440;

            // ═══════════════════════════════════════
            // BÖLÜM 1: EVYE TİPİ
            // ═══════════════════════════════════════
            AddSectionLabel("🔧 Evye Tipi", px, py); py += 30;

            cmbTip = new ComboBox
            {
                Location = new Point(px, py),
                Width = 400,
                Font = fNormal,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = InputRenk,
                ForeColor = Color.White
            };

            List<EvyeTipi> tipler = new List<EvyeTipi>();
            if (_genelAyarlar.FrezeModuAktif) tipler.Add(EvyeTipi.Radiuslu);
            tipler.Add(EvyeTipi.Kose45);
            tipler.Add(EvyeTipi.Duz);
            if (_genelAyarlar.FrezeModuAktif) tipler.Add(EvyeTipi.BataryaTapasi);

            this.Controls.Add(cmbTip);
            cmbTip.DataSource = tipler;
            if (cmbTip.Items.Count > 0) cmbTip.SelectedIndex = 0;
            cmbTip.SelectedIndexChanged += CmbTip_SelectedIndexChanged;
            py += 34;

            // ═══════════════════════════════════════
            // BÖLÜM 2: BOYUTLAR
            // ═══════════════════════════════════════
            AddSectionLabel("📐 Boyutlar", px, py); py += 30;

            AddLabel("En (X):", px, py, fNormal, CyanRenk);
            txtEn = AddTextBox("", px + 100, py, 100, fNormal, CyanRenk);
            txtEn.TextChanged += (s, e) => OnizlemeGuncelle();

            AddLabel("Boy (Y):", px + 220, py, fNormal, CyanRenk);
            txtBoy = AddTextBox("", px + 320, py, 100, fNormal, CyanRenk);
            txtBoy.TextChanged += (s, e) => OnizlemeGuncelle();
            py += 32;

            lblRadius = AddLabel("Radius:", px, py, fNormal, OrangeRenk);
            txtRadius = AddTextBox("10", px + 100, py, 100, fNormal, OrangeRenk);
            py += 38;

            // ═══════════════════════════════════════
            // BÖLÜM 3A: STANDART KONUMLANDIRMA (Normal evyeler için)
            // ═══════════════════════════════════════
            int standartBaslangicY = py;
            pnlStandartKonum = new Panel
            {
                Location = new Point(0, py),
                Size = new Size(solPanelGenislik + 40, 260),
                BackColor = Color.Transparent
            };
            this.Controls.Add(pnlStandartKonum);

            int spY = 0;
            AddSectionLabelInPanel("📍 Konumlandırma", px, spY, pnlStandartKonum); spY += 30;

            // --- ÖLÇÜ NOKTASI ---
            AddLabelInPanel("Ölçü Noktası:", px, spY, fBold, pnlStandartKonum);
            spY += 24;

            btnKenar = MakeToggleInPanel("📏 Evye Kenarı", px, spY, 200, 36, true, pnlStandartKonum);
            btnKenar.Click += (s, e) => { _olcuNoktasi = OlcuNoktasi.Kenar; ToggleGuncelle(); };

            btnMerkez = MakeToggleInPanel("✚ Evye Merkezi", px + 210, spY, 200, 36, false, pnlStandartKonum);
            btnMerkez.Click += (s, e) => { _olcuNoktasi = OlcuNoktasi.Merkez; ToggleGuncelle(); };
            spY += 44;

            // --- X YÖNÜ ---
            AddLabelInPanel("X Ölçü Yönü:", px, spY, fBold, pnlStandartKonum);
            spY += 24;

            btnSoldan = MakeToggleInPanel("◀ Soldan", px, spY, 200, 36, true, pnlStandartKonum);
            btnSoldan.Click += (s, e) => { _yatayYon = YatayYon.Soldan; ToggleGuncelle(); };

            btnSagdan = MakeToggleInPanel("Sağdan ▶", px + 210, spY, 200, 36, false, pnlStandartKonum);
            btnSagdan.Click += (s, e) => { _yatayYon = YatayYon.Sagdan; ToggleGuncelle(); };
            spY += 44;

            // --- Y YÖNÜ ---
            AddLabelInPanel("Y Ölçü Yönü:", px, spY, fBold, pnlStandartKonum);
            spY += 24;

            btnArkadan = MakeToggleInPanel("▲ Arkadan (Üst)", px, spY, 200, 36, true, pnlStandartKonum);
            btnArkadan.Click += (s, e) => { _dikeyYon = DikeyYon.Arkadan; ToggleGuncelle(); };

            btnOnden = MakeToggleInPanel("▼ Önden (Alt)", px + 210, spY, 200, 36, false, pnlStandartKonum);
            btnOnden.Click += (s, e) => { _dikeyYon = DikeyYon.Onden; ToggleGuncelle(); };
            spY += 48;

            // ═══════════════════════════════════════
            // BÖLÜM 3B: BATARYA TAPASI KONUM PANELİ
            // ═══════════════════════════════════════
            pnlBataryaKonumGroup = new Panel
            {
                Location = new Point(0, py),
                Size = new Size(solPanelGenislik + 40, 260),
                BackColor = Color.Transparent,
                Visible = false
            };
            this.Controls.Add(pnlBataryaKonumGroup);

            int bpY = 0;
            AddSectionLabelInPanel("🔩 Batarya Tapası Konumu (Evyeye Göre)", px, bpY, pnlBataryaKonumGroup); bpY += 30;

            // Bağlı evye seçimi
            AddLabelInPanel("Bağlı Evye:", px, bpY, fBold, pnlBataryaKonumGroup, Color.FromArgb(0, 200, 255));
            bpY += 24;

            cmbBagliEvye = new ComboBox
            {
                Location = new Point(px, bpY),
                Width = 400,
                Font = fNormal,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = InputRenk,
                ForeColor = Color.White
            };
            pnlBataryaKonumGroup.Controls.Add(cmbBagliEvye);
            cmbBagliEvye.SelectedIndexChanged += (s, e) => OnizlemeGuncelle();
            bpY += 34;

            // X Konum Modu
            AddLabelInPanel("X Pozisyonu:", px, bpY, fBold, pnlBataryaKonumGroup, Color.White);
            bpY += 24;

            btnXMerkez = MakeToggleInPanel("⊕ Evye Merkezinde", px, bpY, 130, 34, true, pnlBataryaKonumGroup);
            btnXMerkez.Click += (s, e) => { _bataryaXModu = BataryaXKonum.EvyeMerkezi; BataryaXToggleGuncelle(); };

            btnXSoldan = MakeToggleInPanel("◀ Soldan", px + 138, bpY, 120, 34, false, pnlBataryaKonumGroup);
            btnXSoldan.Click += (s, e) => { _bataryaXModu = BataryaXKonum.EvyeSolundan; BataryaXToggleGuncelle(); };

            btnXSagdan = MakeToggleInPanel("Sağdan ▶", px + 266, bpY, 120, 34, false, pnlBataryaKonumGroup);
            btnXSagdan.Click += (s, e) => { _bataryaXModu = BataryaXKonum.EvyeSagindan; BataryaXToggleGuncelle(); };
            bpY += 42;

            // X Ofset mesafesi (Merkezde ise gizli)
            lblBataryaXOfset = AddLabelInPanel("X Mesafe:", px, bpY, fNormal, pnlBataryaKonumGroup, GoldRenk);
            txtBataryaXOfset = AddTextBoxInPanel("0", px + 110, bpY - 3, 100, fNormal, pnlBataryaKonumGroup);
            txtBataryaXOfset.TextChanged += (s, e) => OnizlemeGuncelle();
            bpY += 34;

            // Y Mesafe (evye arka kenarından)
            AddLabelInPanel("Y Mesafe:", px, bpY, fNormal, pnlBataryaKonumGroup, GoldRenk);
            var lblYAciklama = AddLabelInPanel("(evye üst kenarından)", px + 230, bpY, fSmall, pnlBataryaKonumGroup, Color.FromArgb(120, 125, 135));
            txtBataryaYMesafe = AddTextBoxInPanel("50", px + 110, bpY - 3, 100, fNormal, pnlBataryaKonumGroup);
            txtBataryaYMesafe.TextChanged += (s, e) => OnizlemeGuncelle();

            py += 260;

            // ═══════════════════════════════════════
            // BÖLÜM 4: MESAFELER (Normal evye)
            // ═══════════════════════════════════════
            AddSectionLabel("📏 Mesafeler", px, py); py += 30;

            lblX = AddLabel("X: Soldan kenara:", px, py, fNormal, GoldRenk);
            txtX = AddTextBox("0", px + 160, py, 100, fNormal, GoldRenk);
            txtX.TextChanged += (s, e) => OnizlemeGuncelle();

            // Taş bilgisi
            AddLabel($"Taş: {_tasEn:0}x{_tasBoy:0}", px + 280, py, fSmall, Color.FromArgb(110, 115, 125));
            py += 32;

            lblY = AddLabel("Y: Arkadan kenara:", px, py, fNormal, GoldRenk);
            txtY = AddTextBox("0", px + 160, py, 100, fNormal, GoldRenk);
            txtY.TextChanged += (s, e) => OnizlemeGuncelle();
            py += 38;

            // Özet etiketi
            _lblOzet = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(140, 145, 155),
                Font = fSmall,
                AutoSize = false,
                Size = new Size(420, 18),
                Location = new Point(px, py),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(_lblOzet);
            py += 24;

            // ═══════════════════════════════════════
            // BÖLÜM 5: ÇÖKERTME
            // ═══════════════════════════════════════
            pnlCokertmeGroup = new Panel
            {
                Location = new Point(px, py),
                Size = new Size(420, 80),
                BackColor = Color.Transparent
            };
            this.Controls.Add(pnlCokertmeGroup);

            lblCokertmeBaslik = new Label
            {
                Text = "--- Çökertme Ayarları ---",
                ForeColor = Color.FromArgb(150, 100, 200),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 0)
            };
            pnlCokertmeGroup.Controls.Add(lblCokertmeBaslik);

            lblCokertmeGen = AddLabelInPanel("Genişliği:", 0, 26, fNormal, pnlCokertmeGroup);
            txtCokertmeGen = AddTextBoxInPanel("", 100, 23, 100, fNormal, pnlCokertmeGroup);

            lblCokertmeDer = AddLabelInPanel("Derinliği:", 220, 26, fNormal, pnlCokertmeGroup);
            txtCokertmeDer = AddTextBoxInPanel("", 320, 23, 100, fNormal, pnlCokertmeGroup);

            lblCokertmeBilgi = new Label
            {
                Text = "Boş bırakılırsa işleme alınmaz",
                ForeColor = Color.FromArgb(100, 105, 115),
                Font = fSmall,
                AutoSize = true,
                Location = new Point(0, 55)
            };
            pnlCokertmeGroup.Controls.Add(lblCokertmeBilgi);

            py += 90;

            // ═══════════════════════════════════════
            // ALT BUTONLAR
            // ═══════════════════════════════════════
            btnKaydet = new Button
            {
                Text = "✅ EKLE",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Size = new Size(200, 48),
                Location = new Point(px, py),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);

            btnIptal = new Button
            {
                Text = "İPTAL",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Size = new Size(120, 48),
                Location = new Point(px + 220, py),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnIptal);

            // ═══════════════════════════════════════
            // CANLI ÖNİZLEME PANELİ (Sağ taraf)
            // ═══════════════════════════════════════
            int onizlemeX = solPanelGenislik + 50;
            int onizlemeW = this.ClientSize.Width - onizlemeX - 15;
            int onizlemeH = this.ClientSize.Height - 30;

            pnlOnizleme = new Panel
            {
                Location = new Point(onizlemeX, 12),
                Size = new Size(Math.Max(onizlemeW, 300), Math.Max(onizlemeH, 400)),
                BackColor = Color.FromArgb(18, 18, 22),
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlOnizleme.Paint += PnlOnizleme_Paint;
            this.Controls.Add(pnlOnizleme);

            // Ayırıcı çizgi
            var ayirici = new Panel
            {
                Location = new Point(solPanelGenislik + 38, 12),
                Size = new Size(2, onizlemeH),
                BackColor = Color.FromArgb(50, 55, 60)
            };
            this.Controls.Add(ayirici);

            // Varsayılan toggle durumu
            ToggleGuncelle();
            BataryaXToggleGuncelle();
        }

        // ═══════════════════════════════════════
        // CANLI ÖNİZLEME ÇİZİMİ
        // ═══════════════════════════════════════
        private void OnizlemeGuncelle()
        {
            pnlOnizleme?.Invalidate();
        }

        private void PnlOnizleme_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(18, 18, 22));

            int panelW = pnlOnizleme.Width;
            int panelH = pnlOnizleme.Height;

            EvyeTipi secilen = EvyeTipi.Duz;
            if (cmbTip.SelectedItem != null) secilen = (EvyeTipi)cmbTip.SelectedItem;

            if (secilen == EvyeTipi.BataryaTapasi)
            {
                CizBataryaOnizlemeYakin(g, panelW, panelH);
            }
            else
            {
                CizNormalOnizleme(g, panelW, panelH);
            }
        }

        /// <summary>
        /// Normal evye modunda: tezgah + mevcut evyeler + yeni evye önizleme
        /// </summary>
        private void CizNormalOnizleme(Graphics g, int panelW, int panelH)
        {
            // Başlık
            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(160, 165, 175)))
            {
                g.DrawString("📐 Canlı Önizleme", font, brush, 8, 8);
            }

            int marj = 40;
            int cizimW = panelW - marj * 2;
            int cizimH = panelH - marj * 2 - 20;
            if (cizimW <= 0 || cizimH <= 0) return;

            double olcekX = cizimW / _tasEn;
            double olcekY = cizimH / _tasBoy;
            double olcek = Math.Min(olcekX, olcekY);

            int tasW = (int)(_tasEn * olcek);
            int tasH = (int)(_tasBoy * olcek);
            int tasX = marj + (cizimW - tasW) / 2;
            int tasY = marj + 20 + (cizimH - tasH) / 2;

            // Taş çiz
            using (var fill = new SolidBrush(Color.FromArgb(45, 48, 52)))
            using (var border = new Pen(Color.FromArgb(80, 85, 90), 2))
            {
                g.FillRectangle(fill, tasX, tasY, tasW, tasH);
                g.DrawRectangle(border, tasX, tasY, tasW, tasH);
            }

            using (var font = new Font("Segoe UI", 7.5F))
            using (var brush = new SolidBrush(Color.FromArgb(120, 125, 135)))
            {
                g.DrawString($"{_tasEn:0} mm", font, brush, tasX + tasW / 2 - 20, tasY - 16);
                g.DrawString("ARKA", font, brush, tasX + tasW / 2 - 15, tasY - 28);
                g.DrawString("ÖN", font, brush, tasX + tasW / 2 - 10, tasY + tasH + 4);
            }

            // Mevcut evyeleri çiz
            if (_mevcutEvyeler != null)
            {
                foreach (var ev in _mevcutEvyeler)
                {
                    if (ev.Tip == EvyeTipi.BataryaTapasi) continue;
                    double evX = ev.BaslangicX + _testerePayi;
                    double evY = ev.BaslangicY + _testerePayi;
                    int ex = tasX + (int)(evX * olcek);
                    int ey = tasY + (int)(evY * olcek);
                    int ew = (int)(ev.En * olcek);
                    int eh = (int)(ev.Boy * olcek);

                    using (var fill = new SolidBrush(Color.FromArgb(50, 255, 165, 0)))
                    using (var border = new Pen(Color.FromArgb(120, 255, 165, 0), 1.5f))
                    {
                        g.FillRectangle(fill, ex, ey, ew, eh);
                        g.DrawRectangle(border, ex, ey, ew, eh);
                    }
                }
            }

            // Yeni evye önizleme
            double.TryParse(txtEn.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double evyeEn);
            double.TryParse(txtBoy.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double evyeBoy);
            double.TryParse(txtX.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double userX);
            double.TryParse(txtY.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double userY);

            if (evyeEn > 0 && evyeBoy > 0)
            {
                HesaplaBaslangicKonumu(userX, userY, evyeEn, evyeBoy, out double bX, out double bY);
                int ex = tasX + (int)((bX + _testerePayi) * olcek);
                int ey = tasY + (int)((bY + _testerePayi) * olcek);
                int ew = (int)(evyeEn * olcek);
                int eh = (int)(evyeBoy * olcek);

                using (var fill = new SolidBrush(Color.FromArgb(60, 0, 255, 100)))
                using (var border = new Pen(Color.FromArgb(0, 255, 100), 2) { DashStyle = DashStyle.Dash })
                {
                    g.FillRectangle(fill, ex, ey, ew, eh);
                    g.DrawRectangle(border, ex, ey, ew, eh);
                }
                using (var font = new Font("Segoe UI", 8F, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.FromArgb(0, 255, 100)))
                {
                    string text = "YENİ EVYE";
                    SizeF ts = g.MeasureString(text, font);
                    g.DrawString(text, font, brush, ex + ew / 2 - ts.Width / 2, ey + eh / 2 - ts.Height / 2);
                }
            }
        }

        /// <summary>
        /// Batarya tapası modunda: Yakınlaştırılmış evye üst yarısı + batarya deliği.
        /// Tezgahın üst kenarı → evyenin üst yarısı arasını gösterir.
        /// Tüm ölçüler batarya MERKEZİNE göre.
        /// </summary>
        private void CizBataryaOnizlemeYakin(Graphics g, int panelW, int panelH)
        {
            // Başlık
            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(160, 165, 175)))
            {
                g.DrawString("🔩 Batarya Tapası Önizleme", font, brush, 8, 8);
            }

            double.TryParse(txtEn.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double tapaCapi);

            // Bağlı evye kontrolü
            int bagliIdx = BagliEvyeGercekIndex();
            if (bagliIdx < 0 || _mevcutEvyeler == null || bagliIdx >= _mevcutEvyeler.Count)
            {
                using (var font = new Font("Segoe UI", 10F, FontStyle.Italic))
                using (var brush = new SolidBrush(Color.FromArgb(200, 200, 50)))
                {
                    g.DrawString("⚠ Önce bir evye ekleyin,\nsonra batarya tapasını\nekleyebilirsiniz.", font, brush, 20, panelH / 2 - 30);
                }
                return;
            }

            var bagliEvye = _mevcutEvyeler[bagliIdx];
            double evyeAbsX = bagliEvye.BaslangicX + _testerePayi;
            double evyeAbsY = bagliEvye.BaslangicY + _testerePayi;
            double evyeEn = bagliEvye.En;
            double evyeBoy = bagliEvye.Boy;

            // Y mesafe ve X ofset
            double.TryParse(txtBataryaYMesafe.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double yMesafe);
            double.TryParse(txtBataryaXOfset.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double xOfset);

            if (yMesafe <= 0) yMesafe = 50; // varsayılan gösterim için

            // ═════════════════════════════════════
            // GÖRÜNTÜLEME ALANI HESAPLA
            // Sadece evye üst kenarı + yukarısı gösterilecek
            // ═════════════════════════════════════
            // Görünür alan: evyenin üst %40'ı + evye ile tezgah üst kenarı arası
            double evyeGorunurBoy = evyeBoy * 0.4;
            double tezgahUstMesafe = evyeAbsY; // evye üst kenarı ile tezgah üst kenarı arası
            
            // Görüntülenecek bölge (mm cinsinden)
            double alanSolX = evyeAbsX - 30; // solda biraz boşluk
            double alanSagX = evyeAbsX + evyeEn + 30; // sağda biraz boşluk
            double alanUstY = 0; // tezgah üst kenarı
            double alanAltY = evyeAbsY + evyeGorunurBoy + 20; // evyenin %40'ı + biraz alt

            // Tapa genişliği de hesaba kat
            if (tapaCapi > 0)
            {
                double bataryaMerkezX = evyeAbsX + evyeEn / 2.0;
                if (_bataryaXModu == BataryaXKonum.EvyeSolundan)
                    bataryaMerkezX = evyeAbsX + xOfset;
                else if (_bataryaXModu == BataryaXKonum.EvyeSagindan)
                    bataryaMerkezX = evyeAbsX + evyeEn - xOfset;

                alanSolX = Math.Min(alanSolX, bataryaMerkezX - tapaCapi - 20);
                alanSagX = Math.Max(alanSagX, bataryaMerkezX + tapaCapi + 20);
            }

            double alanW = alanSagX - alanSolX;
            double alanH = alanAltY - alanUstY;
            if (alanW <= 0 || alanH <= 0) return;

            // Ölçek hesapla (yakınlaştırılmış)
            int marj = 50;
            int cizimW = panelW - marj * 2;
            int cizimH = panelH - marj * 2 - 30;
            if (cizimW <= 0 || cizimH <= 0) return;

            double olcek = Math.Min(cizimW / alanW, cizimH / alanH);
            int ofsX = marj + (int)((cizimW - alanW * olcek) / 2.0);
            int ofsY = marj + 25 + (int)((cizimH - alanH * olcek) / 2.0);

            // Makine koordinatından ekran koordinatına
            int SX(double mm) => ofsX + (int)((mm - alanSolX) * olcek);
            int SY(double mm) => ofsY + (int)((mm - alanUstY) * olcek);

            // ═════════════════════════════════════
            // TEZGAH ÜST KENARI
            // ═════════════════════════════════════
            int tezgahUstPx = SY(0);
            using (var pen = new Pen(Color.FromArgb(100, 110, 120), 2))
            {
                g.DrawLine(pen, SX(alanSolX), tezgahUstPx, SX(alanSagX), tezgahUstPx);
            }
            // Tezgah arka kenar üst alana hafif dolgu
            using (var fill = new SolidBrush(Color.FromArgb(20, 255, 255, 255)))
            {
                int tyTop = Math.Max(ofsY - 10, SY(alanUstY));
                g.FillRectangle(fill, SX(alanSolX), tyTop, (int)(alanW * olcek), tezgahUstPx - tyTop);
            }
            using (var font = new Font("Segoe UI", 8F, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(130, 140, 150)))
            {
                g.DrawString("▲ TEZGAH ÜST KENARI (ARKA)", font, brush, SX(alanSolX + alanW / 2) - 80, tezgahUstPx - 18);
            }

            // ═════════════════════════════════════
            // EVYE ÜST YARISI (kesik gösterim)
            // ═════════════════════════════════════
            int evyeSolPx = SX(evyeAbsX);
            int evyeUstPx = SY(evyeAbsY);
            int evyeEnPx = (int)(evyeEn * olcek);
            int evyeGorunurBoyPx = (int)(evyeGorunurBoy * olcek);

            // Evye dolgu (üst kısmı)
            using (var fill = new SolidBrush(Color.FromArgb(80, 255, 165, 0)))
            {
                g.FillRectangle(fill, evyeSolPx, evyeUstPx, evyeEnPx, evyeGorunurBoyPx);
            }
            // Evye kenarları (sol, üst, sağ çizili — alt kesik)
            using (var pen = new Pen(Color.FromArgb(255, 165, 0), 2.5f))
            {
                // Üst kenar
                g.DrawLine(pen, evyeSolPx, evyeUstPx, evyeSolPx + evyeEnPx, evyeUstPx);
                // Sol kenar
                g.DrawLine(pen, evyeSolPx, evyeUstPx, evyeSolPx, evyeUstPx + evyeGorunurBoyPx);
                // Sağ kenar
                g.DrawLine(pen, evyeSolPx + evyeEnPx, evyeUstPx, evyeSolPx + evyeEnPx, evyeUstPx + evyeGorunurBoyPx);
            }
            // Kesik çizgi (alt tarafta evyenin devam ettiğini göster)
            using (var pen = new Pen(Color.FromArgb(150, 255, 165, 0), 1.5f) { DashStyle = DashStyle.Dot })
            {
                int kesikY = evyeUstPx + evyeGorunurBoyPx;
                g.DrawLine(pen, evyeSolPx + 5, kesikY, evyeSolPx + evyeEnPx - 5, kesikY);
            }

            // Evye etiketi
            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(255, 165, 0)))
            {
                string tipStr = bagliEvye.Tip == EvyeTipi.Radiuslu ? "R" : bagliEvye.Tip == EvyeTipi.Kose45 ? "45°" : "Düz";
                string text = $"EVYE {tipStr} {evyeEn:0}x{evyeBoy:0}";
                SizeF ts = g.MeasureString(text, font);
                g.DrawString(text, font, brush, evyeSolPx + evyeEnPx / 2 - ts.Width / 2, evyeUstPx + evyeGorunurBoyPx / 2 - ts.Height / 2);
            }

            // ═════════════════════════════════════
            // BATARYA DELİĞİ
            // ═════════════════════════════════════
            if (tapaCapi <= 0) return;

            // Batarya merkez X hesapla
            double batMerkezX;
            switch (_bataryaXModu)
            {
                case BataryaXKonum.EvyeSolundan:
                    batMerkezX = evyeAbsX + xOfset;
                    break;
                case BataryaXKonum.EvyeSagindan:
                    batMerkezX = evyeAbsX + evyeEn - xOfset;
                    break;
                case BataryaXKonum.EvyeMerkezi:
                default:
                    batMerkezX = evyeAbsX + evyeEn / 2.0;
                    break;
            }

            // Batarya merkez Y (evyenin üst kenarından yukarı)
            double batMerkezY = evyeAbsY - yMesafe;

            int bcx = SX(batMerkezX);
            int bcy = SY(batMerkezY);
            int capPx = Math.Max((int)(tapaCapi * olcek), 8);

            // Delik dolgusu
            using (var fill = new SolidBrush(Color.FromArgb(80, 0, 200, 255)))
            using (var border = new Pen(Color.FromArgb(0, 200, 255), 3f))
            {
                g.FillEllipse(fill, bcx - capPx / 2, bcy - capPx / 2, capPx, capPx);
                g.DrawEllipse(border, bcx - capPx / 2, bcy - capPx / 2, capPx, capPx);
            }

            // Merkez artı işareti
            using (var pen = new Pen(Color.FromArgb(220, 0, 200, 255), 2f))
            {
                int haçBoy = Math.Max(capPx / 3, 6);
                g.DrawLine(pen, bcx - haçBoy, bcy, bcx + haçBoy, bcy);
                g.DrawLine(pen, bcx, bcy - haçBoy, bcx, bcy + haçBoy);
            }

            // Delik etiketi
            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(0, 220, 255)))
            {
                string text = $"⌀{tapaCapi:0} mm";
                SizeF ts = g.MeasureString(text, font);
                g.DrawString(text, font, brush, bcx - ts.Width / 2, bcy + capPx / 2 + 6);
            }

            // ═════════════════════════════════════
            // ÖLÇÜ ÇİZGİLERİ — MERKEZE GÖRE
            // ═════════════════════════════════════

            // 1) Y ÖLÇÜSÜ: Evye üst kenarından → batarya MERKEZİNE
            using (var pen = new Pen(Color.FromArgb(220, 255, 215, 0), 1.5f) { DashStyle = DashStyle.Dash })
            using (var fontOlcu = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var fontAciklama = new Font("Segoe UI", 7F))
            using (var brushOlcu = new SolidBrush(Color.FromArgb(255, 215, 0)))
            using (var brushAciklama = new SolidBrush(Color.FromArgb(180, 185, 190)))
            {
                int cizgiX = bcx + capPx / 2 + 20;
                
                // Dikey ölçü çizgisi
                g.DrawLine(pen, cizgiX, evyeUstPx, cizgiX, bcy);
                
                // Yatay tik çizgileri (evye üst kenarı ve batarya merkezi)
                g.DrawLine(pen, cizgiX - 6, evyeUstPx, cizgiX + 6, evyeUstPx);
                g.DrawLine(pen, cizgiX - 6, bcy, cizgiX + 6, bcy);

                // Ok uçları
                int okBoy = 7;
                // Üst ok (aşağı bakan)
                g.DrawLine(pen, cizgiX - 4, evyeUstPx + okBoy, cizgiX, evyeUstPx);
                g.DrawLine(pen, cizgiX + 4, evyeUstPx + okBoy, cizgiX, evyeUstPx);
                // Alt ok (yukarı bakan)
                g.DrawLine(pen, cizgiX - 4, bcy - okBoy, cizgiX, bcy);
                g.DrawLine(pen, cizgiX + 4, bcy - okBoy, cizgiX, bcy);

                // Ölçü değeri
                string yStr = $"Y: {yMesafe:0.#} mm";
                SizeF ts = g.MeasureString(yStr, fontOlcu);
                int labelY = (evyeUstPx + bcy) / 2 - (int)(ts.Height / 2);
                g.DrawString(yStr, fontOlcu, brushOlcu, cizgiX + 10, labelY);

                // "merkeze" açıklaması
                string aciklama = "(merkeze)";
                SizeF acTs = g.MeasureString(aciklama, fontAciklama);
                g.DrawString(aciklama, fontAciklama, brushAciklama, cizgiX + 10, labelY + ts.Height);
            }

            // 2) X ÖLÇÜSÜ (sadece Soldan/Sağdan modunda)
            if (_bataryaXModu != BataryaXKonum.EvyeMerkezi && xOfset > 0)
            {
                int xRefPx;
                string xYon;
                if (_bataryaXModu == BataryaXKonum.EvyeSolundan)
                {
                    xRefPx = SX(evyeAbsX);
                    xYon = "Soldan";
                }
                else
                {
                    xRefPx = SX(evyeAbsX + evyeEn);
                    xYon = "Sağdan";
                }

                using (var pen = new Pen(Color.FromArgb(220, 255, 165, 0), 1.5f) { DashStyle = DashStyle.Dash })
                using (var fontOlcu = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (var fontAciklama = new Font("Segoe UI", 7F))
                using (var brushOlcu = new SolidBrush(Color.FromArgb(255, 165, 0)))
                using (var brushAciklama = new SolidBrush(Color.FromArgb(180, 185, 190)))
                {
                    int cizgiY = bcy - capPx / 2 - 18;

                    // Yatay ölçü çizgisi
                    g.DrawLine(pen, xRefPx, cizgiY, bcx, cizgiY);

                    // Dikey tik çizgileri
                    g.DrawLine(pen, xRefPx, cizgiY - 6, xRefPx, cizgiY + 6);
                    g.DrawLine(pen, bcx, cizgiY - 6, bcx, cizgiY + 6);

                    // Ok uçları
                    int minPx = Math.Min(xRefPx, bcx);
                    int maxPx = Math.Max(xRefPx, bcx);
                    g.DrawLine(pen, minPx + 7, cizgiY - 4, minPx, cizgiY);
                    g.DrawLine(pen, minPx + 7, cizgiY + 4, minPx, cizgiY);
                    g.DrawLine(pen, maxPx - 7, cizgiY - 4, maxPx, cizgiY);
                    g.DrawLine(pen, maxPx - 7, cizgiY + 4, maxPx, cizgiY);

                    // Ölçü değeri
                    string xStr = $"X: {xOfset:0.#} mm";
                    SizeF ts = g.MeasureString(xStr, fontOlcu);
                    int labelX = (xRefPx + bcx) / 2 - (int)(ts.Width / 2);
                    g.DrawString(xStr, fontOlcu, brushOlcu, labelX, cizgiY - ts.Height - 4);

                    // Açıklama
                    string aciklama = $"({xYon} → merkeze)";
                    SizeF acTs = g.MeasureString(aciklama, fontAciklama);
                    g.DrawString(aciklama, fontAciklama, brushAciklama, labelX, cizgiY - ts.Height - 4 - acTs.Height);
                }
            }
            else if (_bataryaXModu == BataryaXKonum.EvyeMerkezi)
            {
                // Merkez modu: Dikey merkez çizgisi (evye ortasında olduğunu göster)
                using (var pen = new Pen(Color.FromArgb(60, 0, 200, 255), 1) { DashStyle = DashStyle.DashDot })
                {
                    g.DrawLine(pen, bcx, evyeUstPx - 5, bcx, evyeUstPx + evyeGorunurBoyPx);
                }
                using (var font = new Font("Segoe UI", 7F, FontStyle.Italic))
                using (var brush = new SolidBrush(Color.FromArgb(100, 110, 130)))
                {
                    g.DrawString("evye merkezi", font, brush, bcx - 30, evyeUstPx + evyeGorunurBoyPx + 2);
                }
            }

            // Bilgi metni (alt)
            using (var font = new Font("Segoe UI", 7.5F))
            using (var brush = new SolidBrush(Color.FromArgb(100, 110, 120)))
            {
                string bilgi = "💡 Ölçüler batarya deliği MERKEZİNE göre";
                g.DrawString(bilgi, font, brush, 8, panelH - 22);
            }
        }

        // ═══════════════════════════════════════
        // TOGGLE BUTON GÖRSEL GÜNCELLEME
        // ═══════════════════════════════════════
        private void ToggleGuncelle()
        {
            // Ölçü noktası
            SetToggleState(btnKenar, _olcuNoktasi == OlcuNoktasi.Kenar, AktifKenar);
            SetToggleState(btnMerkez, _olcuNoktasi == OlcuNoktasi.Merkez, AktifMerkez);

            // X yönü
            SetToggleState(btnSoldan, _yatayYon == YatayYon.Soldan, AktifKenar);
            SetToggleState(btnSagdan, _yatayYon == YatayYon.Sagdan, AktifKenar);

            // Y yönü
            SetToggleState(btnArkadan, _dikeyYon == DikeyYon.Arkadan, AktifKenar);
            SetToggleState(btnOnden, _dikeyYon == DikeyYon.Onden, AktifKenar);

            // Label'ları güncelle
            string xYon = _yatayYon == YatayYon.Soldan ? "Soldan" : "Sağdan";
            string yYon = _dikeyYon == DikeyYon.Arkadan ? "Arkadan" : "Önden";
            string nokta = _olcuNoktasi == OlcuNoktasi.Kenar ? "kenara" : "merkeze";

            lblX.Text = $"X: {xYon} {nokta}:";
            lblY.Text = $"Y: {yYon} {nokta}:";

            _lblOzet.Text = $"💡 {xYon} ve {yYon} → evye {nokta} ölçü";

            OnizlemeGuncelle();
        }

        private void BataryaXToggleGuncelle()
        {
            SetToggleState(btnXMerkez, _bataryaXModu == BataryaXKonum.EvyeMerkezi, AktifKenar);
            SetToggleState(btnXSoldan, _bataryaXModu == BataryaXKonum.EvyeSolundan, AktifKenar);
            SetToggleState(btnXSagdan, _bataryaXModu == BataryaXKonum.EvyeSagindan, AktifKenar);

            // X Mesafe alanını sadece Soldan/Sağdan modunda göster
            bool xMesafeGorunur = _bataryaXModu != BataryaXKonum.EvyeMerkezi;
            lblBataryaXOfset.Visible = xMesafeGorunur;
            txtBataryaXOfset.Visible = xMesafeGorunur;

            if (_bataryaXModu == BataryaXKonum.EvyeSolundan)
                lblBataryaXOfset.Text = "Soldan X:";
            else if (_bataryaXModu == BataryaXKonum.EvyeSagindan)
                lblBataryaXOfset.Text = "Sağdan X:";

            OnizlemeGuncelle();
        }

        private void BagliEvyeListesiDoldur()
        {
            cmbBagliEvye.Items.Clear();
            if (_mevcutEvyeler == null || _mevcutEvyeler.Count == 0)
            {
                cmbBagliEvye.Items.Add("(Önce evye ekleyin)");
                cmbBagliEvye.SelectedIndex = 0;
                cmbBagliEvye.Enabled = false;
                return;
            }

            cmbBagliEvye.Enabled = true;
            for (int i = 0; i < _mevcutEvyeler.Count; i++)
            {
                var ev = _mevcutEvyeler[i];
                if (ev.Tip == EvyeTipi.BataryaTapasi) continue;

                string tipStr = ev.Tip == EvyeTipi.Radiuslu ? "R" : ev.Tip == EvyeTipi.Kose45 ? "45°" : "Düz";
                cmbBagliEvye.Items.Add($"Evye {i + 1}: {tipStr} {ev.En:0}x{ev.Boy:0}");
            }

            if (cmbBagliEvye.Items.Count > 0)
                cmbBagliEvye.SelectedIndex = 0;
        }

        /// <summary>
        /// Bağlı evye ComboBox indeksinden gerçek evye listesi indeksine çevirme
        /// (BataryaTapası olan evyeleri atlıyoruz)
        /// </summary>
        private int BagliEvyeGercekIndex()
        {
            if (cmbBagliEvye.SelectedIndex < 0 || _mevcutEvyeler == null) return -1;

            int sayac = 0;
            for (int i = 0; i < _mevcutEvyeler.Count; i++)
            {
                if (_mevcutEvyeler[i].Tip == EvyeTipi.BataryaTapasi) continue;
                if (sayac == cmbBagliEvye.SelectedIndex) return i;
                sayac++;
            }
            return -1;
        }

        private void SetToggleState(Button btn, bool aktif, Color aktifRenk)
        {
            if (aktif)
            {
                btn.BackColor = aktifRenk;
                btn.ForeColor = Color.Black;
                btn.FlatAppearance.BorderColor = aktifRenk;
                btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
            else
            {
                btn.BackColor = PasifRenk;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = Color.FromArgb(80, 85, 90);
                btn.Font = new Font("Segoe UI", 9F);
            }
        }

        private Button MakeToggle(string text, int x, int y, int w, int h, bool aktif)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F, aktif ? FontStyle.Bold : FontStyle.Regular),
                Size = new Size(w, h),
                Location = new Point(x, y),
                BackColor = aktif ? AktifKenar : PasifRenk,
                ForeColor = aktif ? Color.Black : Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = aktif ? AktifKenar : Color.FromArgb(80, 85, 90);
            this.Controls.Add(btn);
            return btn;
        }

        private Button MakeToggleInPanel(string text, int x, int y, int w, int h, bool aktif, Panel parent)
        {
            var btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F, aktif ? FontStyle.Bold : FontStyle.Regular),
                Size = new Size(w, h),
                Location = new Point(x, y),
                BackColor = aktif ? AktifKenar : PasifRenk,
                ForeColor = aktif ? Color.Black : Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = aktif ? AktifKenar : Color.FromArgb(80, 85, 90);
            parent.Controls.Add(btn);
            return btn;
        }

        // ═══════════════════════════════════════
        // DÖNÜŞÜM FORMÜLÜ
        // ═══════════════════════════════════════
        private void HesaplaBaslangicKonumu(double userX, double userY, double evyeEn, double evyeBoy,
            out double baslangicX, out double baslangicY)
        {
            double tp = _testerePayi;

            // --- X EKSENİ ---
            if (_olcuNoktasi == OlcuNoktasi.Kenar)
            {
                if (_yatayYon == YatayYon.Soldan)
                {
                    // Soldan → evye sol kenarına
                    baslangicX = userX - tp;
                }
                else
                {
                    // Sağdan → evye sağ kenarına
                    baslangicX = _tasEn - userX - evyeEn - tp;
                }
            }
            else // Merkez
            {
                if (_yatayYon == YatayYon.Soldan)
                {
                    // Soldan → evye merkezine
                    baslangicX = userX - evyeEn / 2.0 - tp;
                }
                else
                {
                    // Sağdan → evye merkezine
                    baslangicX = _tasEn - userX - evyeEn / 2.0 - tp;
                }
            }

            // --- Y EKSENİ ---
            if (_olcuNoktasi == OlcuNoktasi.Kenar)
            {
                if (_dikeyYon == DikeyYon.Arkadan)
                {
                    // Arkadan → evye arka kenarına
                    baslangicY = userY - tp;
                }
                else
                {
                    // Önden → evye ön kenarına
                    baslangicY = _tasBoy - userY - evyeBoy - tp;
                }
            }
            else // Merkez
            {
                if (_dikeyYon == DikeyYon.Arkadan)
                {
                    // Arkadan → evye merkezine
                    baslangicY = userY - evyeBoy / 2.0 - tp;
                }
                else
                {
                    // Önden → evye merkezine
                    baslangicY = _tasBoy - userY - evyeBoy / 2.0 - tp;
                }
            }
        }

        // ═══════════════════════════════════════
        // TİP DEĞİŞİKLİĞİ
        // ═══════════════════════════════════════
        private void CmbTip_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateUIState();
        }

        private void UpdateUIState()
        {
            if (cmbTip.SelectedItem == null) return;
            EvyeTipi secilen = (EvyeTipi)cmbTip.SelectedItem;

            if (secilen == EvyeTipi.BataryaTapasi)
            {
                txtEn.Enabled = true;
                txtEn.BackColor = InputRenk;
                txtBoy.Text = txtEn.Text;
                txtBoy.Enabled = false;
                txtBoy.BackColor = Color.FromArgb(38, 40, 44);
                txtRadius.Text = "0";
                txtRadius.Enabled = false;
                txtRadius.BackColor = Color.FromArgb(38, 40, 44);
                lblRadius.Visible = false;
                txtRadius.Visible = false;
                pnlCokertmeGroup.Visible = false;

                // Standart konumlandırmayı gizle, batarya panelini göster
                pnlStandartKonum.Visible = false;
                pnlBataryaKonumGroup.Visible = true;
                BagliEvyeListesiDoldur();

                // Mesafe alanlarını gizle (bataryada kullanılmıyor)
                lblX.Visible = false;
                txtX.Visible = false;
                lblY.Visible = false;
                txtY.Visible = false;
                _lblOzet.Text = "💡 Batarya tapası seçili evyeye göre konumlandırılacak";
            }
            else if (secilen == EvyeTipi.Radiuslu)
            {
                txtEn.Enabled = true;
                txtBoy.Enabled = true;
                txtBoy.BackColor = InputRenk;
                txtRadius.Enabled = true;
                txtRadius.BackColor = InputRenk;
                lblRadius.Visible = true;
                txtRadius.Visible = true;
                if (txtRadius.Text == "0") txtRadius.Text = "10";
                pnlCokertmeGroup.Visible = true;

                // Standart konumlandırmayı göster
                pnlStandartKonum.Visible = true;
                pnlBataryaKonumGroup.Visible = false;
                lblX.Visible = true;
                txtX.Visible = true;
                lblY.Visible = true;
                txtY.Visible = true;
            }
            else
            {
                txtEn.Enabled = true;
                txtBoy.Enabled = true;
                txtBoy.BackColor = InputRenk;
                txtRadius.Text = "0";
                txtRadius.Enabled = false;
                txtRadius.BackColor = Color.FromArgb(38, 40, 44);
                lblRadius.Visible = false;
                txtRadius.Visible = false;
                pnlCokertmeGroup.Visible = false;

                // Standart konumlandırmayı göster
                pnlStandartKonum.Visible = true;
                pnlBataryaKonumGroup.Visible = false;
                lblX.Visible = true;
                txtX.Visible = true;
                lblY.Visible = true;
                txtY.Visible = true;
            }

            OnizlemeGuncelle();
        }

        // ═══════════════════════════════════════
        // KAYDET
        // ═══════════════════════════════════════
        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                YeniEvye = new EvyeBilgisi();
                YeniEvye.Tip = (EvyeTipi)cmbTip.SelectedItem;

                YeniEvye.En = ParseDouble(txtEn.Text, "En");
                YeniEvye.Boy = ParseDouble(string.IsNullOrWhiteSpace(txtBoy.Text) ? "0" : txtBoy.Text, "Boy");

                if (YeniEvye.Tip == EvyeTipi.BataryaTapasi)
                {
                    YeniEvye.Boy = YeniEvye.En;

                    // Bağlı evye kontrolü
                    int gercekIdx = BagliEvyeGercekIndex();
                    if (gercekIdx < 0 || _mevcutEvyeler == null || gercekIdx >= _mevcutEvyeler.Count)
                    {
                        MessageBox.Show("Lütfen batarya tapası için bir bağlı evye seçiniz.", "Bağlı Evye Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var bagliEvye = _mevcutEvyeler[gercekIdx];
                    double evyeAbsX = bagliEvye.BaslangicX + _testerePayi;
                    double evyeAbsY = bagliEvye.BaslangicY + _testerePayi;
                    double tapaCapi = YeniEvye.En;
                    double tapaYaricap = tapaCapi / 2.0;

                    // X hesapla
                    double bataryaMerkezX;
                    double xOfset = 0;
                    if (_bataryaXModu != BataryaXKonum.EvyeMerkezi)
                        xOfset = ParseDouble(txtBataryaXOfset.Text, "X Mesafe");

                    switch (_bataryaXModu)
                    {
                        case BataryaXKonum.EvyeSolundan:
                            bataryaMerkezX = evyeAbsX + xOfset;
                            break;
                        case BataryaXKonum.EvyeSagindan:
                            bataryaMerkezX = evyeAbsX + bagliEvye.En - xOfset;
                            break;
                        case BataryaXKonum.EvyeMerkezi:
                        default:
                            bataryaMerkezX = evyeAbsX + bagliEvye.En / 2.0;
                            break;
                    }

                    // Y hesapla (evyenin üst kenarından mesafe)
                    double yMesafe = ParseDouble(txtBataryaYMesafe.Text, "Y Mesafe");
                    double bataryaMerkezY = evyeAbsY - yMesafe;

                    // BaslangicX/Y = merkez - yarıçap - testerePayı 
                    YeniEvye.BaslangicX = bataryaMerkezX - tapaYaricap - _testerePayi;
                    YeniEvye.BaslangicY = bataryaMerkezY - tapaYaricap - _testerePayi;

                    // Batarya özel bilgileri kaydet
                    YeniEvye.BagliEvyeIndex = gercekIdx;
                    YeniEvye.BataryaXModu = _bataryaXModu;
                    YeniEvye.BataryaEvyedenX = xOfset;
                    YeniEvye.BataryaEvyedenY = yMesafe;
                }
                else
                {
                    double userX = ParseDouble(txtX.Text, "X Mesafe");
                    double userY = ParseDouble(txtY.Text, "Y Mesafe");

                    // Hizalama dönüşümü uygula
                    HesaplaBaslangicKonumu(userX, userY, YeniEvye.En, YeniEvye.Boy,
                        out double baslangicX, out double baslangicY);

                    YeniEvye.BaslangicX = baslangicX;
                    YeniEvye.BaslangicY = baslangicY;
                }

                if (YeniEvye.Tip == EvyeTipi.Radiuslu)
                    YeniEvye.KoseRadiusu = ParseDouble(txtRadius.Text, "Radius");
                else
                    YeniEvye.KoseRadiusu = 0;

                // Çökertme Değerleri
                if (pnlCokertmeGroup.Visible)
                {
                    double.TryParse(txtCokertmeGen.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double gen);
                    double.TryParse(txtCokertmeDer.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double der);
                    YeniEvye.CokertmeGenisligi = gen;
                    YeniEvye.CokertmeDerinligi = der;
                }

                YeniEvye.FrezeCapi = _genelAyarlar.Freze.Cap;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ═══════════════════════════════════════
        // YARDIMCI
        // ═══════════════════════════════════════
        private double ParseDouble(string text, string name)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new Exception($"{name} alanı boş olamaz.");
            if (!double.TryParse(text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double val))
                throw new Exception($"{name} alanına geçerli bir sayı giriniz.");
            return val;
        }

        private GraphicsPath RoundedRect(int x, int y, int w, int h, int r)
        {
            int d = r * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(x, y, d, d, 180, 90);
            path.AddArc(x + w - d, y, d, d, 270, 90);
            path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            path.AddArc(x, y + h - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void AddSectionLabel(string text, int x, int y)
        {
            this.Controls.Add(new Label
            {
                Text = text,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(x, y)
            });
            this.Controls.Add(new Panel
            {
                BackColor = Color.FromArgb(60, 63, 65),
                Location = new Point(x, y + 20),
                Size = new Size(420, 1)
            });
        }

        private void AddSectionLabelInPanel(string text, int x, int y, Panel parent)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(x, y)
            });
            parent.Controls.Add(new Panel
            {
                BackColor = Color.FromArgb(60, 63, 65),
                Location = new Point(x, y + 20),
                Size = new Size(420, 1)
            });
        }

        private Label AddLabel(string text, int x, int y, Font font, Color? color = null)
        {
            var lbl = new Label
            {
                Text = text,
                ForeColor = color ?? Color.White,
                Font = font,
                AutoSize = true,
                Location = new Point(x, y + 3)
            };
            this.Controls.Add(lbl);
            return lbl;
        }

        private TextBox AddTextBox(string defaultValue, int x, int y, int w, Font font, Color? foreColor = null)
        {
            var txt = new TextBox
            {
                Text = defaultValue,
                Location = new Point(x, y),
                Width = w,
                Font = font,
                BackColor = InputRenk,
                ForeColor = foreColor ?? Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txt);
            return txt;
        }

        private Label AddLabelInPanel(string text, int x, int y, Font font, Panel parent, Color? color = null)
        {
            var lbl = new Label
            {
                Text = text,
                ForeColor = color ?? Color.White,
                Font = font,
                AutoSize = true,
                Location = new Point(x, y + 3)
            };
            parent.Controls.Add(lbl);
            return lbl;
        }

        private TextBox AddTextBoxInPanel(string defaultValue, int x, int y, int w, Font font, Panel parent)
        {
            var txt = new TextBox
            {
                Text = defaultValue,
                Location = new Point(x, y),
                Width = w,
                Font = font,
                BackColor = InputRenk,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(txt);
            return txt;
        }
    }
}