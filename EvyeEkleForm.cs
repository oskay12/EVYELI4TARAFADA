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

        // Dinamik yerleşim referansları (YerlesimGuncelle tarafından konumlandırılır)
        private Label _lblMesafeBaslik;
        private Panel _pnlMesafeCizgi;
        private Label _lblTasBilgi;

        private Button btnKaydet, btnIptal;

        // ═══════════════════════════════════════
        // BATARYA TAPASI ÖZE PANELİ
        // ═══════════════════════════════════════
        private Panel pnlBataryaKonumGroup;
        private ComboBox cmbBagliEvye;
        private Button btnXMerkez, btnXSoldan, btnXSagdan;
        private Button btnBagimsiz, btnBagli; // Bağımsız/Bağlı toggle
        private TextBox txtBataryaXOfset, txtBataryaYMesafe;
        private Label lblBataryaXOfset;
        private Label lblBagliEvye, lblXKonumBaslik, lblYMesafe, lblYAciklama;
        private BataryaXKonum _bataryaXModu = BataryaXKonum.EvyeMerkezi;
        private bool _bataryaBagimsiz = false; // true = bağımsız, false = evyeye bağlı

        // ═══════════════════════════════════════
        // DAİRESEL EVYE PANELİ
        // ═══════════════════════════════════════
        private Panel pnlDaireselKesimYontemi;
        private Button btnTestere, btnFreze;
        private TextBox txtAdimSayisi;
        private Label lblAdimSayisi, lblKesimYontemi;
        private DaireselKesimYontemi _daireKesimYontemi = DaireselKesimYontemi.Freze;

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
            this.Text = Dil.Al("edit_sink");
            btnKaydet.Text = Dil.Al("update_sink");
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
                // Bağımsız modu kontrol et
                _bataryaBagimsiz = _mevcutEvye.BataryaXModu == BataryaXKonum.Bagimsiz;

                if (_bataryaBagimsiz)
                {
                    // Bağımsız mod: standart konumlandırma kullan
                    _olcuNoktasi = OlcuNoktasi.Kenar;
                    _yatayYon = YatayYon.Soldan;
                    _dikeyYon = DikeyYon.Arkadan;
                    ToggleGuncelle();
                    txtX.Text = _mevcutEvye.BagimsizX.ToString("0.##");
                    txtY.Text = _mevcutEvye.BagimsizY.ToString("0.##");
                }
                else
                {
                    // Bağlı mod: mevcut mantık
                    if (_mevcutEvye.BagliEvyeIndex >= 0 && _mevcutEvye.BagliEvyeIndex < cmbBagliEvye.Items.Count)
                        cmbBagliEvye.SelectedIndex = _mevcutEvye.BagliEvyeIndex;

                    _bataryaXModu = _mevcutEvye.BataryaXModu;
                    txtBataryaXOfset.Text = _mevcutEvye.BataryaEvyedenX.ToString("0.##");
                    txtBataryaYMesafe.Text = _mevcutEvye.BataryaEvyedenY.ToString("0.##");
                }
                BataryaModuGuncelle();
                BataryaXToggleGuncelle();
            }
            else if (_mevcutEvye.Tip == EvyeTipi.DaireselEvye)
            {
                // Dairesel evye verilerini yükle
                _daireKesimYontemi = _mevcutEvye.DaireKesimYontemi;
                if (txtAdimSayisi != null)
                    txtAdimSayisi.Text = _mevcutEvye.DaireAdimSayisi.ToString();

                _olcuNoktasi = OlcuNoktasi.Kenar;
                _yatayYon = YatayYon.Soldan;
                _dikeyYon = DikeyYon.Arkadan;
                ToggleGuncelle();
                DaireKesimYontemiGuncelle();

                txtX.Text = (_mevcutEvye.BaslangicX + _testerePayi).ToString("0.##");
                txtY.Text = (_mevcutEvye.BaslangicY + _testerePayi).ToString("0.##");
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
            this.Text = Dil.Al("new_sink_params");
            this.Size = new Size(960, 820);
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
            int solPanelGenislik = 500;

            // ═══════════════════════════════════════
            // BÖLÜM 1: EVYE TİPİ
            // ═══════════════════════════════════════
            AddSectionLabel(Dil.Al("sink_type"), px, py); py += 30;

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
            tipler.Add(EvyeTipi.DaireselEvye);

            this.Controls.Add(cmbTip);
            cmbTip.DataSource = tipler;
            if (cmbTip.Items.Count > 0) cmbTip.SelectedIndex = 0;
            cmbTip.SelectedIndexChanged += CmbTip_SelectedIndexChanged;
            py += 34;

            // ═══════════════════════════════════════
            // BÖLÜM 2: BOYUTLAR
            // ═══════════════════════════════════════
            AddSectionLabel(Dil.Al("dimensions"), px, py); py += 30;

            AddLabel(Dil.Al("col_width") + ":", px, py, fNormal, CyanRenk);
            txtEn = AddTextBox("", px + 100, py, 100, fNormal, CyanRenk);
            txtEn.TextChanged += (s, e) => OnizlemeGuncelle();

            AddLabel(Dil.Al("col_length") + ":", px + 220, py, fNormal, CyanRenk);
            txtBoy = AddTextBox("", px + 320, py, 100, fNormal, CyanRenk);
            txtBoy.TextChanged += (s, e) => OnizlemeGuncelle();
            py += 32;

            lblRadius = AddLabel(Dil.Al("col_radius") + ":", px, py, fNormal, OrangeRenk);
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
            AddSectionLabelInPanel(Dil.Al("positioning"), px, spY, pnlStandartKonum); spY += 30;

            // --- ÖLÇÜ NOKTASI ---
            AddLabelInPanel(Dil.Al("measure_point"), px, spY, fBold, pnlStandartKonum);
            spY += 24;

            btnKenar = MakeToggleInPanel(Dil.Al("sink_edge"), px, spY, 200, 36, true, pnlStandartKonum);
            btnKenar.Click += (s, e) => { _olcuNoktasi = OlcuNoktasi.Kenar; ToggleGuncelle(); };

            btnMerkez = MakeToggleInPanel(Dil.Al("sink_center"), px + 210, spY, 200, 36, false, pnlStandartKonum);
            btnMerkez.Click += (s, e) => { _olcuNoktasi = OlcuNoktasi.Merkez; ToggleGuncelle(); };
            spY += 44;

            // --- X YÖNÜ ---
            AddLabelInPanel(Dil.Al("x_direction"), px, spY, fBold, pnlStandartKonum);
            spY += 24;

            btnSoldan = MakeToggleInPanel(Dil.Al("from_left"), px, spY, 200, 36, true, pnlStandartKonum);
            btnSoldan.Click += (s, e) => { _yatayYon = YatayYon.Soldan; ToggleGuncelle(); };

            btnSagdan = MakeToggleInPanel(Dil.Al("from_right"), px + 210, spY, 200, 36, false, pnlStandartKonum);
            btnSagdan.Click += (s, e) => { _yatayYon = YatayYon.Sagdan; ToggleGuncelle(); };
            spY += 44;

            // --- Y YÖNÜ ---
            AddLabelInPanel(Dil.Al("y_direction"), px, spY, fBold, pnlStandartKonum);
            spY += 24;

            btnArkadan = MakeToggleInPanel(Dil.Al("from_back"), px, spY, 200, 36, true, pnlStandartKonum);
            btnArkadan.Click += (s, e) => { _dikeyYon = DikeyYon.Arkadan; ToggleGuncelle(); };

            btnOnden = MakeToggleInPanel(Dil.Al("from_front"), px + 210, spY, 200, 36, false, pnlStandartKonum);
            btnOnden.Click += (s, e) => { _dikeyYon = DikeyYon.Onden; ToggleGuncelle(); };
            spY += 48;

            // ═══════════════════════════════════════
            // BÖLÜM 3B: BATARYA TAPASI KONUM PANELİ
            // ═══════════════════════════════════════
            pnlBataryaKonumGroup = new Panel
            {
                Location = new Point(0, py),
                Size = new Size(solPanelGenislik + 40, 320),
                BackColor = Color.Transparent,
                Visible = false
            };
            this.Controls.Add(pnlBataryaKonumGroup);

            int bpY = 0;
            AddSectionLabelInPanel(Dil.Al("faucet_position"), px, bpY, pnlBataryaKonumGroup); bpY += 30;

            // === BAĞIMSIZ / BAĞLI TOGGLE ===
            btnBagimsiz = MakeToggleInPanel(Dil.Al("independent"), px, bpY, 200, 36, false, pnlBataryaKonumGroup);
            btnBagimsiz.Click += (s, e) => { _bataryaBagimsiz = true; BataryaModuGuncelle(); };

            btnBagli = MakeToggleInPanel(Dil.Al("linked_to_sink"), px + 210, bpY, 200, 36, true, pnlBataryaKonumGroup);
            btnBagli.Click += (s, e) => { _bataryaBagimsiz = false; BataryaModuGuncelle(); };
            bpY += 44;

            // Bağlı evye seçimi
            lblBagliEvye = AddLabelInPanel(Dil.Al("linked_sink"), px, bpY, fBold, pnlBataryaKonumGroup, Color.FromArgb(0, 200, 255));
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
            lblXKonumBaslik = AddLabelInPanel(Dil.Al("x_position"), px, bpY, fBold, pnlBataryaKonumGroup, Color.White);
            bpY += 24;

            btnXMerkez = MakeToggleInPanel(Dil.Al("at_center"), px, bpY, 130, 34, true, pnlBataryaKonumGroup);
            btnXMerkez.Click += (s, e) => { _bataryaXModu = BataryaXKonum.EvyeMerkezi; BataryaXToggleGuncelle(); };

            btnXSoldan = MakeToggleInPanel(Dil.Al("from_left"), px + 138, bpY, 120, 34, false, pnlBataryaKonumGroup);
            btnXSoldan.Click += (s, e) => { _bataryaXModu = BataryaXKonum.EvyeSolundan; BataryaXToggleGuncelle(); };

            btnXSagdan = MakeToggleInPanel(Dil.Al("from_right"), px + 266, bpY, 120, 34, false, pnlBataryaKonumGroup);
            btnXSagdan.Click += (s, e) => { _bataryaXModu = BataryaXKonum.EvyeSagindan; BataryaXToggleGuncelle(); };
            bpY += 42;

            // X Ofset mesafesi (Merkezde ise gizli)
            lblBataryaXOfset = AddLabelInPanel(Dil.Al("x_distance_label"), px, bpY, fNormal, pnlBataryaKonumGroup, GoldRenk);
            txtBataryaXOfset = AddTextBoxInPanel("0", px + 110, bpY - 3, 100, fNormal, pnlBataryaKonumGroup);
            txtBataryaXOfset.TextChanged += (s, e) => OnizlemeGuncelle();
            bpY += 34;

            // Y Mesafe (evye arka kenarından)
            lblYMesafe = AddLabelInPanel(Dil.Al("y_distance_label"), px, bpY, fNormal, pnlBataryaKonumGroup, GoldRenk);
            lblYAciklama = AddLabelInPanel(Dil.Al("from_top_edge"), px + 230, bpY, fSmall, pnlBataryaKonumGroup, Color.FromArgb(120, 125, 135));
            txtBataryaYMesafe = AddTextBoxInPanel("50", px + 110, bpY - 3, 100, fNormal, pnlBataryaKonumGroup);
            txtBataryaYMesafe.TextChanged += (s, e) => OnizlemeGuncelle();

            py += 260;

            // ═══════════════════════════════════════
            // BÖLÜM 3C: DAİRESEL EVYE KESİM YÖNTEMİ PANELİ
            // ═══════════════════════════════════════
            pnlDaireselKesimYontemi = new Panel
            {
                Size = new Size(420, 120),
                BackColor = Color.Transparent,
                Visible = false
            };
            this.Controls.Add(pnlDaireselKesimYontemi);

            int dkY = 0;
            lblKesimYontemi = new Label
            {
                Text = Dil.Al("cutting_method"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, dkY)
            };
            pnlDaireselKesimYontemi.Controls.Add(lblKesimYontemi);
            dkY += 24;

            btnTestere = MakeToggleInPanel(Dil.Al("saw_cutting"), 0, dkY, 200, 36, false, pnlDaireselKesimYontemi);
            btnTestere.Click += (s, e) => { _daireKesimYontemi = DaireselKesimYontemi.Testere; DaireKesimYontemiGuncelle(); };

            btnFreze = MakeToggleInPanel(Dil.Al("mill_cutting"), 210, dkY, 200, 36, true, pnlDaireselKesimYontemi);
            btnFreze.Click += (s, e) => { _daireKesimYontemi = DaireselKesimYontemi.Freze; DaireKesimYontemiGuncelle(); };
            dkY += 44;

            lblAdimSayisi = new Label
            {
                Text = Dil.Al("step_count") + ":",
                ForeColor = GoldRenk,
                Font = fNormal,
                AutoSize = true,
                Location = new Point(0, dkY + 3),
                Visible = false
            };
            pnlDaireselKesimYontemi.Controls.Add(lblAdimSayisi);

            txtAdimSayisi = new TextBox
            {
                Text = "5",
                Location = new Point(110, dkY),
                Width = 80,
                Font = fNormal,
                BackColor = InputRenk,
                ForeColor = GoldRenk,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };
            pnlDaireselKesimYontemi.Controls.Add(txtAdimSayisi);

            // ═══════════════════════════════════════
            // BÖLÜM 4: MESAFELER (Normal evye)
            // ═══════════════════════════════════════
            _lblMesafeBaslik = new Label
            {
                Text = Dil.Al("distances"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(px, py)
            };
            this.Controls.Add(_lblMesafeBaslik);
            _pnlMesafeCizgi = new Panel
            {
                BackColor = Color.FromArgb(60, 63, 65),
                Location = new Point(px, py + 20),
                Size = new Size(420, 1)
            };
            this.Controls.Add(_pnlMesafeCizgi);
            py += 30;

            lblX = AddLabel(Dil.Al("x_from_left_edge"), px, py, fNormal, GoldRenk);
            txtX = AddTextBox("0", px + 160, py, 100, fNormal, GoldRenk);
            txtX.TextChanged += (s, e) => OnizlemeGuncelle();

            // Taş bilgisi
            _lblTasBilgi = AddLabel($"Taş: {_tasEn:0}x{_tasBoy:0}", px + 280, py, fSmall, Color.FromArgb(110, 115, 125));
            py += 32;

            lblY = AddLabel(Dil.Al("y_from_back_edge"), px, py, fNormal, GoldRenk);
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
            // BÖLÜM 4B: DAİRESEL EVYE KESİM YÖNTEMİ (Mesafelerin altında)
            // ═══════════════════════════════════════
            int dairePanelY = py; // Mesafelerden sonra konumlanacak
            pnlDaireselKesimYontemi.Location = new Point(px, dairePanelY);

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
                Text = Dil.Al("recess_settings"),
                ForeColor = Color.FromArgb(150, 100, 200),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 0)
            };
            pnlCokertmeGroup.Controls.Add(lblCokertmeBaslik);

            lblCokertmeGen = AddLabelInPanel(Dil.Al("recess_width"), 0, 26, fNormal, pnlCokertmeGroup);
            txtCokertmeGen = AddTextBoxInPanel("", 100, 23, 100, fNormal, pnlCokertmeGroup);
            txtCokertmeGen.TextChanged += (s, e) => OnizlemeGuncelle();

            lblCokertmeDer = AddLabelInPanel(Dil.Al("recess_depth"), 220, 26, fNormal, pnlCokertmeGroup);
            txtCokertmeDer = AddTextBoxInPanel("", 320, 23, 100, fNormal, pnlCokertmeGroup);
            txtCokertmeDer.TextChanged += (s, e) => OnizlemeGuncelle();

            lblCokertmeBilgi = new Label
            {
                Text = Dil.Al("recess_info"),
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
                Text = Dil.Al("add_sink"),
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
                Text = Dil.Al("cancel"),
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

            // Form tam yüklenince yerleşimi garanti et
            this.Load += (s, e) => UpdateUIState();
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
                if (_bataryaBagimsiz)
                    CizBagimsizBataryaOnizleme(g, panelW, panelH);
                else
                    CizBataryaOnizlemeYakin(g, panelW, panelH);
            }
            else if (secilen == EvyeTipi.DaireselEvye)
            {
                CizDaireselOnizleme(g, panelW, panelH);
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
                g.DrawString(Dil.Al("live_preview"), font, brush, 8, 8);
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
                g.DrawString(Dil.Al("back_label"), font, brush, tasX + tasW / 2 - 15, tasY - 28);
                g.DrawString(Dil.Al("front_label"), font, brush, tasX + tasW / 2 - 10, tasY + tasH + 4);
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

                    if (ev.Tip == EvyeTipi.DaireselEvye)
                    {
                        // Dairesel evye → daire olarak çiz
                        int cx = ex + ew / 2;
                        int cy = ey + eh / 2;
                        using (var fill = new SolidBrush(Color.FromArgb(50, 255, 165, 0)))
                        using (var border = new Pen(Color.FromArgb(120, 255, 165, 0), 1.5f))
                        {
                            g.FillEllipse(fill, cx - ew / 2, cy - eh / 2, ew, eh);
                            g.DrawEllipse(border, cx - ew / 2, cy - eh / 2, ew, eh);
                        }
                    }
                    else
                    {
                        using (var fill = new SolidBrush(Color.FromArgb(50, 255, 165, 0)))
                        using (var border = new Pen(Color.FromArgb(120, 255, 165, 0), 1.5f))
                        {
                            g.FillRectangle(fill, ex, ey, ew, eh);
                            g.DrawRectangle(border, ex, ey, ew, eh);
                        }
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
                    string text = Dil.Al("new_sink_label");
                    SizeF ts = g.MeasureString(text, font);
                    g.DrawString(text, font, brush, ex + ew / 2 - ts.Width / 2, ey + eh / 2 - ts.Height / 2);
                }
            }
        }

        /// <summary>
        /// Dairesel evye modunda: taş üzerinde daire olarak çizim
        /// </summary>
        private void CizDaireselOnizleme(Graphics g, int panelW, int panelH)
        {
            // Başlık
            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(160, 165, 175)))
            {
                g.DrawString(Dil.Al("live_preview"), font, brush, 8, 8);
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

                    if (ev.Tip == EvyeTipi.DaireselEvye)
                    {
                        int cx = ex + ew / 2;
                        int cy = ey + eh / 2;
                        using (var fill = new SolidBrush(Color.FromArgb(50, 255, 165, 0)))
                        using (var border = new Pen(Color.FromArgb(120, 255, 165, 0), 1.5f))
                        {
                            g.FillEllipse(fill, cx - ew / 2, cy - eh / 2, ew, eh);
                            g.DrawEllipse(border, cx - ew / 2, cy - eh / 2, ew, eh);
                        }
                        if (ev.CokertmeGenisligi > 0)
                        {
                            int cw = (int)(ev.CokertmeGenisligi * olcek);
                            using (var pen = new Pen(Color.FromArgb(180, 100, 200), 1.2f) { DashStyle = DashStyle.Dash })
                            {
                                g.DrawEllipse(pen, cx - ew / 2 - cw, cy - eh / 2 - cw, ew + cw * 2, eh + cw * 2);
                            }
                        }
                    }
                    else
                    {
                        using (var fill = new SolidBrush(Color.FromArgb(50, 255, 165, 0)))
                        using (var border = new Pen(Color.FromArgb(120, 255, 165, 0), 1.5f))
                        {
                            g.FillRectangle(fill, ex, ey, ew, eh);
                            g.DrawRectangle(border, ex, ey, ew, eh);
                        }
                    }
                }
            }

            // Yeni dairesel evye önizleme
            double.TryParse(txtEn.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double evyeCap);
            double.TryParse(txtX.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double userX);
            double.TryParse(txtY.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double userY);

            if (evyeCap > 0)
            {
                HesaplaBaslangicKonumu(userX, userY, evyeCap, evyeCap, out double bX, out double bY);
                int cx = tasX + (int)((bX + _testerePayi + evyeCap / 2.0) * olcek);
                int cy = tasY + (int)((bY + _testerePayi + evyeCap / 2.0) * olcek);
                int capPx = (int)(evyeCap * olcek);

                using (var fill = new SolidBrush(Color.FromArgb(60, 0, 255, 100)))
                using (var border = new Pen(Color.FromArgb(0, 255, 100), 2) { DashStyle = DashStyle.Dash })
                {
                    g.FillEllipse(fill, cx - capPx / 2, cy - capPx / 2, capPx, capPx);
                    g.DrawEllipse(border, cx - capPx / 2, cy - capPx / 2, capPx, capPx);
                }

                double.TryParse(txtCokertmeGen.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double cokGen);
                if (cokGen > 0)
                {
                    int cokCapPx = (int)((evyeCap + cokGen * 2.0) * olcek);
                    using (var cokBorder = new Pen(Color.FromArgb(180, 100, 200), 1.5f) { DashStyle = DashStyle.Dash })
                    {
                        g.DrawEllipse(cokBorder, cx - cokCapPx / 2, cy - cokCapPx / 2, cokCapPx, cokCapPx);
                    }
                }

                // Merkez çizgisi
                using (var pen = new Pen(Color.FromArgb(0, 255, 100), 1.5f))
                {
                    g.DrawLine(pen, cx - 8, cy, cx + 8, cy);
                    g.DrawLine(pen, cx, cy - 8, cx, cy + 8);
                }

                using (var font = new Font("Segoe UI", 8F, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.FromArgb(0, 255, 100)))
                {
                    string yontemStr = _daireKesimYontemi == DaireselKesimYontemi.Freze ? "F" : "T";
                    string text = $"{yontemStr} ⌀{evyeCap:0}";
                    SizeF ts = g.MeasureString(text, font);
                    g.DrawString(text, font, brush, cx - ts.Width / 2, cy + capPx / 2 + 4);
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
                g.DrawString(Dil.Al("faucet_preview"), font, brush, 8, 8);
            }

            double.TryParse(txtEn.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double tapaCapi);

            // Bağlı evye kontrolü
            int bagliIdx = BagliEvyeGercekIndex();
            if (bagliIdx < 0 || _mevcutEvyeler == null || bagliIdx >= _mevcutEvyeler.Count)
            {
                using (var font = new Font("Segoe UI", 10F, FontStyle.Italic))
                using (var brush = new SolidBrush(Color.FromArgb(200, 200, 50)))
                {
                    g.DrawString(Dil.Al("add_sink_first"), font, brush, 20, panelH / 2 - 30);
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
                g.DrawString(Dil.Al("table_top_edge"), font, brush, SX(alanSolX + alanW / 2) - 80, tezgahUstPx - 18);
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
                    xYon = Dil.Al("left_short");
                }
                else
                {
                    xRefPx = SX(evyeAbsX + evyeEn);
                    xYon = Dil.Al("right_short");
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
                    g.DrawString(Dil.Al("sink_center_label"), font, brush, bcx - 30, evyeUstPx + evyeGorunurBoyPx + 2);
                }
            }

            // Bilgi metni (alt)
            using (var font = new Font("Segoe UI", 7.5F))
            using (var brush = new SolidBrush(Color.FromArgb(100, 110, 120)))
            {
                string bilgi = Dil.Al("measure_to_center");
                g.DrawString(bilgi, font, brush, 8, panelH - 22);
            }
        }

        /// <summary>
        /// Bağımsız batarya tapası modunda: Tam taş görünümü + delik pozisyonu.
        /// Normal evye önizlemesiyle aynı mantık ama dairesel delik çizer.
        /// </summary>
        private void CizBagimsizBataryaOnizleme(Graphics g, int panelW, int panelH)
        {
            // Başlık
            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(160, 165, 175)))
            {
                g.DrawString(Dil.Al("hole_preview"), font, brush, 8, 8);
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

            // Taş dolgusu
            using (var fill = new SolidBrush(Color.FromArgb(50, 180, 160, 140)))
            using (var border = new Pen(Color.FromArgb(120, 100, 80), 2))
            {
                g.FillRectangle(fill, tasX, tasY, tasW, tasH);
                g.DrawRectangle(border, tasX, tasY, tasW, tasH);
            }

            // Taş boyut etiketleri
            using (var font = new Font("Segoe UI", 8F))
            using (var brush = new SolidBrush(Color.FromArgb(180, 185, 195)))
            {
                string enStr = $"{_tasEn:0} mm";
                SizeF es = g.MeasureString(enStr, font);
                g.DrawString(enStr, font, brush, tasX + tasW / 2 - es.Width / 2, tasY - es.Height - 2);

                string boyStr = $"{_tasBoy:0} mm";
                SizeF bs = g.MeasureString(boyStr, font);
                g.DrawString(boyStr, font, brush, tasX + tasW + 4, tasY + tasH / 2 - bs.Height / 2);
            }

            // Mevcut evyeler (yarı saydam)
            if (_mevcutEvyeler != null)
            {
                foreach (var ev in _mevcutEvyeler)
                {
                    if (ev.Tip == EvyeTipi.BataryaTapasi) continue;
                    int ex = tasX + (int)((ev.BaslangicX + _testerePayi) * olcek);
                    int ey = tasY + (int)((ev.BaslangicY + _testerePayi) * olcek);
                    int ew = (int)(ev.En * olcek);
                    int eh = (int)(ev.Boy * olcek);

                    using (var fill = new SolidBrush(Color.FromArgb(50, 255, 165, 0)))
                    using (var border2 = new Pen(Color.FromArgb(120, 255, 165, 0), 1.5f))
                    {
                        g.FillRectangle(fill, ex, ey, ew, eh);
                        g.DrawRectangle(border2, ex, ey, ew, eh);
                    }
                }
            }

            // Yeni delik önizlemesi
            double.TryParse(txtEn.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double tapaCapi);
            double.TryParse(txtX.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double userX);
            double.TryParse(txtY.Text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double userY);

            if (tapaCapi > 0)
            {
                HesaplaBaslangicKonumu(userX, userY, tapaCapi, tapaCapi, out double bX, out double bY);
                int cx = tasX + (int)((bX + _testerePayi + tapaCapi / 2.0) * olcek);
                int cy = tasY + (int)((bY + _testerePayi + tapaCapi / 2.0) * olcek);
                int capPx = Math.Max((int)(tapaCapi * olcek), 8);

                // Delik dolgusu
                using (var fill = new SolidBrush(Color.FromArgb(80, 0, 200, 255)))
                using (var border2 = new Pen(Color.FromArgb(0, 200, 255), 3f))
                {
                    g.FillEllipse(fill, cx - capPx / 2, cy - capPx / 2, capPx, capPx);
                    g.DrawEllipse(border2, cx - capPx / 2, cy - capPx / 2, capPx, capPx);
                }

                // Merkez artı işareti
                using (var pen = new Pen(Color.FromArgb(220, 0, 200, 255), 2f))
                {
                    int hacBoy = Math.Max(capPx / 3, 6);
                    g.DrawLine(pen, cx - hacBoy, cy, cx + hacBoy, cy);
                    g.DrawLine(pen, cx, cy - hacBoy, cx, cy + hacBoy);
                }

                // Etiket
                using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.FromArgb(0, 220, 255)))
                {
                    string text = $"⌀{tapaCapi:0} mm";
                    SizeF ts = g.MeasureString(text, font);
                    g.DrawString(text, font, brush, cx - ts.Width / 2, cy + capPx / 2 + 6);
                }
            }

            // Bağımsız mod bilgisi
            using (var font = new Font("Segoe UI", 7.5F))
            using (var brush = new SolidBrush(Color.FromArgb(100, 200, 100)))
            {
                g.DrawString(Dil.Al("independent_mode_info"), font, brush, 8, panelH - 22);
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
            string xYon = _yatayYon == YatayYon.Soldan ? Dil.Al("left_short") : Dil.Al("right_short");
            string yYon = _dikeyYon == DikeyYon.Arkadan ? Dil.Al("back_short") : Dil.Al("front_short");
            string nokta = _olcuNoktasi == OlcuNoktasi.Kenar ? Dil.Al("sink_edge") : Dil.Al("sink_center");

            lblX.Text = $"X: {xYon} {nokta}:";
            lblY.Text = $"Y: {yYon} {nokta}:";

            _lblOzet.Text = $"💡 {xYon} & {yYon} → {nokta}";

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
                lblBataryaXOfset.Text = Dil.Al("from_left_x");
            else if (_bataryaXModu == BataryaXKonum.EvyeSagindan)
                lblBataryaXOfset.Text = Dil.Al("from_right_x");

            OnizlemeGuncelle();
        }

        /// <summary>
        /// Bağımsız/Bağlı mod toggle güncellemesi.
        /// Bağımsız modda: evye seçimi ve X konum kontrolleri gizlenir, standart konum paneli gösterilir.
        /// Bağlı modda: evye seçimi ve X konum kontrolleri gösterilir, standart konum paneli gizlenir.
        /// </summary>
        private void BataryaModuGuncelle()
        {
            // Toggle butonları güncelle
            SetToggleState(btnBagimsiz, _bataryaBagimsiz, Color.FromArgb(40, 167, 69));
            SetToggleState(btnBagli, !_bataryaBagimsiz, AktifKenar);

            // Bağlı evye kontrolleri
            bool bagliGorunur = !_bataryaBagimsiz;
            lblBagliEvye.Visible = bagliGorunur;
            cmbBagliEvye.Visible = bagliGorunur;
            lblXKonumBaslik.Visible = bagliGorunur;
            btnXMerkez.Visible = bagliGorunur;
            btnXSoldan.Visible = bagliGorunur;
            btnXSagdan.Visible = bagliGorunur;
            lblBataryaXOfset.Visible = bagliGorunur && _bataryaXModu != BataryaXKonum.EvyeMerkezi;
            txtBataryaXOfset.Visible = bagliGorunur && _bataryaXModu != BataryaXKonum.EvyeMerkezi;
            lblYMesafe.Visible = bagliGorunur;
            lblYAciklama.Visible = bagliGorunur;
            txtBataryaYMesafe.Visible = bagliGorunur;

            // Standart konumlandırma paneli ve mesafe alanları
            pnlStandartKonum.Visible = _bataryaBagimsiz;
            lblX.Visible = _bataryaBagimsiz;
            txtX.Visible = _bataryaBagimsiz;
            lblY.Visible = _bataryaBagimsiz;
            txtY.Visible = _bataryaBagimsiz;

            // Özet bilgisi
            if (_bataryaBagimsiz)
                _lblOzet.Text = Dil.Al("independent_mode_info");
            else
                _lblOzet.Text = Dil.Al("faucet_info");

            OnizlemeGuncelle();
            YerlesimGuncelle();
        }

        private void BagliEvyeListesiDoldur()
        {
            cmbBagliEvye.Items.Clear();
            if (_mevcutEvyeler == null || _mevcutEvyeler.Count == 0)
            {
                cmbBagliEvye.Items.Add(Dil.Al("no_sink_available"));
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

            // Daire paneli varsayılan gizle
            if (pnlDaireselKesimYontemi != null) pnlDaireselKesimYontemi.Visible = false;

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

                // Batarya panelini göster
                pnlBataryaKonumGroup.Visible = true;
                BagliEvyeListesiDoldur();
                BataryaModuGuncelle();
            }
            else if (secilen == EvyeTipi.DaireselEvye)
            {
                // Dairesel evye: Çap girişi, Boy otomatik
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
                pnlCokertmeGroup.Visible = true;

                // Standart konumlandırmayı göster (Soldan/Sağdan/Kenar/Merkez)
                pnlStandartKonum.Visible = true;
                pnlBataryaKonumGroup.Visible = false;
                lblX.Visible = true;
                txtX.Visible = true;
                lblY.Visible = true;
                txtY.Visible = true;

                // Daire kesim yöntemi panelini göster
                pnlDaireselKesimYontemi.Visible = true;
                DaireKesimYontemiGuncelle();

                _lblOzet.Text = Dil.Al("step_info");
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
            YerlesimGuncelle();
        }

        /// <summary>
        /// Tüm dinamik bölümlerin Y konumlarını görünür panellere göre hesaplar.
        /// Mesafe başlık/kontroller, dairesel panel, çökertme, butonlar — hepsi dinamik.
        /// </summary>
        private void YerlesimGuncelle()
        {
            int px = 20;

            // Başlangıç Y: görünür konumlandırma panelinin alt kenarından
            int py;
            if (pnlBataryaKonumGroup.Visible)
                py = pnlBataryaKonumGroup.Location.Y + pnlBataryaKonumGroup.Height + 6;
            else
                py = pnlStandartKonum.Location.Y + pnlStandartKonum.Height + 6;

            // ── MESAFE BÖLÜMÜ ──
            bool mesafeGorunur = lblX.Visible;
            if (_lblMesafeBaslik != null) _lblMesafeBaslik.Visible = mesafeGorunur;
            if (_pnlMesafeCizgi != null) _pnlMesafeCizgi.Visible = mesafeGorunur;

            if (mesafeGorunur)
            {
                // Başlık + çizgi
                if (_lblMesafeBaslik != null)
                    _lblMesafeBaslik.Location = new Point(px, py);
                if (_pnlMesafeCizgi != null)
                    _pnlMesafeCizgi.Location = new Point(px, py + 20);
                py += 30;

                // X satırı
                lblX.Location = new Point(px, py + 3);
                txtX.Location = new Point(px + 160, py);
                if (_lblTasBilgi != null)
                {
                    _lblTasBilgi.Visible = true;
                    _lblTasBilgi.Location = new Point(px + 280, py + 3);
                }
                py += 32;

                // Y satırı
                lblY.Location = new Point(px, py + 3);
                txtY.Location = new Point(px + 160, py);
                py += 38;

                // Özet etiketi
                _lblOzet.Location = new Point(px, py);
                py += 24;
            }
            else
            {
                // Batarya modunda: taş bilgi gizle, faucet bilgisini göster
                if (_lblTasBilgi != null) _lblTasBilgi.Visible = false;
                _lblOzet.Location = new Point(px, py);
                py += 24;
            }

            // ── DAİRESEL KESİM YÖNTEMİ PANELİ ──
            if (pnlDaireselKesimYontemi != null && pnlDaireselKesimYontemi.Visible)
            {
                pnlDaireselKesimYontemi.Location = new Point(px, py);
                py += pnlDaireselKesimYontemi.Height + 10;
            }

            // ── ÇÖKERTME PANELİ ──
            if (pnlCokertmeGroup.Visible)
            {
                pnlCokertmeGroup.Location = new Point(px, py);
                py += pnlCokertmeGroup.Height + 10;
            }

            // ── ALT BUTONLAR ──
            btnKaydet.Location = new Point(px, py);
            btnIptal.Location = new Point(px + 220, py);
        }

        private void DaireKesimYontemiGuncelle()
        {
            SetToggleState(btnTestere, _daireKesimYontemi == DaireselKesimYontemi.Testere, OrangeRenk);
            SetToggleState(btnFreze, _daireKesimYontemi == DaireselKesimYontemi.Freze, CyanRenk);

            // Adım sayısı sadece testere modunda
            bool testereAktif = _daireKesimYontemi == DaireselKesimYontemi.Testere;
            lblAdimSayisi.Visible = testereAktif;
            txtAdimSayisi.Visible = testereAktif;

            // Freze moduysa ama freze aktif değilse uyarı
            if (_daireKesimYontemi == DaireselKesimYontemi.Freze && !_genelAyarlar.FrezeModuAktif)
            {
                _lblOzet.Text = Dil.Al("mill_required_warning");
            }
            else if (testereAktif)
            {
                _lblOzet.Text = Dil.Al("step_info");
            }
            else
            {
                _lblOzet.Text = "";
            }

            OnizlemeGuncelle();
            YerlesimGuncelle();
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

                if (YeniEvye.Tip == EvyeTipi.DaireselEvye)
                {
                    YeniEvye.Boy = YeniEvye.En; // Çap = En = Boy
                    YeniEvye.DaireKesimYontemi = _daireKesimYontemi;
                    if (_daireKesimYontemi == DaireselKesimYontemi.Testere)
                    {
                        int adim = 5;
                        int.TryParse(txtAdimSayisi.Text, out adim);
                        if (adim < 1) adim = 1;
                        YeniEvye.DaireAdimSayisi = adim;
                    }

                    double userX = ParseDouble(txtX.Text, "X Mesafe");
                    double userY = ParseDouble(txtY.Text, "Y Mesafe");

                    HesaplaBaslangicKonumu(userX, userY, YeniEvye.En, YeniEvye.Boy,
                        out double baslangicX, out double baslangicY);

                    YeniEvye.BaslangicX = baslangicX;
                    YeniEvye.BaslangicY = baslangicY;
                }
                else if (YeniEvye.Tip == EvyeTipi.BataryaTapasi)
                {
                    YeniEvye.Boy = YeniEvye.En;
                    double tapaCapi = YeniEvye.En;
                    double tapaYaricap = tapaCapi / 2.0;

                    if (_bataryaBagimsiz)
                    {
                        // === BAĞIMSIZ MOD: Standart konumlandırma kullan ===
                        double userX = ParseDouble(txtX.Text, "X Mesafe");
                        double userY = ParseDouble(txtY.Text, "Y Mesafe");

                        HesaplaBaslangicKonumu(userX, userY, tapaCapi, tapaCapi,
                            out double baslangicX, out double baslangicY);

                        YeniEvye.BaslangicX = baslangicX;
                        YeniEvye.BaslangicY = baslangicY;
                        YeniEvye.BagliEvyeIndex = -1;
                        YeniEvye.BataryaXModu = BataryaXKonum.Bagimsiz;
                        YeniEvye.BagimsizX = userX;
                        YeniEvye.BagimsizY = userY;
                    }
                    else
                    {
                        // === BAĞLI MOD: Mevcut mantık ===
                        int gercekIdx = BagliEvyeGercekIndex();
                        if (gercekIdx < 0 || _mevcutEvyeler == null || gercekIdx >= _mevcutEvyeler.Count)
                        {
                            MessageBox.Show(Dil.Al("select_linked_sink"), Dil.Al("linked_sink_required"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        var bagliEvye = _mevcutEvyeler[gercekIdx];
                        double evyeAbsX = bagliEvye.BaslangicX + _testerePayi;
                        double evyeAbsY = bagliEvye.BaslangicY + _testerePayi;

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

                        double yMesafe = ParseDouble(txtBataryaYMesafe.Text, "Y Mesafe");
                        double bataryaMerkezY = evyeAbsY - yMesafe;

                        YeniEvye.BaslangicX = bataryaMerkezX - tapaYaricap - _testerePayi;
                        YeniEvye.BaslangicY = bataryaMerkezY - tapaYaricap - _testerePayi;

                        YeniEvye.BagliEvyeIndex = gercekIdx;
                        YeniEvye.BataryaXModu = _bataryaXModu;
                        YeniEvye.BataryaEvyedenX = xOfset;
                        YeniEvye.BataryaEvyedenY = yMesafe;
                    }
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
                MessageBox.Show(ex.Message, Dil.Al("invalid_input"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ═══════════════════════════════════════
        // YARDIMCI
        // ═══════════════════════════════════════
        private double ParseDouble(string text, string name)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new Exception(Dil.Al("field_empty", name));
            if (!double.TryParse(text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double val))
                throw new Exception(Dil.Al("valid_number", name));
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