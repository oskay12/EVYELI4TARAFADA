using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Drawing;

namespace EVYELI4TARAFADA
{
    public partial class Form1 : Form
    {
        private MakineAyarlari _ayarlar;
        private List<EvyeBilgisi> _aktifEvyeler = new List<EvyeBilgisi>();
        private Button btnGecmis;
        private Button btnCokluKesim;

        // --- DİNAMİK KONTROLLER (Damar Takibi) ---
        private CheckBox chkDamarSol;
        private CheckBox chkDamarOn;
        private CheckBox chkDamarSag;
        private CheckBox chkDamarArka;
        private RotatedLabel labelSol;
        private RotatedLabel labelSag;

        // --- YENİ EKLENEN KONTROLLER (Sıra ve İptal) ---
        // SiraSecimForm'a tasinmistir.

        public Form1()
        {
            InitializeComponent();

            // --- GEÇMİŞ BUTONU EKLE (Kapatma butonunun soluna) ---
            btnGecmis = new Button();
            btnGecmis.Text = "📁";
            btnGecmis.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGecmis.BackColor = Color.FromArgb(13, 110, 253);
            btnGecmis.ForeColor = Color.White;
            btnGecmis.FlatStyle = FlatStyle.Flat;
            btnGecmis.FlatAppearance.BorderSize = 0;
            btnGecmis.Size = new Size(56, 32);
            btnGecmis.Location = new Point(button3.Location.X - 60, 0);
            btnGecmis.Cursor = Cursors.Hand;
            btnGecmis.Click += BtnGecmis_Click;
            panel1.Controls.Add(btnGecmis);

            // --- ÇOKLU KESİM BUTONU ---
            btnCokluKesim = new Button();
            btnCokluKesim.Text = "📋 Çoklu";
            btnCokluKesim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCokluKesim.BackColor = Color.FromArgb(111, 66, 193);
            btnCokluKesim.ForeColor = Color.White;
            btnCokluKesim.FlatStyle = FlatStyle.Flat;
            btnCokluKesim.FlatAppearance.BorderSize = 0;
            btnCokluKesim.Size = new Size(80, 32);
            btnCokluKesim.Location = new Point(btnGecmis.Location.X - 88, 0);
            btnCokluKesim.Cursor = Cursors.Hand;
            btnCokluKesim.Click += BtnCokluKesim_Click;
            panel1.Controls.Add(btnCokluKesim);

            // --- 1. SOL ETİKET (DİKEY) ---
            labelSol = new RotatedLabel();
            // Label'a tıklayınca checkbox mantığı çalışsın
            labelSol.Click += (s, e) => RenkDegistir(checkBox1, cb1, labelSol);
            AyarlarVeYerlestir(labelSol, cb1, "Açılı Kesim", -90);

            // --- 2. SAĞ ETİKET (DİKEY) ---
            labelSag = new RotatedLabel();
            labelSag.Click += (s, e) => RenkDegistir(checkBox3, cb3, labelSag);
            AyarlarVeYerlestir(labelSag, cb3, "Açılı Kesim", 90);

            // --- 3. ÖN VE ARKA (YATAY) ---
            // label21 ve label23 zaten Designer'da var, sadece ayar çekiyoruz
            label21.Click += (s, e) => RenkDegistir(checkBox2, cb2, label21);
            YatayEtiketiHizala(label21, cb2, "Açılı Kesim");

            label23.Click += (s, e) => RenkDegistir(checkBox4, cb4, label23);
            YatayEtiketiHizala(label23, cb4, "Açılı Kesim");

            // --- 4. KRİTİK NOKTA: EN SONDA BU FONKSİYONU ÇAĞIRIN ---
            VarsayilanGorselleriYukle();
        }
        private void VarsayilanGorselleriYukle()
        {
            Color yesilRenk = Color.FromArgb(40, 167, 69);

            // Checkbox'ların mantıksal olarak seçili olduğundan emin ol
            checkBox1.Checked = true;
            checkBox2.Checked = true;
            checkBox3.Checked = true;
            checkBox4.Checked = true;

            // --- SOL TARAF ---
            cb1.BackColor = yesilRenk;
            labelSol.BackColor = yesilRenk;
            labelSol.Text = "Açılı Kesim";

            // --- ÖN TARAF ---
            cb2.BackColor = yesilRenk;
            label21.BackColor = yesilRenk;
            label21.Text = "Açılı Kesim";

            // --- SAĞ TARAF ---
            cb3.BackColor = yesilRenk;
            labelSag.BackColor = yesilRenk;
            labelSag.Text = "Açılı Kesim";

            // --- ARKA TARAF ---
            cb4.BackColor = yesilRenk;
            label23.BackColor = yesilRenk;
            label23.Text = "Açılı Kesim";
        }
        private void AyarlarVeYerlestir(RotatedLabel lbl, Button hedefButon, string yazi, float aci)
        {
            lbl.Text = yazi;
            lbl.Angle = aci;
            lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl.ForeColor = Color.White;

            // Başlangıç rengi YEŞİL olsun
            lbl.BackColor = Color.FromArgb(40, 167, 69);

            // Boyut ve Konum
            lbl.Size = new Size(35, hedefButon.Height);
            int x = hedefButon.Location.X + (hedefButon.Width / 2) - (lbl.Width / 2);
            int y = hedefButon.Location.Y;
            lbl.Location = new Point(x, y);

            this.Controls.Add(lbl);
            lbl.BringToFront();
        }

        private void YatayEtiketiHizala(Label lbl, Button hedefButon, string yazi)
        {
            if (lbl == null) return;

            lbl.Text = yazi;
            lbl.AutoSize = false;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Başlangıç rengi YEŞİL olsun
            lbl.BackColor = Color.FromArgb(40, 167, 69);

            lbl.Size = new Size(hedefButon.Width, 30);
            int x = hedefButon.Location.X;
            int y = hedefButon.Location.Y + (hedefButon.Height / 2) - (lbl.Height / 2);

            lbl.Location = new Point(x, y);
            lbl.BringToFront();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // İlk açılışta ayarları yükle
            _ayarlar = AyarYoneticisi.Yukle() ?? new MakineAyarlari();

            GorselGuncelle();
            DamarTakibiKontrolleriniEkle();
        }

        private void GorselGuncelle()
        {
            // Başlık güncellemesi
            string frezeDurumu = _ayarlar.FrezeModuAktif ? "FREZE AKTİF" : "SADECE TESTERE";
            this.Text = $"CNC Mermer ({frezeDurumu}) - Testere: {_ayarlar.TestereCapi}mm";

            // TextBox varsayılanları (Boşsa doldur)
            if (string.IsNullOrEmpty(testereHizi.Text)) testereHizi.Text = _ayarlar.DevirHizi.ToString();
            if (string.IsNullOrEmpty(ilerlemeHizi.Text)) ilerlemeHizi.Text = _ayarlar.IlerlemeHizi.ToString();
            if (string.IsNullOrEmpty(dalmaHizi.Text)) dalmaHizi.Text = _ayarlar.DalmaHizi.ToString();
            if (string.IsNullOrEmpty(testerecap.Text)) testerecap.Text = _ayarlar.TestereCapi.ToString();

            // Geçici Ofset Kutuları
            if (string.IsNullOrEmpty(yuzSeksenZsifir.Text)) yuzSeksenZsifir.Text = "40";
            if (string.IsNullOrEmpty(zKacikligi.Text)) zKacikligi.Text = "0";
            if (string.IsNullOrEmpty(xyKacikligi.Text)) xyKacikligi.Text = "0";
        }

        // --- GİZLİ KISAYOL YAKALAMA (Freze Aç/Kapa) ---
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // CTRL + SHIFT + ALT + 1 -> KAPAT
            if (keyData == (Keys.Control | Keys.Shift | Keys.Alt | Keys.D1))
            {
                if (!_ayarlar.FrezeModuAktif) return true; // Zaten kapalı

                _ayarlar.FrezeModuAktif = false;
                AyarYoneticisi.Kaydet(_ayarlar);
                GorselGuncelle();
                MessageBox.Show("Freze Modu KAPATILDI.", "Sistem Ayarı");
                return true;
            }
            // CTRL + SHIFT + ALT + 2 -> AÇ
            if (keyData == (Keys.Control | Keys.Shift | Keys.Alt | Keys.D2))
            {
                if (_ayarlar.FrezeModuAktif) return true; // Zaten açık

                _ayarlar.FrezeModuAktif = true;
                AyarYoneticisi.Kaydet(_ayarlar);
                GorselGuncelle();
                MessageBox.Show("Freze Modu AÇILDI.", "Sistem Ayarı");
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // --- SiraVeIptalKontrolleriniEkle kaldirildi (Yeni pop-up forma tasindi) ---

        private void DamarTakibiKontrolleriniEkle()
        {
            // --- YARDIMCI FONKSİYON: YATAY (Ön/Arka) ---
            CheckBox YatayDamarYap(string isim, int x, int y)
            {
                CheckBox chk = new CheckBox();
                chk.Name = isim;
                chk.Text = "ÇITA";
                chk.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                chk.ForeColor = Color.White;
                chk.BackColor = Color.FromArgb(52, 58, 64);
                chk.Appearance = Appearance.Button;
                chk.FlatStyle = FlatStyle.Flat;
                chk.FlatAppearance.BorderColor = Color.FromArgb(13, 202, 240);
                chk.FlatAppearance.CheckedBackColor = Color.FromArgb(13, 110, 253);
                chk.AutoSize = false;
                chk.Size = new Size(50, 22); // Yatay boyut
                chk.TextAlign = ContentAlignment.MiddleCenter;
                chk.Cursor = Cursors.Hand;
                chk.Location = new Point(x, y);
                this.Controls.Add(chk);
                chk.BringToFront();
                return chk;
            }

            // --- YARDIMCI FONKSİYON: DİKEY (Sol/Sağ) ---
            CheckBox DikeyDamarYap(string isim, int x, int y, float aci)
            {
                RotatedCheckBox chk = new RotatedCheckBox();
                chk.Name = isim;
                chk.Text = "ÇITA";
                chk.Angle = aci; // Açı parametresi
                chk.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                chk.Cursor = Cursors.Hand;

                // Boyutları TERS çeviriyoruz (Genişlik dar, Yükseklik uzun)
                chk.Size = new Size(22, 50);

                // Konum hesaplarken dikey ortalamayı düzeltmek için
                chk.Location = new Point(x, y); // Merkezi çağıran yerde ayarlayacağız

                this.Controls.Add(chk);
                chk.BringToFront();
                return chk;
            }

            // --- SOL KUTU (DİKEY) ---
            // cb1'in hemen soluna, dikey ortalı
            int solX = cb1.Location.X - 35; // Biraz sola kaydır
            int solY = cb1.Location.Y + (cb1.Height / 2) - 25; // Yüksekliğin yarısı kadar yukarı al
            chkDamarSol = DikeyDamarYap("chkDamarSol", solX, solY, -90); // -90: Aşağıdan yukarı

            // --- SAĞ KUTU (DİKEY) ---
            // cb3'ün sağına
            int sagX = cb3.Location.X + cb3.Width + 15;
            int sagY = cb3.Location.Y + (cb3.Height / 2) - 25;
            chkDamarSag = DikeyDamarYap("chkDamarSag", sagX, sagY, 90);  // 90: Yukarıdan aşağı

            // --- ÖN KUTU (YATAY - STANDART) ---
            chkDamarOn = YatayDamarYap("chkDamarOn", cb2.Location.X + (cb2.Width / 2) - 25, cb2.Location.Y + 25);

            // --- ARKA KUTU (YATAY - STANDART) ---
            chkDamarArka = YatayDamarYap("chkDamarArka", cb4.Location.X + (cb4.Width / 2) - 25, cb4.Location.Y - 25);
        }
        // --- G-CODE OLUŞTURMA (KRİTİK BUTON) ---
        private void button21_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. ADIM: DİSKTEN EN GÜNCEL AYARLARI ZORLA YÜKLE (Restart sorununu çözer)
                _ayarlar = AyarYoneticisi.Yukle() ?? new MakineAyarlari();

                // 2. ADIM: EKRANDAKİ GEÇİCİ DEĞERLERİ AYARLARA İŞLE
                EkrannVerileriniAyarlaraIsle();

                // 3. ADIM: TAŞ VE KESİM BİLGİLERİNİ HAZIRLA
                TasBilgisi tas = VerileriOkuyanFonksiyon();
                tas.Evyeler = _aktifEvyeler;

                // 3.5. ADIM: PLAKA YERLEŞTİRME ÖNİZLEME
                KesimPlani baslangicPlani = new KesimPlani
                {
                    Kenar1_45Derece = checkBox1.Checked,
                    Kenar2_45Derece = checkBox2.Checked,
                    Kenar3_45Derece = checkBox3.Checked,
                    Kenar4_45Derece = checkBox4.Checked,

                    Kenar1_Cita = chkDamarSol.Checked,
                    Kenar2_Cita = chkDamarOn.Checked,
                    Kenar3_Cita = chkDamarSag.Checked,
                    Kenar4_Cita = chkDamarArka.Checked,

                    // Kullanıcının seçeceği varsayılan yapı
                    Sol_Kesilecek = true, Sol_Sira = 1,
                    On_Kesilecek = true, On_Sira = 2,
                    Sag_Kesilecek = true, Sag_Sira = 3,
                    Arka_Kesilecek = true, Arka_Sira = 4,

                    Evye_Kesilecek = true, Evye_Sira = 5
                };

                // 4. ADIM: PLAKA YERLEŞTİRME ÖNİZLEME
                using (YerlestirmeForm yerForm = new YerlestirmeForm(tas, baslangicPlani))
                {
                    if (yerForm.ShowDialog() == DialogResult.OK)
                    {
                        tas.OfsetX = yerForm.SonOfsetX;
                        tas.OfsetY = yerForm.SonOfsetY;
                        tas.DondurmeAcisi = yerForm.SonAci;
                        tas.DondurmeMerkeziX = yerForm.SonMerkezX;
                        tas.DondurmeMerkeziY = yerForm.SonMerkezY;
                    }
                    else
                    {
                        MessageBox.Show("Yerleştirme iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                // 5. ADIM: POPUP FORM İLE SIRAYI AL VE MOTORU BAŞLAT
                using (SiraSecimForm siraForm = new SiraSecimForm(tas, baslangicPlani))
                {
                    if (siraForm.ShowDialog() == DialogResult.OK)
                    {
                        KesimPlani nihaiPlan = siraForm.OlusturulanPlan;

                        KesimMotoru motor = new KesimMotoru(_ayarlar);
                        string dosyaAdi = "GELİSİMOTOMASYON.txt";

                        motor.GCodeDosyasiOlustur(tas, nihaiPlan, dosyaAdi);

                        try { KesimGecmisiYonetici.KesimKaydet(tas, nihaiPlan, dosyaAdi); }
                        catch { /* Geçmiş kayıt hatası sessiz geç */ }

                        Application.Exit();
                    }
                    else
                    {
                        MessageBox.Show("Üretim iptal edildi. Kesim Sırası seçilmedi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EkrannVerileriniAyarlaraIsle()
        {
            // Ana ekrandaki kutulardan değerleri okuyup _ayarlar nesnesini günceller
            if (double.TryParse(testereHizi.Text, out double devir)) _ayarlar.DevirHizi = devir;
            if (double.TryParse(ilerlemeHizi.Text, out double ilerleme)) _ayarlar.IlerlemeHizi = ilerleme;
            if (double.TryParse(dalmaHizi.Text, out double dalma)) _ayarlar.DalmaHizi = dalma;
            if (double.TryParse(testerecap.Text, out double cap)) _ayarlar.TestereCapi = cap;

            // Ofset Hesaplamaları (Geçici kaçıklık düzeltmeleri)
            var teorik = KinematikHesaplayici.OfsetleriHesapla(_ayarlar,Convert.ToDouble(realstone.Text));

            if (double.TryParse(zKacikligi.Text, out double manuelZ) && manuelZ != 0)
            {
                // Z Kaçıklığı girildiyse tüm Z ofsetlerini buna eşitle
                double farkZ = manuelZ - teorik.Z_Kaymasi;
                _ayarlar.Kalibrasyon.On_Z_Farki = farkZ;
                _ayarlar.Kalibrasyon.Arka_Z_Farki = farkZ;
                _ayarlar.Kalibrasyon.Sag_Z_Farki = farkZ;
                _ayarlar.Kalibrasyon.Sol_Z_Farki = farkZ;
            }

            if (double.TryParse(xyKacikligi.Text, out double manuelXY) && manuelXY != 0)
            {
                // XY Kaçıklığı girildiyse tüm XY ofsetlerini buna eşitle
                double farkXY = manuelXY - teorik.X_Kaymasi;
                _ayarlar.Kalibrasyon.On_Kaciklik_Farki = farkXY;
                _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki = farkXY;
                _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki = farkXY;
                _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki = farkXY;
            }

            // Ekstra manuel ofsetler (altkacik, ustkacik vs.)
            if (double.TryParse(altkacik.Text, out double altK)) _ayarlar.Kalibrasyon.On_Kaciklik_Farki += altK;
            if (double.TryParse(ustkacik.Text, out double ustK)) _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki += ustK;
            if (double.TryParse(solkacik.Text, out double solK)) _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki += solK;
            if (double.TryParse(sagkacik.Text, out double sagK)) _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki += sagK;
        }

        private TasBilgisi VerileriOkuyanFonksiyon()
        {
            TasBilgisi t = new TasBilgisi();
            t.En = SayiAl(tasEnA.Text, "Taş Eni");
            t.Boy = SayiAl(tasBoyB.Text, "Taş Boyu");

            double pay = SayiAl(testerePayi.Text, "Testere Payı");
            t.TesterePayi = (pay == 0) ? 3.5 : pay;

            double zRef = SayiAl(tasKalinligi.Text, "Z Referans");
            t.TablaReferansMesafesi = (zRef == 0) ? 40 : zRef;

            t.DalmaMiktari = _ayarlar.DalmaMiktari;
            t.GercekKalinlik = SayiAl(realstone.Text, "Taşın Gerçek Kalınlığı");
            t.CitaGenisligi = SayiAl(txtCitaGenislik.Text);

            return t;
        }

        private double SayiAl(string text, string alanAdi = "Değer")
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            // Kültür bağımsız ondalık okuma (Nokta veya Virgül)
            if (!double.TryParse(text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double sonuc))
                throw new Exception($"{alanAdi} alanına geçerli bir sayı giriniz.");
            return sonuc;
        }

        private void BtnEvyeYonet_Click(object sender, EventArgs e)
        {
            using (var yoneticiFormu = new EvyeYoneticiForm(_aktifEvyeler))
            {
                // Form kapandığında veya OK dendiğinde listeyi güncelle
                yoneticiFormu.ShowDialog();

                _aktifEvyeler = yoneticiFormu.EvyeListesi;

                if (_aktifEvyeler.Count > 0)
                {
                    // UYARI: Freze kapalı ama radiuslu evye varsa
                    if (!_ayarlar.FrezeModuAktif && _aktifEvyeler.Any(x => x.Tip == EvyeTipi.Radiuslu))
                    {
                        MessageBox.Show("DİKKAT: Freze Modu KAPALI!\nRadiuslu evyeler köşe dönüşü yapılmadan (DİKDÖRTGEN) açılacaktır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // Buton metnini güncelle veya bilgi ver
                    // (Örn: btnEvyeYonet.Text = $"Evyeler ({_aktifEvyeler.Count})")
                    MessageBox.Show($"{_aktifEvyeler.Count} adet evye tanımlandı.", "Bilgi");
                }
            }
        }

        // --- ARAYÜZ ETKİLEŞİMLERİ ---
        private void button2_Click(object sender, EventArgs e)
        {
            if (sifre.Text == "1234")
            {
                AyarlarForm ayarFormu = new AyarlarForm();
                ayarFormu.ShowDialog();

                // Form kapandıktan sonra ayarları hemen tazele (Restart gerekmeksizin)
                _ayarlar = AyarYoneticisi.Yukle() ?? new MakineAyarlari();
                GorselGuncelle();
            }
            else MessageBox.Show("Hatalı Şifre!");
        }

        private void RenkDegistir(CheckBox cb, Control panel, Label targetLabel)
        {
            if (targetLabel == null) return;

            Color aktifRenk = Color.FromArgb(40, 167, 69);   // Yeşil
            Color pasifRenk = Color.FromArgb(220, 53, 69);   // Kırmızı

            if (cb.Checked)
            {
                // Kapatma İşlemi
                cb.Checked = false;
                targetLabel.Text = "Düz Kesim"; // Metni kısalttım sığması için

                targetLabel.BackColor = pasifRenk;
                panel.BackColor = pasifRenk;
            }
            else
            {
                // Açma İşlemi
                cb.Checked = true;
                targetLabel.Text = "Açılı Kesim";

                targetLabel.BackColor = aktifRenk;
                panel.BackColor = aktifRenk;
            }
        }

        private void cb1_Click(object sender, EventArgs e) { RenkDegistir(checkBox1, cb1, labelSol); }
        private void cb2_Click(object sender, EventArgs e) { RenkDegistir(checkBox2, cb2, label21); }
        private void cb3_Click(object sender, EventArgs e) { RenkDegistir(checkBox3, cb3, labelSag); }
        private void cb4_Click(object sender, EventArgs e) { RenkDegistir(checkBox4, cb4, label23); }

        // Placeholderlar (Görsel güncelleme fonksiyonları)
        private void UpdateEvyeGorsel() { }
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { UpdateEvyeGorsel(); }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { UpdateEvyeGorsel(); }
        private void dikdortgenx2_CheckedChanged(object sender, EventArgs e) { UpdateEvyeGorsel(); }
        private void dikdortgendaire_CheckedChanged(object sender, EventArgs e) { UpdateEvyeGorsel(); }

        private void button3_Click(object sender, EventArgs e) { Application.Exit(); }

        // --- ÇOKLU KESİM MOD GEÇİŞİ ---
        private void BtnCokluKesim_Click(object sender, EventArgs e)
        {
            try
            {
                // Ayarları tazele
                _ayarlar = AyarYoneticisi.Yukle() ?? new MakineAyarlari();
            //    EkrannVerileriniAyarlaraIsle();

                // Form1'i gizle
                this.Hide();

                var cokluForm = new CokluTezgahForm(_ayarlar);
                cokluForm.FormClosed += (s2, e2) =>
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
                                $"✅ {cokluForm.Sonuc.Gruplar.Count} tezgah için G-Code başarıyla üretildi!",
                                "Çoklu Kesim Tamamlandı",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            Application.Exit();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("G-Code hatası: " + ex.Message, "Uyarı");
                            this.Show();
                        }
                    }
                    else
                    {
                        // İptal veya "Tekli Mod" → Form1 geri gelsin
                        this.Show();
                    }

                    cokluForm.Dispose();
                };

                cokluForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Show();
            }
        }
        private void label2_Click(object sender, EventArgs e) { }
        private void tasKalinligi_TextChanged(object sender, EventArgs e) { }

        // Evye butonlarını tek bir fonksiyona yönlendirdik
        private void button7_Click(object sender, EventArgs e) { BtnEvyeYonet_Click(sender, e); }
        private void button6_Click(object sender, EventArgs e) { BtnEvyeYonet_Click(sender, e); }
        private void button5_Click(object sender, EventArgs e) { BtnEvyeYonet_Click(sender, e); }
        private void button4_Click(object sender, EventArgs e) { BtnEvyeYonet_Click(sender, e); }

        [System.Runtime.InteropServices.DllImport("user32.dll")] public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool ReleaseCapture();
        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            { if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, 0x2, 0); } }
        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        // --- GEÇMİŞ BUTON CLICK ---
        private void BtnGecmis_Click(object sender, EventArgs e)
        {
            using (var gecmisForm = new KesimGecmisiForm())
            {
                if (gecmisForm.ShowDialog() == DialogResult.OK && gecmisForm.SecilenKayit != null)
                {
                    var kayit = gecmisForm.SecilenKayit;

                    // Taş bilgilerini doldur
                    tasEnA.Text = kayit.TasEn.ToString();
                    tasBoyB.Text = kayit.TasBoy.ToString();
                    realstone.Text = kayit.TasKalinligi.ToString();
                    txtCitaGenislik.Text = kayit.CitaGenisligi.ToString();
                    testerePayi.Text = kayit.TesterePayi.ToString();
                    tasKalinligi.Text = kayit.ZMesafesi.ToString();

                    // 45 derece kesim checkboxlarını ayarla
                    Kesim45Ayarla(checkBox1, cb1, labelSol, kayit.Sol45);
                    Kesim45Ayarla(checkBox2, cb2, label21, kayit.On45);
                    Kesim45Ayarla(checkBox3, cb3, labelSag, kayit.Sag45);
                    Kesim45Ayarla(checkBox4, cb4, label23, kayit.Arka45);

                    // Çıta checkboxlarını ayarla
                    chkDamarSol.Checked = kayit.SolCita;
                    chkDamarOn.Checked = kayit.OnCita;
                    chkDamarSag.Checked = kayit.SagCita;
                    chkDamarArka.Checked = kayit.ArkaCita;

                    // EVYELERİ GERİ YÜKLE
                    _aktifEvyeler = kayit.Evyeler ?? new List<EvyeBilgisi>();

                    string evyeBilgisi = _aktifEvyeler.Count > 0 
                        ? $"ve {_aktifEvyeler.Count} adet evye" 
                        : "(Evye yok)";

                    MessageBox.Show($"✅ Kesim {evyeBilgisi} başarıyla yüklendi.\nBoyut: {kayit.TasEn}x{kayit.TasBoy} mm", "Geçmiş Yüklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        /// <summary>
        /// 45 derece kesim checkbox ve görsellerini ayarla
        /// </summary>
        private void Kesim45Ayarla(CheckBox cb, Control panel, Label targetLabel, bool aktif)
        {
            Color aktifRenk = Color.FromArgb(40, 167, 69);   // Yeşil
            Color pasifRenk = Color.FromArgb(220, 53, 69);   // Kırmızı

            cb.Checked = aktif;

            if (aktif)
            {
                if (targetLabel != null)
                {
                    targetLabel.Text = "Açılı Kesim";
                    targetLabel.BackColor = aktifRenk;
                }
                panel.BackColor = aktifRenk;
            }
            else
            {
                if (targetLabel != null)
                {
                    targetLabel.Text = "Düz Kesim";
                    targetLabel.BackColor = pasifRenk;
                }
                panel.BackColor = pasifRenk;
            }
        }
    }
}

public class RotatedLabel : Label
{
    public float Angle { get; set; } = 90;

    public RotatedLabel()
    {
        this.AutoSize = false;
        this.DoubleBuffered = true; // Titremeyi engeller
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

        // Fırça rengi (Disabled ise gri, değilse ForeColor)
        using (Brush brush = new SolidBrush(this.Enabled ? this.ForeColor : Color.Gray))
        {
            SizeF textSize = e.Graphics.MeasureString(this.Text, this.Font);

            // Merkeze taşı
            e.Graphics.TranslateTransform(this.Width / 2, this.Height / 2);
            // Döndür
            e.Graphics.RotateTransform(Angle);

            // Tam ortaya çiz
            e.Graphics.DrawString(this.Text, this.Font, brush, -(textSize.Width / 2), -(textSize.Height / 2));

            e.Graphics.ResetTransform();
        }
    }
}

public class RotatedCheckBox : CheckBox
{
    public float Angle { get; set; } = -90; // Varsayılan: Aşağıdan yukarıya

    public RotatedCheckBox()
    {
        // Buton görünümü veriyoruz
        this.Appearance = Appearance.Button;
        this.AutoSize = false;
        // Titremeyi önler
        this.DoubleBuffered = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // --- 1. ARKA PLAN RENGİ ---
        // Eğer seçiliyse (Checked) mavi, değilse koyu gri (Sizin tema renkleriniz)
        Color backColor = this.Checked ? Color.FromArgb(13, 110, 253) : Color.FromArgb(52, 58, 64);

        using (SolidBrush bgBrush = new SolidBrush(backColor))
        {
            e.Graphics.FillRectangle(bgBrush, this.ClientRectangle);
        }

        // --- 2. ÇERÇEVE (Border) ---
        using (Pen borderPen = new Pen(Color.FromArgb(13, 202, 240), 1))
        {
            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            e.Graphics.DrawRectangle(borderPen, rect);
        }

        // --- 3. DÖNDÜRÜLMÜŞ METİN ("ÇITA") ---
        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

        // Metin rengi (Beyaz)
        using (Brush textBrush = new SolidBrush(Color.White))
        {
            SizeF textSize = e.Graphics.MeasureString(this.Text, this.Font);

            // Koordinatları merkeze taşı
            e.Graphics.TranslateTransform(this.Width / 2, this.Height / 2);
            // Açıyı uygula
            e.Graphics.RotateTransform(Angle);

            // Metni çiz
            e.Graphics.DrawString(this.Text, this.Font, textBrush, -(textSize.Width / 2), -(textSize.Height / 2));

            e.Graphics.ResetTransform();
        }
    }
}