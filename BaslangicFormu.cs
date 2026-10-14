using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace EVYELI4TARAFADA
{
    /// <summary>
    /// Modern açılış formu - Mod seçimi (Tekli / Çoklu Kesim)
    /// </summary>
    public class BaslangicFormu : Form
    {
        private MakineAyarlari _ayarlar;

        // Animasyon için timer
        private System.Windows.Forms.Timer _animTimer;
        private float _gradientAngle = 0;

        // Kartlar
        private Panel _kartTekli;
        private Panel _kartCoklu;

        // Sürükleme
        private bool _dragging = false;
        private Point _dragStart;

        public BaslangicFormu()
        {
            _ayarlar = AyarYoneticisi.Yukle() ?? new MakineAyarlari();
            // Dil ayarını yükle
            Dil.AktifDil = Dil.DilKodundanEnum(_ayarlar.Dil);
            InitializeUI();

            // Gradient animasyonu
            _animTimer = new System.Windows.Forms.Timer();
            _animTimer.Interval = 50;
            _animTimer.Tick += (s, e) => { _gradientAngle = (_gradientAngle + 0.5f) % 360; this.Invalidate(); };
            _animTimer.Start();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _animTimer?.Stop();
            _animTimer?.Dispose();
            base.OnFormClosed(e);
        }

        private void InitializeUI()
        {
            // === FORM AYARLARI ===
            this.Text = Dil.Al("app_title");
            this.Size = new Size(760, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(18, 18, 24);

            // === ÜST BAR (Sürükleme + Kapatma) ===
            Panel ustBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.FromArgb(12, 12, 18)
            };
            ustBar.MouseDown += UstBar_MouseDown;
            ustBar.MouseMove += UstBar_MouseMove;
            ustBar.MouseUp += UstBar_MouseUp;
            this.Controls.Add(ustBar);

            // Başlık
            Label lblBaslik = new Label
            {
                Text = Dil.Al("app_title"),
                ForeColor = Color.FromArgb(200, 200, 210),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 10)
            };
            ustBar.Controls.Add(lblBaslik);

            // Kapatma butonu
            Button btnKapat = new Button
            {
                Text = "✕",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Size = new Size(46, 40),
                Location = new Point(this.Width - 46, 0),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(160, 160, 170),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 53, 69);
            btnKapat.Click += (s, e) => Application.Exit();
            ustBar.Controls.Add(btnKapat);

            // === DİL SEÇİM BUTONLARI ===
            string[] dilKodlari = { "tr", "en", "sq", "mk" };
            string[] dilEtiketleri = { "🇹🇷 TR", "🇬🇧 EN", "🇦🇱 SQ", "🇲🇰 MK" };
            for (int i = 0; i < dilKodlari.Length; i++)
            {
                int idx = i;
                Button btnDil = new Button
                {
                    Text = dilEtiketleri[i],
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    Size = new Size(58, 30),
                    Location = new Point(this.Width - 300 + i * 62, 5),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Dil.DilKoduStr() == dilKodlari[i] ? Color.FromArgb(13, 110, 253) : Color.FromArgb(40, 40, 50),
                    ForeColor = Color.White,
                    Cursor = Cursors.Hand,
                    TabStop = false
                };
                btnDil.FlatAppearance.BorderSize = 0;
                btnDil.Click += (s, e) =>
                {
                    Dil.AktifDil = Dil.DilKodundanEnum(dilKodlari[idx]);
                    _ayarlar.Dil = dilKodlari[idx];
                    AyarYoneticisi.Kaydet(_ayarlar);
                    Application.Restart();
                };
                ustBar.Controls.Add(btnDil);
            }

            // === ANA İÇERİK PANELİ ===
            Panel anaPanel = new Panel
            {
                Location = new Point(0, 40),
                Size = new Size(this.Width, this.Height - 40),
                BackColor = Color.Transparent
            };
            this.Controls.Add(anaPanel);

            // === BAŞLIK ALANI ===
            Label lblAnaBaslik = new Label
            {
                Text = Dil.Al("cnc_marble_system"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                AutoSize = false,
                Size = new Size(760, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 20),
                BackColor = Color.Transparent
            };
            anaPanel.Controls.Add(lblAnaBaslik);

            Label lblAltBaslik = new Label
            {
                Text = Dil.Al("select_mode"),
                ForeColor = Color.FromArgb(140, 140, 160),
                Font = new Font("Segoe UI", 10F),
                AutoSize = false,
                Size = new Size(760, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 62),
                BackColor = Color.Transparent
            };
            anaPanel.Controls.Add(lblAltBaslik);

            // === MOD KARTLARI ===
            int kartW = 300, kartH = 220;
            int kartY = 105;
            int bosluk = 40;
            int solX = (760 - (kartW * 2 + bosluk)) / 2;

            // --- TEKLİ KESİM KARTI ---
            _kartTekli = KartOlustur(
                solX, kartY, kartW, kartH,
                "🔲", Dil.Al("single_cut"),
                Dil.Al("single_desc"),
                Color.FromArgb(13, 110, 253),   // Mavi vurgu
                Color.FromArgb(30, 35, 55),     // Kart arka plan
                () => TekliModBaslat()
            );
            anaPanel.Controls.Add(_kartTekli);

            // --- ÇOKLU KESİM KARTI ---
            _kartCoklu = KartOlustur(
                solX + kartW + bosluk, kartY, kartW, kartH,
                "📋", Dil.Al("multi_cut"),
                Dil.Al("multi_desc"),
                Color.FromArgb(111, 66, 193),   // Mor vurgu
                Color.FromArgb(30, 30, 50),     // Kart arka plan
                () => CokluModBaslat()
            );
            anaPanel.Controls.Add(_kartCoklu);

            // === ALT BUTON ÇUBUĞU ===
            int altY = kartY + kartH + 35;

            // Geçmiş butonu
            Button btnGecmis = AltButonOlustur(Dil.Al("history"), 180, altY, 120, 42,
                Color.FromArgb(52, 58, 64), Color.White);
            btnGecmis.Click += BtnGecmis_Click;
            anaPanel.Controls.Add(btnGecmis);

            // Ayarlar butonu
            Button btnAyarlar = AltButonOlustur(Dil.Al("settings"), 320, altY, 120, 42,
                Color.FromArgb(52, 58, 64), Color.White);
            btnAyarlar.Click += BtnAyarlar_Click;
            anaPanel.Controls.Add(btnAyarlar);

            // Çıkış butonu
            Button btnCikis = AltButonOlustur(Dil.Al("exit"), 460, altY, 120, 42,
                Color.FromArgb(60, 30, 30), Color.FromArgb(220, 100, 100));
            btnCikis.Click += (s, e) => Application.Exit();
            anaPanel.Controls.Add(btnCikis);

            // Versiyon etiketi
            Label lblVer = new Label
            {
                Text = Dil.Al("version_info"),
                ForeColor = Color.FromArgb(80, 80, 100),
                Font = new Font("Segoe UI", 8F),
                AutoSize = false,
                Size = new Size(760, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, altY + 55),
                BackColor = Color.Transparent
            };
            anaPanel.Controls.Add(lblVer);
        }

        // === KART FABRİKASI ===
        private Panel KartOlustur(int x, int y, int w, int h,
            string ikon, string baslik, string aciklama,
            Color vurguRenk, Color arkaPlan, Action tikAction)
        {
            Panel kart = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = arkaPlan,
                Cursor = Cursors.Hand
            };

            // Üst çizgi (vurgu renk)
            Panel ustCizgi = new Panel
            {
                Dock = DockStyle.Top,
                Height = 3,
                BackColor = vurguRenk
            };
            kart.Controls.Add(ustCizgi);

            // İkon
            Label lblIkon = new Label
            {
                Text = ikon,
                Font = new Font("Segoe UI", 32F),
                ForeColor = vurguRenk,
                AutoSize = false,
                Size = new Size(w, 55),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 15),
                BackColor = Color.Transparent
            };
            kart.Controls.Add(lblIkon);

            // Başlık
            Label lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(w, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 75),
                BackColor = Color.Transparent
            };
            kart.Controls.Add(lblBaslik);

            // Açıklama
            Label lblAciklama = new Label
            {
                Text = aciklama,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(160, 160, 175),
                AutoSize = false,
                Size = new Size(w - 30, 65),
                TextAlign = ContentAlignment.TopCenter,
                Location = new Point(15, 112),
                BackColor = Color.Transparent
            };
            kart.Controls.Add(lblAciklama);

            // Alt ok/işaret
            Label lblOk = new Label
            {
                Text = Dil.Al("start"),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = vurguRenk,
                AutoSize = false,
                Size = new Size(w, 25),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, h - 35),
                BackColor = Color.Transparent
            };
            kart.Controls.Add(lblOk);

            // Hover efektleri - tüm child kontrollere de bağla
            Color normalBg = arkaPlan;
            Color hoverBg = Color.FromArgb(
                Math.Min(arkaPlan.R + 15, 255),
                Math.Min(arkaPlan.G + 15, 255),
                Math.Min(arkaPlan.B + 20, 255));

            EventHandler mouseEnter = (s, e) => { kart.BackColor = hoverBg; };
            EventHandler mouseLeave = (s, e) => { kart.BackColor = normalBg; };
            EventHandler tikHandler = (s, e) => tikAction();

            kart.MouseEnter += mouseEnter;
            kart.MouseLeave += mouseLeave;
            kart.Click += tikHandler;

            foreach (Control child in kart.Controls)
            {
                child.MouseEnter += mouseEnter;
                child.MouseLeave += mouseLeave;
                child.Click += tikHandler;
            }

            // Rounded corners (kart kenarları)
            kart.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.FromArgb(50, vurguRenk.R, vurguRenk.G, vurguRenk.B), 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, kart.Width - 1, kart.Height - 1);
                }
            };

            return kart;
        }

        // === ALT BUTON FABRİKASI ===
        private Button AltButonOlustur(string text, int x, int y, int w, int h,
            Color bg, Color fg)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Size = new Size(w, h),
                Location = new Point(x, y),
                BackColor = bg,
                ForeColor = fg,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(
                Math.Min(bg.R + 25, 255),
                Math.Min(bg.G + 25, 255),
                Math.Min(bg.B + 25, 255));
            return btn;
        }

        // === GRADIENT ARKA PLAN ===
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(18, 18, 28),
                Color.FromArgb(25, 20, 40),
                _gradientAngle))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        // === MOD BAŞLATMA ===
        private void TekliModBaslat()
        {
            _animTimer?.Stop();
            this.Hide();

            var form1 = new Form1();
            form1.FormClosed += (s, e) =>
            {
                // Form1 kapandığında uygulamayı kapat (G-Code üretildiyse zaten Application.Exit çağrılıyor)
                // Eğer iptal edildiyse başlangıç formuna dön
                if (!form1.IsDisposed)
                    form1.Dispose();

                if (Application.OpenForms.Count > 0)
                {
                    this.Show();
                    _animTimer?.Start();
                }
            };
            form1.Show();
        }

        private void CokluModBaslat()
        {
            _animTimer?.Stop();

            // Ayarları tazele
            _ayarlar = AyarYoneticisi.Yukle() ?? new MakineAyarlari();

            this.Hide();

            var cokluForm = new CokluTezgahForm(_ayarlar);
            cokluForm.FormClosed += (s, e) =>
            {
                if (cokluForm.DialogResult == DialogResult.OK && cokluForm.Sonuc != null)
                {
                    // G-Code üret ve çık
                    try
                    {
                        KesimMotoru motor = new KesimMotoru(_ayarlar);
                        string dosyaAdi = "GELİSİMOTOMASYON.txt";
                        motor.CokluGCodeOlustur(cokluForm.Sonuc, dosyaAdi);

                        try
                        {
                            foreach (var grup in cokluForm.Sonuc.Gruplar)
                                KesimGecmisiYonetici.KesimKaydet(grup.Tas, grup.Plan, dosyaAdi);
                        }
                        catch { }

                        MessageBox.Show(
                            Dil.Al("gcode_success", cokluForm.Sonuc.Gruplar.Count),
                            Dil.Al("multi_cut_done"),
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Application.Exit();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(Dil.Al("gcode_error") + ex.Message, Dil.Al("warning"));
                        this.Show();
                        _animTimer?.Start();
                    }
                }
                else
                {
                    // İptal → Başlangıç formuna dön
                    this.Show();
                    _animTimer?.Start();
                }

                cokluForm.Dispose();
            };

            cokluForm.Show();
        }

        // === GEÇMİŞ ===
        private void BtnGecmis_Click(object sender, EventArgs e)
        {
            using (var gecmisForm = new KesimGecmisiForm())
            {
                if (gecmisForm.ShowDialog() == DialogResult.OK && gecmisForm.SecilenKayit != null)
                {
                    // Geçmişten seçilen kayıtla tekli moda geç
                    _animTimer?.Stop();
                    this.Hide();

                    var form1 = new Form1();
                    form1.FormClosed += (s2, e2) =>
                    {
                        if (!form1.IsDisposed) form1.Dispose();
                        if (Application.OpenForms.Count > 0)
                        {
                            this.Show();
                            _animTimer?.Start();
                        }
                    };
                    form1.Show();

                    // Geçmiş verileri Form yüklendikten sonra doldurmak lazım
                    // Form1'in Load event'i çalıştıktan sonra verileri set et
                    form1.Shown += (s2, e2) =>
                    {
                        GecmisVerileriniDoldur(form1, gecmisForm.SecilenKayit);
                    };
                }
            }
        }

        private void GecmisVerileriniDoldur(Form1 form, KesimKaydi kayit)
        {
            // Form1'deki public kontrollere erişim
            // Not: Bu doğrudan erişim gerektirir, Form1'in kontrollerini kullanarak
            try
            {
                // Form1'deki BtnGecmis_Click mantığını simüle et
                // Form1 zaten kendi geçmiş butonuyla bu işlemi yapıyor
                // Kullanıcı Form1 açıldığında geçmiş butonunu tekrar kullanabilir
                MessageBox.Show(
                    Dil.Al("history_selected", kayit.TasEn, kayit.TasBoy),
                    Dil.Al("history"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch { }
        }

        // === AYARLAR ===
        private void BtnAyarlar_Click(object sender, EventArgs e)
        {
            // Şifre kontrolü
            using (Form sifreForm = new Form())
            {
                sifreForm.Text = Dil.Al("settings_password_title");
                sifreForm.Size = new Size(320, 170);
                sifreForm.StartPosition = FormStartPosition.CenterParent;
                sifreForm.BackColor = Color.FromArgb(25, 25, 30);
                sifreForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                sifreForm.MaximizeBox = false;
                sifreForm.MinimizeBox = false;

                Label lbl = new Label
                {
                    Text = Dil.Al("password"),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Location = new Point(20, 25),
                    AutoSize = true
                };
                sifreForm.Controls.Add(lbl);

                TextBox txtSifre = new TextBox
                {
                    Location = new Point(80, 22),
                    Width = 180,
                    Font = new Font("Segoe UI", 11F),
                    BackColor = Color.FromArgb(52, 58, 64),
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    PasswordChar = '●'
                };
                sifreForm.Controls.Add(txtSifre);

                Button btnGiris = new Button
                {
                    Text = Dil.Al("login"),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Size = new Size(240, 40),
                    Location = new Point(40, 70),
                    BackColor = Color.FromArgb(13, 110, 253),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnGiris.FlatAppearance.BorderSize = 0;
                btnGiris.Click += (s2, e2) =>
                {
                    if (txtSifre.Text == "1234")
                    {
                        sifreForm.DialogResult = DialogResult.OK;
                        sifreForm.Close();
                    }
                    else
                    {
                        MessageBox.Show(Dil.Al("wrong_password"), Dil.Al("warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };
                sifreForm.Controls.Add(btnGiris);
                sifreForm.AcceptButton = btnGiris;
                txtSifre.Focus();

                if (sifreForm.ShowDialog() == DialogResult.OK)
                {
                    AyarlarForm ayarFormu = new AyarlarForm();
                    ayarFormu.ShowDialog();

                    // Ayarları tazele
                    _ayarlar = AyarYoneticisi.Yukle() ?? new MakineAyarlari();
                }
            }
        }

        // === SÜRÜKLEME ===
        private void UstBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _dragging = true;
                _dragStart = e.Location;
            }
        }

        private void UstBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (_dragging)
            {
                this.Location = new Point(
                    this.Location.X + e.X - _dragStart.X,
                    this.Location.Y + e.Y - _dragStart.Y);
            }
        }

        private void UstBar_MouseUp(object sender, MouseEventArgs e)
        {
            _dragging = false;
        }
    }
}
