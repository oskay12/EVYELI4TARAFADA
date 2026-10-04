using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;

namespace EVYELI4TARAFADA
{
    public class YerlestirmeForm : Form
    {
        private TasBilgisi _tas;
        private KesimPlani _plan;
        private SekilCizici _cizici;
        private List<TezgahKesimGrubu> _oncekiGruplar;

        // Tabla boyutları (mm) — ayarlardan yüklenir
        private double _tablaEn;
        private double _tablaBoy;

        // Çıktılar: Ofset (makine koordinat)
        public double SonOfsetX { get; private set; } = 0;
        public double SonOfsetY { get; private set; } = 0;

        // Çıktılar: Döndürme
        public double SonAci { get; private set; } = 0;
        public double SonMerkezX { get; private set; } = 0;
        public double SonMerkezY { get; private set; } = 0;

        // İç durum
        private double _ofsetX = 0;
        private double _ofsetY = 0;
        private double _aci = 0;             // Derece (-360 ↔ +360)
        private double _merkezX = 0;         // Döndürme merkezi (makine koord.)
        private double _merkezY = 0;
        private int _merkezTipi = 0;         // 0=Plaka Merkezi, 1=Sol-Arka Köşe, 2=Özel

        private bool _surukluyor = false;
        private Point _sonMousePx;

        // Kontroller
        private Panel _cizimPanel;
        private TextBox _txtTablaEn, _txtTablaBoy;
        private TextBox _txtOfsetX, _txtOfsetY;
        private TextBox _txtAci;
        private ComboBox _cmbMerkez;
        private Label _lblOfset, _lblTalimat;

        // Kenar Bölme Paneli
        private int _seciliKenarIdx = 0; // 0=Sol, 1=Ön, 2=Sağ, 3=Arka
        private TextBox _txtBolmeNoktasi;
        private RadioButton _rbAciliOnce, _rbDuzOnce;
        private CheckBox _chkAciliIptal, _chkDuzIptal;
        private bool _bolmeGuncelleniyor = false;

        // Kamera (Ctrl+Shift+K buton görünürlüğünü açar/kapatır)
        private Image _cekilenFoto = null;          // Çekilen fotoğraf (null = kareli desen)
        private Button _btnKameraFoto;              // Başta gizli kamera butonu

        public YerlestirmeForm(TasBilgisi tas, KesimPlani plan)
            : this(tas, plan, null)
        {
        }

        public YerlestirmeForm(TasBilgisi tas, KesimPlani plan, List<TezgahKesimGrubu> oncekiGruplar)
        {
            _tas = tas;
            _plan = plan;
            _cizici = new SekilCizici();
            _oncekiGruplar = oncekiGruplar ?? new List<TezgahKesimGrubu>();

            if (_tas != null)
            {
                _ofsetX = _tas.OfsetX;
                _ofsetY = _tas.OfsetY;
                _aci = _tas.DondurmeAcisi;
                _merkezX = _tas.DondurmeMerkeziX;
                _merkezY = _tas.DondurmeMerkeziY;
            }

            var ayarlar = AyarYoneticisi.Yukle();
            _tablaEn = (ayarlar != null && ayarlar.TablaEn > 0) ? ayarlar.TablaEn : 3200;
            _tablaBoy = (ayarlar != null && ayarlar.TablaBoy > 0) ? ayarlar.TablaBoy : 2100;

            if (_tas != null && _plan != null && _tas.CitaGenisligi > 0)
            {
                double gap = (_tas.TesterePayi / 2.0) + _cizici.CitaBoslugu;
                bool solAlt = ayarlar?.ReferansNoktasi == ReferansNoktasi.SolAlt;
                if (_ofsetX == 0 && _plan.Kenar1_Cita)
                {
                    _ofsetX = Math.Round(_tas.CitaGenisligi + gap + 10, 1);
                }
                if (_ofsetY == 0 && solAlt && _plan.Kenar2_Cita)
                {
                    _ofsetY = Math.Round(_tas.CitaGenisligi + gap + 10, 1);
                }
            }

            TablaOtomatikBoyutHesapla();
            MerkeziGuncelle();
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = Dil.Al("placement_title");
            this.Size = new Size(1100, 780);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 25, 30);
            this.KeyPreview = true;
            this.DoubleBuffered = true;
            this.FormClosing += YerlestirmeForm_FormClosing;

            // ═══════════════════════════════════════
            // ÜST PANEL: Tabla + Ofset + Açı
            // ═══════════════════════════════════════
            Panel ustPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 95,
                BackColor = Color.FromArgb(33, 37, 41),
                Padding = new Padding(10, 5, 10, 5)
            };
            this.Controls.Add(ustPanel);

            // --- SATIR 1: Tabla + Ofset ---
            int px = 10, py = 8;
            var lblFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            var txtFont = new Font("Segoe UI", 9.5F);
            Color lblColor = Color.White;
            Color cyan = Color.FromArgb(13, 202, 240);

            ustPanel.Controls.Add(MakeLabel(Dil.Al("table_width"), px, py, lblFont, lblColor)); px += 65;
            _txtTablaEn = MakeTextBox(_tablaEn.ToString(), px, py, 60, txtFont); ustPanel.Controls.Add(_txtTablaEn); px += 68;

            ustPanel.Controls.Add(MakeLabel(Dil.Al("table_length"), px, py, lblFont, lblColor)); px += 35;
            _txtTablaBoy = MakeTextBox(_tablaBoy.ToString(), px, py, 60, txtFont); ustPanel.Controls.Add(_txtTablaBoy); px += 80;

            ustPanel.Controls.Add(MakeLabel("│", px, py - 4, new Font("Segoe UI", 12F), Color.Gray)); px += 18;

            ustPanel.Controls.Add(MakeLabel(Dil.Al("offset_x"), px, py, lblFont, cyan)); px += 58;
            _txtOfsetX = MakeTextBox(_ofsetX.ToString("F1"), px, py, 60, txtFont, cyan); ustPanel.Controls.Add(_txtOfsetX); px += 68;

            ustPanel.Controls.Add(MakeLabel("Y:", px, py, lblFont, cyan)); px += 20;
            _txtOfsetY = MakeTextBox(_ofsetY.ToString("F1"), px, py, 60, txtFont, cyan); ustPanel.Controls.Add(_txtOfsetY); px += 75;

            // Uygula butonu (her iki satır için de)
            Button btnUygula = new Button
            {
                Text = Dil.Al("apply_btn"),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Size = new Size(80, 65),
                Location = new Point(ustPanel.Width - 100, 8),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnUygula.FlatAppearance.BorderSize = 0;
            btnUygula.Click += BtnUygula_Click;
            ustPanel.Controls.Add(btnUygula);

            // --- Kamera Butonu (KameraModuAktif'e göre görünür) ---
            var kAyar = AyarYoneticisi.Yukle();
            bool kameraAktif = (kAyar != null && kAyar.KameraModuAktif);
            _btnKameraFoto = new Button
            {
                Text = Dil.Al("camera_btn"),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Size = new Size(110, 30),
                Location = new Point(ustPanel.Width - 225, 38),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Visible = kameraAktif
            };
            _btnKameraFoto.FlatAppearance.BorderSize = 0;
            _btnKameraFoto.Click += (s, e) => KameraPopupAc();
            ustPanel.Controls.Add(_btnKameraFoto);

            // --- SATIR 2: Döndürme ---
            px = 10; py = 48;
            Color gold = Color.FromArgb(255, 215, 0);

            ustPanel.Controls.Add(MakeLabel(Dil.Al("angle_deg"), px, py, lblFont, gold)); px += 55;
            _txtAci = MakeTextBox(_aci.ToString("F1"), px, py, 55, txtFont, gold); ustPanel.Controls.Add(_txtAci); px += 70;

            ustPanel.Controls.Add(MakeLabel(Dil.Al("center_label"), px, py, lblFont, gold)); px += 55;
            _cmbMerkez = new ComboBox
            {
                Location = new Point(px, py - 2),
                Width = 140,
                Font = txtFont,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(52, 58, 64),
                ForeColor = Color.White
            };
            _cmbMerkez.Items.AddRange(new string[] { Dil.Al("center_slab"), Dil.Al("center_corner"), Dil.Al("center_origin") });
            _cmbMerkez.SelectedIndex = 0;
            _cmbMerkez.SelectedIndexChanged += (s, e) => { _merkezTipi = _cmbMerkez.SelectedIndex; MerkeziGuncelle(); _cizimPanel.Invalidate(); };
            ustPanel.Controls.Add(_cmbMerkez);
            px += 155;

            ustPanel.Controls.Add(MakeLabel(Dil.Al("clock_neg_cw"), px, py, new Font("Segoe UI", 8F), Color.Gray));

            // TextBox'lara Enter ile uygulama
            _txtTablaEn.KeyDown += TxtKeyDown_Uygula;
            _txtTablaBoy.KeyDown += TxtKeyDown_Uygula;
            _txtOfsetX.KeyDown += TxtKeyDown_Uygula;
            _txtOfsetY.KeyDown += TxtKeyDown_Uygula;
            _txtAci.KeyDown += TxtKeyDown_Uygula;

            _txtTablaEn.TextChanged += TablaBoyu_Changed;
            _txtTablaBoy.TextChanged += TablaBoyu_Changed;

            // ═══════════════════════════════════════
            // ALT PANEL
            // ═══════════════════════════════════════
            Panel altPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                BackColor = Color.FromArgb(33, 37, 41),
                Padding = new Padding(10)
            };
            this.Controls.Add(altPanel);

            _lblOfset = new Label
            {
                Text = "Ofset: X=0  Y=0  |  " + Dil.Al("angle_deg") + " 0°",
                ForeColor = Color.FromArgb(13, 202, 240),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(15, 8),
                AutoSize = true
            };
            altPanel.Controls.Add(_lblOfset);

            _lblTalimat = new Label
            {
                Text = Dil.Al("instructions"),
                ForeColor = Color.FromArgb(150, 150, 150),
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(15, 35),
                AutoSize = true
            };
            altPanel.Controls.Add(_lblTalimat);

            Button btnOnayla = new Button
            {
                Text = Dil.Al("confirm_btn"),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Size = new Size(180, 45),
                Location = new Point(altPanel.Width - 200, 8),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnOnayla.FlatAppearance.BorderSize = 0;
            btnOnayla.Click += BtnOnayla_Click;
            altPanel.Controls.Add(btnOnayla);

            Button btnIptal = new Button
            {
                Text = Dil.Al("cancel"),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Size = new Size(100, 45),
                Location = new Point(altPanel.Width - 320, 8),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            altPanel.Controls.Add(btnIptal);

            // ═══════════════════════════════════════
            // ORTA-SAĞ: Kenar Bölme Paneli
            // ═══════════════════════════════════════
            Panel splitPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 180,
                BackColor = Color.FromArgb(30, 33, 38),
                Padding = new Padding(8)
            };
            this.Controls.Add(splitPanel);

            Label lblSplitTitle = new Label
            {
                Text = Dil.Al("edge_split_panel"),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 215, 0),
                Location = new Point(8, 8),
                AutoSize = true
            };
            splitPanel.Controls.Add(lblSplitTitle);

            // Kenar seçim butonları
            string[] kenarAdlari = { "left_edge", "front_edge", "right_edge", "back_edge" };
            Color[] kenarRenkleri = { Color.FromArgb(70, 130, 180), Color.FromArgb(100, 149, 237), Color.FromArgb(70, 130, 180), Color.FromArgb(100, 149, 237) };
            Button[] kenarButonlari = new Button[4];
            _seciliKenarIdx = 0;

            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                kenarButonlari[i] = new Button
                {
                    Text = Dil.Al(kenarAdlari[i]),
                    Size = new Size(75, 30),
                    Location = new Point(8 + (i % 2) * 82, 35 + (i / 2) * 36),
                    BackColor = kenarRenkleri[i],
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    Cursor = Cursors.Hand,
                    Tag = idx
                };
                kenarButonlari[i].FlatAppearance.BorderSize = 0;
                kenarButonlari[i].Click += (s, e) =>
                {
                    _seciliKenarIdx = idx;
                    KenarBolmePaneliGuncelle();
                    foreach (var b in kenarButonlari) b.BackColor = Color.FromArgb(70, 80, 90);
                    ((Button)s).BackColor = Color.FromArgb(255, 215, 0);
                    ((Button)s).ForeColor = Color.Black;
                };
                splitPanel.Controls.Add(kenarButonlari[i]);
            }
            // İlk butonu aktif yap
            kenarButonlari[0].BackColor = Color.FromArgb(255, 215, 0);
            kenarButonlari[0].ForeColor = Color.Black;

            // Bölme noktası girişi
            Label lblSplitPt = new Label
            {
                Text = Dil.Al("split_point"),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(8, 115),
                AutoSize = true
            };
            splitPanel.Controls.Add(lblSplitPt);

            _txtBolmeNoktasi = new TextBox
            {
                Text = "0",
                Location = new Point(8, 135),
                Width = 160,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.FromArgb(52, 58, 64),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtBolmeNoktasi.TextChanged += (s, e) => BolmeNoktasiDegisti();
            splitPanel.Controls.Add(_txtBolmeNoktasi);

            // Yön radio butonları
            _rbAciliOnce = new RadioButton
            {
                Text = Dil.Al("angled_first"),
                ForeColor = Color.FromArgb(40, 167, 69),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(8, 168),
                AutoSize = true,
                Checked = true
            };
            _rbAciliOnce.CheckedChanged += (s, e) => { if (_rbAciliOnce.Checked) BolmeYonuDegisti(true); };
            splitPanel.Controls.Add(_rbAciliOnce);

            _rbDuzOnce = new RadioButton
            {
                Text = Dil.Al("straight_first"),
                ForeColor = Color.FromArgb(220, 53, 69),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(8, 192),
                AutoSize = true
            };
            _rbDuzOnce.CheckedChanged += (s, e) => { if (_rbDuzOnce.Checked) BolmeYonuDegisti(false); };
            splitPanel.Controls.Add(_rbDuzOnce);

            Label lblKesimIptal = new Label
            {
                Text = Dil.Al("cancel_cuts_title"),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 193, 7),
                Location = new Point(8, 218),
                AutoSize = true
            };
            splitPanel.Controls.Add(lblKesimIptal);

            _chkAciliIptal = new CheckBox
            {
                Text = Dil.Al("cancel_angled"),
                ForeColor = Color.FromArgb(255, 120, 120),
                Font = new Font("Segoe UI", 8F),
                Location = new Point(8, 238),
                AutoSize = true
            };
            _chkAciliIptal.CheckedChanged += (s, e) => BolmeIptalDegisti();
            splitPanel.Controls.Add(_chkAciliIptal);

            _chkDuzIptal = new CheckBox
            {
                Text = Dil.Al("cancel_straight"),
                ForeColor = Color.FromArgb(255, 120, 120),
                Font = new Font("Segoe UI", 8F),
                Location = new Point(8, 260),
                AutoSize = true
            };
            _chkDuzIptal.CheckedChanged += (s, e) => BolmeIptalDegisti();
            splitPanel.Controls.Add(_chkDuzIptal);

            Label lblSplitInfo = new Label
            {
                Text = Dil.Al("split_info"),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 7.5F),
                Location = new Point(8, 288),
                Size = new Size(160, 48)
            };
            splitPanel.Controls.Add(lblSplitInfo);

            Button btnSplitSifirla = new Button
            {
                Text = Dil.Al("no_split"),
                Size = new Size(160, 28),
                Location = new Point(8, 342),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSplitSifirla.FlatAppearance.BorderSize = 0;
            btnSplitSifirla.Click += (s, e) => {
                _txtBolmeNoktasi.Text = "0";
                if (_chkAciliIptal != null) _chkAciliIptal.Checked = false;
                if (_chkDuzIptal != null) _chkDuzIptal.Checked = false;
                BolmeNoktasiDegisti();
                BolmeIptalDegisti();
            };
            splitPanel.Controls.Add(btnSplitSifirla);

            // ═══════════════════════════════════════
            // ORTA: Çizim Paneli
            // ═══════════════════════════════════════
            _cizimPanel = new DoubleBufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(18, 18, 22),
                Cursor = Cursors.SizeAll
            };
            _cizimPanel.Paint += CizimPanel_Paint;
            _cizimPanel.MouseDown += CizimPanel_MouseDown;
            _cizimPanel.MouseMove += CizimPanel_MouseMove;
            _cizimPanel.MouseUp += CizimPanel_MouseUp;
            _cizimPanel.MouseWheel += CizimPanel_MouseWheel;
            this.Controls.Add(_cizimPanel);
            _cizimPanel.BringToFront();
        }

        // ═══════════════════════════════════════
        // ÇİZİM
        // ═══════════════════════════════════════
        private void CizimPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            _cizici.OlcekHesapla(_cizimPanel.Width, _cizimPanel.Height, _tablaEn, _tablaBoy);
            _cizici.FotoAktif = (_cekilenFoto != null);

            // 1. Tabla (fotoğraf varsa ızgara çizgileri gizle)
            _cizici.TablaCiz(e.Graphics, izgaraCiz: _cekilenFoto == null);

            // 2. Kamera fotoğrafı veya kareli desen (tabla arka planı)
            if (_cekilenFoto != null)
            {
                _cizici.FotoCiz(e.Graphics, _cekilenFoto);
            }
            else
            {
                _cizici.KareliDesenCiz(e.Graphics);
            }

            // 3. ÖNCEKİ PLAKALAR (yarı-saydam, testere payı dahil)
            _cizici.OncekiPlakalarCiz(e.Graphics, _oncekiGruplar);

            // 4. AKTİF Plaka + kenarlar + evyeler (döndürülmüş)
            _cizici.DondurulmusCiz(e.Graphics, _tas, _plan, _ofsetX, _ofsetY, _aci, _merkezX, _merkezY);

            // 5. Lejant
            _cizici.LejantCiz(e.Graphics, _cizimPanel.Width, _cizimPanel.Height);
        }

        // ═══════════════════════════════════════
        // FARE
        // ═══════════════════════════════════════
        private void CizimPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _surukluyor = true;
                _sonMousePx = e.Location;
                _cizimPanel.Cursor = Cursors.Hand;
            }
        }

        private void CizimPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_surukluyor) return;
            double olcek = _cizici.Olcek;
            if (olcek <= 0) return;

            double deltaX_mm = (e.X - _sonMousePx.X) / olcek;
            double deltaY_mm = -(e.Y - _sonMousePx.Y) / olcek;

            _ofsetX += deltaX_mm;
            _ofsetY += deltaY_mm;
            _sonMousePx = e.Location;

            if (_merkezTipi == 0) MerkeziGuncelle(); // Plaka merkezi ofsetle birlikte hareket eder
            DurumGuncelle();
            _cizimPanel.Invalidate();
        }

        private void CizimPanel_MouseUp(object sender, MouseEventArgs e)
        {
            _surukluyor = false;
            _cizimPanel.Cursor = Cursors.SizeAll;
        }

        private void CizimPanel_MouseWheel(object sender, MouseEventArgs e)
        {
            // Scroll yukarı = +1° (CCW/saat tersi), Scroll aşağı = -1° (CW/saat yönü)
            _aci += (e.Delta > 0) ? 1.0 : -1.0;
            DurumGuncelle();
            _cizimPanel.Invalidate();
        }

        // ═══════════════════════════════════════
        // KLAVYE
        // ═══════════════════════════════════════
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Left:
                    _ofsetX -= 1; if (_merkezTipi == 0) MerkeziGuncelle(); DurumGuncelle(); _cizimPanel.Invalidate(); return true;
                case Keys.Right:
                    _ofsetX += 1; if (_merkezTipi == 0) MerkeziGuncelle(); DurumGuncelle(); _cizimPanel.Invalidate(); return true;
                case Keys.Up:
                    _ofsetY += 1; if (_merkezTipi == 0) MerkeziGuncelle(); DurumGuncelle(); _cizimPanel.Invalidate(); return true;
                case Keys.Down:
                    _ofsetY -= 1; if (_merkezTipi == 0) MerkeziGuncelle(); DurumGuncelle(); _cizimPanel.Invalidate(); return true;

                case Keys.M:
                case Keys.M | Keys.Shift:
                    HassasOtelemeGoster(); return true;

                case Keys.R:
                case Keys.R | Keys.Shift:
                    HassasAciGoster(); return true;

                // Ctrl+Shift+K: Kamera modülü aç/kapat (ayara kaydeder)
                case Keys.K | Keys.Control | Keys.Shift:
                {
                    var gnlAyar = AyarYoneticisi.Yukle() ?? new MakineAyarlari();
                    gnlAyar.KameraModuAktif = !gnlAyar.KameraModuAktif;
                    AyarYoneticisi.Kaydet(gnlAyar);
                    _btnKameraFoto.Visible = gnlAyar.KameraModuAktif;
                    if (!gnlAyar.KameraModuAktif)
                    {
                        // Modül kapatıldı — fotoğrafı da temizle
                        _cekilenFoto?.Dispose();
                        _cekilenFoto = null;
                        _cizimPanel.Invalidate();
                    }
                    return true;
                }

                case Keys.Enter:
                    BtnOnayla_Click(null, null); return true;

                case Keys.Escape:
                    this.DialogResult = DialogResult.Cancel; this.Close(); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ═══════════════════════════════════════
        // M TUŞU: HASSAS ÖTELEME
        // ═══════════════════════════════════════
        private void HassasOtelemeGoster()
        {
            using (Form f = new Form())
            {
                f.Text = Dil.Al("precise_offset"); f.Size = new Size(320, 200);
                f.StartPosition = FormStartPosition.CenterParent;
                f.BackColor = Color.FromArgb(33, 37, 41);
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false; f.MinimizeBox = false;

                var fnt = new Font("Segoe UI", 10F);
                var bfnt = new Font("Segoe UI", 10F, FontStyle.Bold);

                f.Controls.Add(new Label { Text = Dil.Al("x_translate"), ForeColor = Color.White, Font = bfnt, Location = new Point(20, 20), AutoSize = true });
                TextBox txtX = MakeTextBox("0", 130, 18, 120, fnt); f.Controls.Add(txtX);

                f.Controls.Add(new Label { Text = Dil.Al("y_translate"), ForeColor = Color.White, Font = bfnt, Location = new Point(20, 58), AutoSize = true });
                TextBox txtY = MakeTextBox("0", 130, 56, 120, fnt); f.Controls.Add(txtY);

                f.Controls.Add(new Label { Text = Dil.Al("offset_info"), ForeColor = Color.Gray, Font = new Font("Segoe UI", 8F), Location = new Point(20, 90), AutoSize = true });

                Button btn = new Button { Text = Dil.Al("apply_btn"), Font = bfnt, Size = new Size(230, 35), Location = new Point(20, 115), BackColor = Color.FromArgb(13, 110, 253), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) =>
                {
                    _ofsetX += ParseSafe(txtX.Text);
                    _ofsetY += ParseSafe(txtY.Text);
                    f.DialogResult = DialogResult.OK; f.Close();
                };
                f.Controls.Add(btn); f.AcceptButton = btn;
                txtX.Focus(); txtX.SelectAll();

                if (f.ShowDialog() == DialogResult.OK)
                {
                    if (_merkezTipi == 0) MerkeziGuncelle();
                    DurumGuncelle(); _cizimPanel.Invalidate();
                }
            }
        }

        // ═══════════════════════════════════════
        // R TUŞU: HASSAS AÇI
        // ═══════════════════════════════════════
        private void HassasAciGoster()
        {
            using (Form f = new Form())
            {
                f.Text = Dil.Al("precise_rotation"); f.Size = new Size(320, 160);
                f.StartPosition = FormStartPosition.CenterParent;
                f.BackColor = Color.FromArgb(33, 37, 41);
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false; f.MinimizeBox = false;

                var fnt = new Font("Segoe UI", 10F);
                var bfnt = new Font("Segoe UI", 10F, FontStyle.Bold);

                f.Controls.Add(new Label { Text = Dil.Al("angle_degrees"), ForeColor = Color.White, Font = bfnt, Location = new Point(20, 20), AutoSize = true });
                TextBox txtA = MakeTextBox(_aci.ToString("F1"), 140, 18, 120, fnt, Color.FromArgb(255, 215, 0)); f.Controls.Add(txtA);

                f.Controls.Add(new Label { Text = Dil.Al("clock_info"), ForeColor = Color.Gray, Font = new Font("Segoe UI", 8F), Location = new Point(20, 55), AutoSize = true });

                Button btn = new Button { Text = Dil.Al("apply_btn"), Font = bfnt, Size = new Size(230, 35), Location = new Point(20, 80), BackColor = Color.FromArgb(255, 215, 0), ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) =>
                {
                    _aci = ParseSafe(txtA.Text);
                    f.DialogResult = DialogResult.OK; f.Close();
                };
                f.Controls.Add(btn); f.AcceptButton = btn;
                txtA.Focus(); txtA.SelectAll();

                if (f.ShowDialog() == DialogResult.OK)
                {
                    DurumGuncelle(); _cizimPanel.Invalidate();
                }
            }
        }

        // ═══════════════════════════════════════
        // TOOLBAR
        // ═══════════════════════════════════════
        private void TablaBoyu_Changed(object sender, EventArgs e)
        {
            double en = ParseSafe(_txtTablaEn.Text);
            double boy = ParseSafe(_txtTablaBoy.Text);
            if (en > 0) _tablaEn = en;
            if (boy > 0) _tablaBoy = boy;
            _cizimPanel.Invalidate();
        }

        private void BtnUygula_Click(object sender, EventArgs e)
        {
            _ofsetX = ParseSafe(_txtOfsetX.Text);
            _ofsetY = ParseSafe(_txtOfsetY.Text);
            _aci = ParseSafe(_txtAci.Text);
            MerkeziGuncelle();
            DurumGuncelle();
            _cizimPanel.Invalidate();
        }

        private void TxtKeyDown_Uygula(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { BtnUygula_Click(sender, e); e.Handled = true; e.SuppressKeyPress = true; }
        }

        // ═══════════════════════════════════════
        // ONAY
        // ═══════════════════════════════════════
        private void BtnOnayla_Click(object sender, EventArgs e)
        {
            double gap = (_tas.TesterePayi / 2.0) + _cizici.CitaBoslugu;
            double ekstraSol = (_tas.CitaGenisligi > 0 && _plan.Kenar1_Cita) ? (_tas.CitaGenisligi + gap) : 0;
            double ekstraSag = (_tas.CitaGenisligi > 0 && _plan.Kenar3_Cita) ? (_tas.CitaGenisligi + gap) : 0;
            double ekstraOn = (_tas.CitaGenisligi > 0 && _plan.Kenar2_Cita) ? (_tas.CitaGenisligi + gap) : 0;
            double ekstraArka = (_tas.CitaGenisligi > 0 && _plan.Kenar4_Cita) ? (_tas.CitaGenisligi + gap) : 0;

            double enIhtiyac = _ofsetX + _tas.En + _tas.TesterePayi + ekstraSag;
            double boyIhtiyac = Math.Abs(_ofsetY) + _tas.Boy + _tas.TesterePayi + ekstraArka + ekstraOn;
            bool solAlt = AyarYoneticisi.Yukle()?.ReferansNoktasi == ReferansNoktasi.SolAlt;
            bool disariTasti = (_ofsetX - ekstraSol < -0.1) || (solAlt && (_ofsetY - ekstraOn < -0.1));

            if (enIhtiyac > _tablaEn || boyIhtiyac > _tablaBoy || disariTasti)
            {
                var sonuc = MessageBox.Show(
                    Dil.Al("slab_too_big") + $"\n" +
                    $"{enIhtiyac:F0} x {boyIhtiyac:F0} mm\n" +
                    $"{_tablaEn:F0} x {_tablaBoy:F0} mm\n\n" +
                    Dil.Al("continue_anyway"),
                    Dil.Al("table_size_warning"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (sonuc == DialogResult.No) return;
            }

            SonOfsetX = Math.Round(_ofsetX, 3);
            SonOfsetY = Math.Round(_ofsetY, 3);
            SonAci = Math.Round(_aci, 3);
            SonMerkezX = Math.Round(_merkezX, 3);
            SonMerkezY = Math.Round(_merkezY, 3);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // ═══════════════════════════════════════
        // KENAR BÖLME YARDIMCILARI
        // ═══════════════════════════════════════
        private void KenarBolmePaneliGuncelle()
        {
            if (_txtBolmeNoktasi == null || _rbAciliOnce == null || _rbDuzOnce == null) return;
            _bolmeGuncelleniyor = true;
            switch (_seciliKenarIdx)
            {
                case 0:
                    _txtBolmeNoktasi.Text = _plan.Sol_BolmeNoktasi.ToString();
                    _rbAciliOnce.Checked = _plan.Sol_IlkBolumAcili;
                    _rbDuzOnce.Checked = !_plan.Sol_IlkBolumAcili;
                    if (_chkAciliIptal != null) _chkAciliIptal.Checked = _plan.Sol_AciliIptal;
                    if (_chkDuzIptal != null) _chkDuzIptal.Checked = _plan.Sol_DuzIptal;
                    break;
                case 1:
                    _txtBolmeNoktasi.Text = _plan.On_BolmeNoktasi.ToString();
                    _rbAciliOnce.Checked = _plan.On_IlkBolumAcili;
                    _rbDuzOnce.Checked = !_plan.On_IlkBolumAcili;
                    if (_chkAciliIptal != null) _chkAciliIptal.Checked = _plan.On_AciliIptal;
                    if (_chkDuzIptal != null) _chkDuzIptal.Checked = _plan.On_DuzIptal;
                    break;
                case 2:
                    _txtBolmeNoktasi.Text = _plan.Sag_BolmeNoktasi.ToString();
                    _rbAciliOnce.Checked = _plan.Sag_IlkBolumAcili;
                    _rbDuzOnce.Checked = !_plan.Sag_IlkBolumAcili;
                    if (_chkAciliIptal != null) _chkAciliIptal.Checked = _plan.Sag_AciliIptal;
                    if (_chkDuzIptal != null) _chkDuzIptal.Checked = _plan.Sag_DuzIptal;
                    break;
                case 3:
                    _txtBolmeNoktasi.Text = _plan.Arka_BolmeNoktasi.ToString();
                    _rbAciliOnce.Checked = _plan.Arka_IlkBolumAcili;
                    _rbDuzOnce.Checked = !_plan.Arka_IlkBolumAcili;
                    if (_chkAciliIptal != null) _chkAciliIptal.Checked = _plan.Arka_AciliIptal;
                    if (_chkDuzIptal != null) _chkDuzIptal.Checked = _plan.Arka_DuzIptal;
                    break;
            }
            _bolmeGuncelleniyor = false;
        }

        private void BolmeNoktasiDegisti()
        {
            if (_bolmeGuncelleniyor) return;
            double val = ParseSafe(_txtBolmeNoktasi?.Text ?? "0");
            if (val < 0) val = 0;
            switch (_seciliKenarIdx)
            {
                case 0: _plan.Sol_BolmeNoktasi = val; break;
                case 1: _plan.On_BolmeNoktasi = val; break;
                case 2: _plan.Sag_BolmeNoktasi = val; break;
                case 3: _plan.Arka_BolmeNoktasi = val; break;
            }
            _cizimPanel?.Invalidate();
        }

        private void BolmeYonuDegisti(bool ilkBolumAcili)
        {
            if (_bolmeGuncelleniyor) return;
            switch (_seciliKenarIdx)
            {
                case 0: _plan.Sol_IlkBolumAcili = ilkBolumAcili; break;
                case 1: _plan.On_IlkBolumAcili = ilkBolumAcili; break;
                case 2: _plan.Sag_IlkBolumAcili = ilkBolumAcili; break;
                case 3: _plan.Arka_IlkBolumAcili = ilkBolumAcili; break;
            }
            _cizimPanel?.Invalidate();
        }

        private void BolmeIptalDegisti()
        {
            if (_bolmeGuncelleniyor) return;
            switch (_seciliKenarIdx)
            {
                case 0:
                    _plan.Sol_AciliIptal = _chkAciliIptal?.Checked ?? false;
                    _plan.Sol_DuzIptal = _chkDuzIptal?.Checked ?? false;
                    break;
                case 1:
                    _plan.On_AciliIptal = _chkAciliIptal?.Checked ?? false;
                    _plan.On_DuzIptal = _chkDuzIptal?.Checked ?? false;
                    break;
                case 2:
                    _plan.Sag_AciliIptal = _chkAciliIptal?.Checked ?? false;
                    _plan.Sag_DuzIptal = _chkDuzIptal?.Checked ?? false;
                    break;
                case 3:
                    _plan.Arka_AciliIptal = _chkAciliIptal?.Checked ?? false;
                    _plan.Arka_DuzIptal = _chkDuzIptal?.Checked ?? false;
                    break;
            }
            _cizimPanel?.Invalidate();
        }

        // ═══════════════════════════════════════
        // YARDIMCI
        // ═══════════════════════════════════════
        private void MerkeziGuncelle()
        {
            bool solAlt = AyarYoneticisi.Yukle()?.ReferansNoktasi == ReferansNoktasi.SolAlt;
            switch (_merkezTipi)
            {
                case 0: // Plaka Merkezi
                    _merkezX = _tas.En / 2.0;
                    _merkezY = solAlt ? (_tas.Boy / 2.0) : (-_tas.Boy / 2.0);
                    break;
                case 1: // Sol-Arka Köşe (orijin)
                    _merkezX = 0;
                    _merkezY = 0;
                    break;
                case 2: // Sıfır Noktası (makine orijin)
                    _merkezX = 0;
                    _merkezY = 0;
                    break;
            }
        }

        private void DurumGuncelle()
        {
            string citaBilgi = "";
            if (_tas != null && _plan != null && _tas.CitaGenisligi > 0)
            {
                var kenarlar = new List<string>();
                if (_plan.Kenar1_Cita) kenarlar.Add(Dil.Al("left_short"));
                if (_plan.Kenar2_Cita) kenarlar.Add(Dil.Al("front_short"));
                if (_plan.Kenar3_Cita) kenarlar.Add(Dil.Al("right_short"));
                if (_plan.Kenar4_Cita) kenarlar.Add(Dil.Al("back_short"));
                if (kenarlar.Count > 0)
                    citaBilgi = $"  |  {Dil.Al("strip")}: {_tas.CitaGenisligi:F0}mm ({string.Join(",", kenarlar)})";
            }
            _lblOfset.Text = $"Ofset: X={_ofsetX:F1}  Y={_ofsetY:F1}  |  Açı: {_aci:F1}°" + citaBilgi;
            _txtOfsetX.Text = _ofsetX.ToString("F1");
            _txtOfsetY.Text = _ofsetY.ToString("F1");
            _txtAci.Text = _aci.ToString("F1");
        }

        private double ParseSafe(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            if (double.TryParse(text.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double val))
                return val;
            return 0;
        }

        private void TablaOtomatikBoyutHesapla()
        {
            double gap = (_tas.TesterePayi / 2.0) + _cizici.CitaBoslugu;
            double ekstraSol = (_tas.CitaGenisligi > 0 && _plan.Kenar1_Cita) ? (_tas.CitaGenisligi + gap) : 0;
            double ekstraSag = (_tas.CitaGenisligi > 0 && _plan.Kenar3_Cita) ? (_tas.CitaGenisligi + gap) : 0;
            double ekstraOn = (_tas.CitaGenisligi > 0 && _plan.Kenar2_Cita) ? (_tas.CitaGenisligi + gap) : 0;
            double ekstraArka = (_tas.CitaGenisligi > 0 && _plan.Kenar4_Cita) ? (_tas.CitaGenisligi + gap) : 0;

            double maxEn = _ofsetX + _tas.En + _tas.TesterePayi * 2 + ekstraSag;
            if (ekstraSol > _ofsetX) maxEn += (ekstraSol - _ofsetX);
            double maxBoy = Math.Abs(_ofsetY) + _tas.Boy + _tas.TesterePayi * 2 + ekstraArka + ekstraOn;

            if (_oncekiGruplar != null)
            {
                foreach (var grup in _oncekiGruplar)
                {
                    double gGap = (grup.Tas.TesterePayi / 2.0) + _cizici.CitaBoslugu;
                    double gEkstraSag = (grup.Tas.CitaGenisligi > 0 && grup.Plan.Kenar3_Cita) ? (grup.Tas.CitaGenisligi + gGap) : 0;
                    double gEkstraArka = (grup.Tas.CitaGenisligi > 0 && grup.Plan.Kenar4_Cita) ? (grup.Tas.CitaGenisligi + gGap) : 0;
                    double gEkstraOn = (grup.Tas.CitaGenisligi > 0 && grup.Plan.Kenar2_Cita) ? (grup.Tas.CitaGenisligi + gGap) : 0;

                    double gEn = grup.Tas.OfsetX + grup.Tas.En + grup.Tas.TesterePayi * 2 + gEkstraSag;
                    double gBoy = Math.Abs(grup.Tas.OfsetY) + grup.Tas.Boy + grup.Tas.TesterePayi * 2 + gEkstraArka + gEkstraOn;
                    if (gEn > maxEn) maxEn = gEn;
                    if (gBoy > maxBoy) maxBoy = gBoy;
                }
            }

            double hesaplananEn = maxEn + 10;
            double hesaplananBoy = maxBoy + 10;

            if (hesaplananEn > _tablaEn) _tablaEn = hesaplananEn;
            if (hesaplananBoy > _tablaBoy) _tablaBoy = hesaplananBoy;
        }

        private Label MakeLabel(string text, int x, int y, Font font, Color color)
        {
            return new Label { Text = text, ForeColor = color, Font = font, Location = new Point(x, y + 3), AutoSize = true };
        }

        // ═══════════════════════════════════════
        // KAMERA
        // ═══════════════════════════════════════
        private void KameraPopupAc()
        {
            // Fotoğraf zaten varsa — silip yeniden çekmek ister misin?
            if (_cekilenFoto != null)
            {
                var cevap = MessageBox.Show(
                    Dil.Al("camera_clear") + "?",
                    Dil.Al("camera_btn"),
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap == DialogResult.Yes)
                {
                    _cekilenFoto.Dispose();
                    _cekilenFoto = null;
                    _cizimPanel.Invalidate();
                }
                return;
            }

            // Ayarlardan seçili kamerayı oku
            var ayarlar = AyarYoneticisi.Yukle();
            string seciliMoniker = ayarlar?.SecilenKameraAdi ?? "";

            FilterInfoCollection videoCihazlari;
            try
            {
                videoCihazlari = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                if (videoCihazlari == null || videoCihazlari.Count == 0)
                {
                    MessageBox.Show(Dil.Al("camera_not_found"), Dil.Al("warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Dil.Al("camera_not_found") + "\n" + ex.Message, Dil.Al("warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ayarlarda seçili kamerayı bul, yoksa ilk kamerayı kullan
            string kullanilacakMoniker = videoCihazlari[0].MonikerString;
            for (int i = 0; i < videoCihazlari.Count; i++)
            {
                if (videoCihazlari[i].MonikerString == seciliMoniker)
                {
                    kullanilacakMoniker = seciliMoniker;
                    break;
                }
            }

            // ═══════════════════════════════════════
            // ADIM 1: KAMERA POPUP — FOTOĞRAF ÇEK
            // ═══════════════════════════════════════
            Bitmap cekilenKare = null;

            using (var dlg = new Form())
            {
                dlg.Text = Dil.Al("camera_btn");
                dlg.Size = new Size(680, 540);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.BackColor = Color.FromArgb(25, 25, 30);
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                var picBox = new PictureBox
                {
                    Location = new Point(10, 10),
                    Size = new Size(640, 440),
                    BackColor = Color.Black,
                    SizeMode = PictureBoxSizeMode.Zoom
                };
                dlg.Controls.Add(picBox);

                var btnCek = new Button
                {
                    Text = Dil.Al("camera_capture"),
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    Size = new Size(200, 45),
                    Location = new Point(240, 460),
                    BackColor = Color.FromArgb(40, 167, 69),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnCek.FlatAppearance.BorderSize = 0;
                dlg.Controls.Add(btnCek);

                var btnIptal = new Button
                {
                    Text = Dil.Al("cancel"),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Size = new Size(100, 45),
                    Location = new Point(460, 460),
                    BackColor = Color.FromArgb(108, 117, 125),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnIptal.FlatAppearance.BorderSize = 0;
                btnIptal.Click += (s, e) => { dlg.DialogResult = DialogResult.Cancel; dlg.Close(); };
                dlg.Controls.Add(btnIptal);

                VideoCaptureDevice kamera = null;
                Bitmap sonKare = null;
                object kilit = new object();

                try
                {
                    kamera = new VideoCaptureDevice(kullanilacakMoniker);
                    kamera.NewFrame += (s, ev) =>
                    {
                        lock (kilit)
                        {
                            sonKare?.Dispose();
                            sonKare = (Bitmap)ev.Frame.Clone();
                        }
                        try
                        {
                            if (picBox != null && !picBox.IsDisposed)
                            {
                                picBox.BeginInvoke((Action)(() =>
                                {
                                    if (!picBox.IsDisposed)
                                    {
                                        lock (kilit)
                                        {
                                            if (sonKare != null)
                                            {
                                                picBox.Image?.Dispose();
                                                picBox.Image = (Bitmap)sonKare.Clone();
                                            }
                                        }
                                    }
                                }));
                            }
                        }
                        catch { }
                    };
                    kamera.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(Dil.Al("camera_not_found") + "\n" + ex.Message, Dil.Al("warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                btnCek.Click += (s, e) =>
                {
                    lock (kilit)
                    {
                        if (sonKare != null)
                        {
                            cekilenKare = (Bitmap)sonKare.Clone();
                        }
                    }
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                };

                dlg.FormClosing += (s, e) =>
                {
                    if (kamera != null && kamera.IsRunning)
                    {
                        kamera.SignalToStop();
                    }
                    lock (kilit)
                    {
                        sonKare?.Dispose();
                        sonKare = null;
                    }
                    picBox.Image?.Dispose();
                };

                if (dlg.ShowDialog(this) != DialogResult.OK || cekilenKare == null)
                {
                    cekilenKare?.Dispose();
                    return;
                }
            }

            // ═══════════════════════════════════════
            // ADIM 2: 4 NOKTA SEÇİM POPUP
            // ═══════════════════════════════════════
            StoneSelector selector = new StoneSelector();
            selector.BeginSelection(cekilenKare.Width, cekilenKare.Height);

            using (var secimDlg = new Form())
            {
                secimDlg.Text = Dil.Al("stone_select_corners");
                secimDlg.Size = new Size(900, 700);
                secimDlg.StartPosition = FormStartPosition.CenterParent;
                secimDlg.BackColor = Color.FromArgb(25, 25, 30);
                secimDlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                secimDlg.MaximizeBox = false;
                secimDlg.MinimizeBox = false;

                // Talimat etiketi
                var lblTalimat = new Label
                {
                    Text = Dil.Al("stone_click_corner") + " 1:Sol-Üst (4 " + Dil.Al("remaining") + ")",
                    ForeColor = Color.Yellow,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    Location = new Point(10, 8),
                    AutoSize = true
                };
                secimDlg.Controls.Add(lblTalimat);

                // Fotoğraf gösterim alanı
                var picSecim = new PictureBox
                {
                    Location = new Point(10, 40),
                    Size = new Size(860, 560),
                    BackColor = Color.Black,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = cekilenKare
                };
                secimDlg.Controls.Add(picSecim);

                // Overlay çizimi
                picSecim.Paint += (s, pe) =>
                {
                    if (selector.SelectedCount > 0 && cekilenKare != null)
                    {
                        // PictureBox Zoom modunda ölçek hesapla
                        float imgAspect = (float)cekilenKare.Width / cekilenKare.Height;
                        float boxAspect = (float)picSecim.Width / picSecim.Height;

                        float drawW, drawH, drawX, drawY;
                        if (imgAspect > boxAspect)
                        {
                            drawW = picSecim.Width;
                            drawH = picSecim.Width / imgAspect;
                            drawX = 0;
                            drawY = (picSecim.Height - drawH) / 2f;
                        }
                        else
                        {
                            drawH = picSecim.Height;
                            drawW = picSecim.Height * imgAspect;
                            drawX = (picSecim.Width - drawW) / 2f;
                            drawY = 0;
                        }

                        float scaleX = drawW / cekilenKare.Width;
                        float scaleY = drawH / cekilenKare.Height;

                        // Offset'i transform ile uygula
                        pe.Graphics.TranslateTransform(drawX, drawY);
                        selector.DrawOverlay(pe.Graphics, scaleX, scaleY);
                        pe.Graphics.ResetTransform();
                    }
                };

                // Mouse click ile nokta seçimi
                picSecim.MouseClick += (s, me) =>
                {
                    if (selector.State != StoneSelector.SelectionState.Selecting) return;

                    // PictureBox koordinatlarından orijinal görüntü koordinatlarına dönüştür
                    float imgAspect = (float)cekilenKare.Width / cekilenKare.Height;
                    float boxAspect = (float)picSecim.Width / picSecim.Height;

                    float drawW, drawH, drawX, drawY;
                    if (imgAspect > boxAspect)
                    {
                        drawW = picSecim.Width;
                        drawH = picSecim.Width / imgAspect;
                        drawX = 0;
                        drawY = (picSecim.Height - drawH) / 2f;
                    }
                    else
                    {
                        drawH = picSecim.Height;
                        drawW = picSecim.Height * imgAspect;
                        drawX = (picSecim.Width - drawW) / 2f;
                        drawY = 0;
                    }

                    float imgX = (me.X - drawX) / (drawW / cekilenKare.Width);
                    float imgY = (me.Y - drawY) / (drawH / cekilenKare.Height);

                    // Sınır kontrolü
                    if (imgX < 0 || imgX >= cekilenKare.Width || imgY < 0 || imgY >= cekilenKare.Height) return;

                    selector.AddPoint(new PointF(imgX, imgY));
                    picSecim.Invalidate();

                    // Talimat güncelle
                    string[] labels = { "1:Sol-Üst", "2:Sağ-Üst", "3:Sağ-Alt", "4:Sol-Alt" };
                    int remaining = 4 - selector.SelectedCount;
                    if (selector.State == StoneSelector.SelectionState.Complete)
                    {
                        lblTalimat.Text = Dil.Al("stone_selection_done");
                        lblTalimat.ForeColor = Color.FromArgb(40, 167, 69);

                        // Otomatik olarak ebat dialog'unu aç
                        secimDlg.DialogResult = DialogResult.OK;
                        secimDlg.Close();
                    }
                    else
                    {
                        string nextLabel = labels[selector.SelectedCount];
                        lblTalimat.Text = Dil.Al("stone_click_corner") + " " + nextLabel + " (" + remaining + " " + Dil.Al("remaining") + ")";
                    }
                };

                // Sıfırla butonu
                var btnSifirla = new Button
                {
                    Text = Dil.Al("reset"),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Size = new Size(100, 40),
                    Location = new Point(660, 610),
                    BackColor = Color.FromArgb(220, 53, 69),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnSifirla.FlatAppearance.BorderSize = 0;
                btnSifirla.Click += (s, e) =>
                {
                    selector.Reset();
                    selector.BeginSelection(cekilenKare.Width, cekilenKare.Height);
                    lblTalimat.Text = Dil.Al("stone_click_corner") + " 1:Sol-Üst (4 " + Dil.Al("remaining") + ")";
                    lblTalimat.ForeColor = Color.Yellow;
                    picSecim.Invalidate();
                };
                secimDlg.Controls.Add(btnSifirla);

                // İptal butonu
                var btnSecimIptal = new Button
                {
                    Text = Dil.Al("cancel"),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Size = new Size(100, 40),
                    Location = new Point(770, 610),
                    BackColor = Color.FromArgb(108, 117, 125),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnSecimIptal.FlatAppearance.BorderSize = 0;
                btnSecimIptal.Click += (s, e) => { secimDlg.DialogResult = DialogResult.Cancel; secimDlg.Close(); };
                secimDlg.Controls.Add(btnSecimIptal);

                picSecim.Cursor = Cursors.Cross;

                if (secimDlg.ShowDialog(this) != DialogResult.OK || selector.State != StoneSelector.SelectionState.Complete)
                {
                    cekilenKare.Dispose();
                    return;
                }
            }

            // ═══════════════════════════════════════
            // ADIM 3: TAŞ EBATI DIALOG
            // ═══════════════════════════════════════
            float tasEn = 0, tasBoy = 0;
            using (Form ebatDlg = new Form())
            {
                ebatDlg.Text = Dil.Al("stone_size_title");
                ebatDlg.Size = new Size(340, 220);
                ebatDlg.StartPosition = FormStartPosition.CenterParent;
                ebatDlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                ebatDlg.MaximizeBox = false;
                ebatDlg.MinimizeBox = false;
                ebatDlg.BackColor = Color.FromArgb(30, 30, 30);

                var lblEn = new Label { Text = Dil.Al("stone_width_mm"), ForeColor = Color.White, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
                var txtEn = new TextBox { Text = "", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(190, 16), Size = new Size(110, 35), BackColor = Color.FromArgb(50, 50, 50), ForeColor = Color.White };
                var lblBoy = new Label { Text = Dil.Al("stone_height_mm"), ForeColor = Color.White, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Location = new Point(20, 65), AutoSize = true };
                var txtBoy = new TextBox { Text = "", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(190, 61), Size = new Size(110, 35), BackColor = Color.FromArgb(50, 50, 50), ForeColor = Color.White };
                var btnOk = new Button { Text = Dil.Al("apply_btn"), Font = new Font("Segoe UI", 12F, FontStyle.Bold), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(280, 45), Location = new Point(20, 115), DialogResult = DialogResult.OK };
                btnOk.FlatAppearance.BorderSize = 0;

                ebatDlg.Controls.AddRange(new Control[] { lblEn, txtEn, lblBoy, txtBoy, btnOk });
                ebatDlg.AcceptButton = btnOk;
                txtEn.Focus();

                if (ebatDlg.ShowDialog(this) != DialogResult.OK)
                {
                    cekilenKare.Dispose();
                    return;
                }

                if (!float.TryParse(txtEn.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out tasEn) ||
                    !float.TryParse(txtBoy.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out tasBoy) ||
                    tasEn <= 0 || tasBoy <= 0)
                {
                    MessageBox.Show(Dil.Al("invalid_size"), Dil.Al("warning"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cekilenKare.Dispose();
                    return;
                }
            }

            // ═══════════════════════════════════════
            // ADIM 4: KIRP + MASKELE
            // ═══════════════════════════════════════
            float physW, physH;
            Bitmap croppedStone = selector.GetCroppedStoneImage(cekilenKare, tasEn, tasBoy, out physW, out physH);

            if (croppedStone == null)
            {
                MessageBox.Show(Dil.Al("stone_crop_failed"), Dil.Al("warning"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                cekilenKare.Dispose();
                return;
            }

            // Eski fotoğrafı temizle, maskelenmiş fotoğrafı koy
            _cekilenFoto?.Dispose();
            _cekilenFoto = croppedStone;
            cekilenKare.Dispose();

            // Tabla boyutlarını güncelle
            _tablaEn = physW;
            _tablaBoy = physH;
            _txtTablaEn.Text = physW.ToString("F0");
            _txtTablaBoy.Text = physH.ToString("F0");

            _cizimPanel.Invalidate();
        }

        private void YerlestirmeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _cekilenFoto?.Dispose();
            _cekilenFoto = null;
        }

        private TextBox MakeTextBox(string text, int x, int y, int w, Font font, Color? foreColor = null)
        {
            return new TextBox
            {
                Text = text,
                Location = new Point(x, y),
                Width = w,
                Font = font,
                BackColor = Color.FromArgb(52, 58, 64),
                ForeColor = foreColor ?? Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }
    }

    internal class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
        }
    }
}
