using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace EVYELI4TARAFADA
{
    public partial class Form1 : Form
    {
        private MakineAyarlari _ayarlar;
        private List<EvyeBilgisi> _aktifEvyeler = new List<EvyeBilgisi>();

        // --- DÝNAMÝK KONTROLLER (Damar Takibi) ---
        private CheckBox chkDamarSol;
        private CheckBox chkDamarOn;
        private CheckBox chkDamarSag;
        private CheckBox chkDamarArka;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Ýlk açýlýþta ayarlarý yükle
            _ayarlar = AyarYoneticisi.Yukle() ?? new MakineAyarlari();

            GorselGuncelle();
            DamarTakibiKontrolleriniEkle();
        }

        private void GorselGuncelle()
        {
            // Baþlýk güncellemesi
            string frezeDurumu = _ayarlar.FrezeModuAktif ? "FREZE AKTÝF" : "SADECE TESTERE";
            this.Text = $"CNC Mermer ({frezeDurumu}) - Testere: {_ayarlar.TestereCapi}mm";

            // TextBox varsayýlanlarý (Boþsa doldur)
            if (string.IsNullOrEmpty(testereHizi.Text)) testereHizi.Text = _ayarlar.DevirHizi.ToString();
            if (string.IsNullOrEmpty(ilerlemeHizi.Text)) ilerlemeHizi.Text = _ayarlar.IlerlemeHizi.ToString();
            if (string.IsNullOrEmpty(dalmaHizi.Text)) dalmaHizi.Text = _ayarlar.DalmaHizi.ToString();
            if (string.IsNullOrEmpty(testerecap.Text)) testerecap.Text = _ayarlar.TestereCapi.ToString();

            // Geçici Ofset Kutularý
            if (string.IsNullOrEmpty(yuzSeksenZsifir.Text)) yuzSeksenZsifir.Text = "40";
            if (string.IsNullOrEmpty(zKacikligi.Text)) zKacikligi.Text = "0";
            if (string.IsNullOrEmpty(xyKacikligi.Text)) xyKacikligi.Text = "0";
        }

        // --- GÝZLÝ KISAYOL YAKALAMA (Freze Aç/Kapa) ---
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // CTRL + SHIFT + ALT + 1 -> KAPAT
            if (keyData == (Keys.Control | Keys.Shift | Keys.Alt | Keys.D1))
            {
                if (!_ayarlar.FrezeModuAktif) return true; // Zaten kapalý

                _ayarlar.FrezeModuAktif = false;
                AyarYoneticisi.Kaydet(_ayarlar);
                GorselGuncelle();
                MessageBox.Show("Freze Modu KAPATILDI.", "Sistem Ayarý");
                return true;
            }
            // CTRL + SHIFT + ALT + 2 -> AÇ
            if (keyData == (Keys.Control | Keys.Shift | Keys.Alt | Keys.D2))
            {
                if (_ayarlar.FrezeModuAktif) return true; // Zaten açýk

                _ayarlar.FrezeModuAktif = true;
                AyarYoneticisi.Kaydet(_ayarlar);
                GorselGuncelle();
                MessageBox.Show("Freze Modu AÇILDI.", "Sistem Ayarý");
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void DamarTakibiKontrolleriniEkle()
        {
            CheckBox DamarKutusuYap(string isim, int x, int y)
            {
                CheckBox chk = new CheckBox();
                chk.Text = "D";
                chk.Name = isim;
                chk.AutoSize = true;
                chk.Location = new Point(x, y);
                chk.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                chk.ForeColor = Color.DarkBlue;
                chk.BackColor = Color.Transparent;
                this.Controls.Add(chk);
                chk.BringToFront();
                return chk;
            }

            // Koordinatlar tasarýmýndaki panellere (cb1, cb2...) göre ayarlandý
            chkDamarSol = DamarKutusuYap("chkDamarSol", cb1.Location.X - 40, cb1.Location.Y + (cb1.Height / 2));
            chkDamarOn = DamarKutusuYap("chkDamarOn", cb2.Location.X + (cb2.Width / 2), cb2.Location.Y + 25);
            chkDamarSag = DamarKutusuYap("chkDamarSag", cb3.Location.X + 25, cb3.Location.Y + (cb3.Height / 2));
            chkDamarArka = DamarKutusuYap("chkDamarArka", cb4.Location.X + (cb4.Width / 2), cb4.Location.Y - 25);
        }

        // --- G-CODE OLUÞTURMA (KRÝTÝK BUTON) ---
        private void button21_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. ADIM: DÝSKTEN EN GÜNCEL AYARLARI ZORLA YÜKLE (Restart sorununu çözer)
                _ayarlar = AyarYoneticisi.Yukle() ?? new MakineAyarlari();

                // 2. ADIM: EKRANDAKÝ GEÇÝCÝ DEÐERLERÝ AYARLARA ÝÞLE
                // (Kullanýcý ana ekranda hýzý veya çapý deðiþtirdiyse bunu kullan)
                EkrannVerileriniAyarlaraIsle();

                // 3. ADIM: TAÞ VE KESÝM BÝLGÝLERÝNÝ HAZIRLA
                TasBilgisi tas = VerileriOkuyanFonksiyon();
                tas.Evyeler = _aktifEvyeler;

                KesimPlani plan = new KesimPlani
                {
                    Kenar1_45Derece = checkBox1.Checked,
                    Kenar2_45Derece = checkBox2.Checked,
                    Kenar3_45Derece = checkBox3.Checked,
                    Kenar4_45Derece = checkBox4.Checked,

                    Kenar1_Cita = chkDamarSol.Checked,
                    Kenar2_Cita = chkDamarOn.Checked,
                    Kenar3_Cita = chkDamarSag.Checked,
                    Kenar4_Cita = chkDamarArka.Checked
                };

                // 4. ADIM: MOTORU BAÞLAT VE ÜRET
                KesimMotoru motor = new KesimMotoru(_ayarlar);
                string dosyaAdi = "GELÝSÝMOTOMASYON.txt";

                motor.GCodeDosyasiOlustur(tas, plan, dosyaAdi);

                // Baþarýlý olursa kapat (Ýsteðe baðlý, message box da verilebilir)
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EkrannVerileriniAyarlaraIsle()
        {
            // Ana ekrandaki kutulardan deðerleri okuyup _ayarlar nesnesini günceller
            if (double.TryParse(testereHizi.Text, out double devir)) _ayarlar.DevirHizi = devir;
            if (double.TryParse(ilerlemeHizi.Text, out double ilerleme)) _ayarlar.IlerlemeHizi = ilerleme;
            if (double.TryParse(dalmaHizi.Text, out double dalma)) _ayarlar.DalmaHizi = dalma;
            if (double.TryParse(testerecap.Text, out double cap)) _ayarlar.TestereCapi = cap;

            // Ofset Hesaplamalarý (Geçici kaçýklýk düzeltmeleri)
            var teorik = KinematikHesaplayici.OfsetleriHesapla(_ayarlar);

            if (double.TryParse(zKacikligi.Text, out double manuelZ) && manuelZ != 0)
            {
                // Z Kaçýklýðý girildiyse tüm Z ofsetlerini buna eþitle
                double farkZ = manuelZ - teorik.Z_Kaymasi;
                _ayarlar.Kalibrasyon.On_Z_Farki = farkZ;
                _ayarlar.Kalibrasyon.Arka_Z_Farki = farkZ;
                _ayarlar.Kalibrasyon.Sag_Z_Farki = farkZ;
                _ayarlar.Kalibrasyon.Sol_Z_Farki = farkZ;
            }

            if (double.TryParse(xyKacikligi.Text, out double manuelXY) && manuelXY != 0)
            {
                // XY Kaçýklýðý girildiyse tüm XY ofsetlerini buna eþitle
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
            t.En = SayiAl(tasEnA.Text, "Taþ Eni");
            t.Boy = SayiAl(tasBoyB.Text, "Taþ Boyu");

            double pay = SayiAl(testerePayi.Text, "Testere Payý");
            t.TesterePayi = (pay == 0) ? 3.5 : pay;

            double zRef = SayiAl(tasKalinligi.Text, "Z Referans");
            t.TablaReferansMesafesi = (zRef == 0) ? 40 : zRef;

            t.DalmaMiktari = _ayarlar.DalmaMiktari;
            t.GercekKalinlik = SayiAl(realstone.Text, "Taþýn Gerçek Kalýnlýðý");
            t.CitaGenisligi = SayiAl(txtCitaGenislik.Text);

            return t;
        }

        private double SayiAl(string text, string alanAdi = "Deðer")
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            // Kültür baðýmsýz ondalýk okuma (Nokta veya Virgül)
            if (!double.TryParse(text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double sonuc))
                throw new Exception($"{alanAdi} alanýna geçerli bir sayý giriniz.");
            return sonuc;
        }

        private void BtnEvyeYonet_Click(object sender, EventArgs e)
        {
            using (var yoneticiFormu = new EvyeYoneticiForm(_aktifEvyeler))
            {
                // Form kapandýðýnda veya OK dendiðinde listeyi güncelle
                yoneticiFormu.ShowDialog();

                _aktifEvyeler = yoneticiFormu.EvyeListesi;

                if (_aktifEvyeler.Count > 0)
                {
                    // UYARI: Freze kapalý ama radiuslu evye varsa
                    if (!_ayarlar.FrezeModuAktif && _aktifEvyeler.Any(x => x.Tip == EvyeTipi.Radiuslu))
                    {
                        MessageBox.Show("DÝKKAT: Freze Modu KAPALI!\nRadiuslu evyeler köþe dönüþü yapýlmadan (DÝKDÖRTGEN) açýlacaktýr.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // Buton metnini güncelle veya bilgi ver
                    // (Örn: btnEvyeYonet.Text = $"Evyeler ({_aktifEvyeler.Count})")
                    MessageBox.Show($"{_aktifEvyeler.Count} adet evye tanýmlandý.", "Bilgi");
                }
            }
        }

        // --- ARAYÜZ ETKÝLEÞÝMLERÝ ---
        private void button2_Click(object sender, EventArgs e)
        {
            if (sifre.Text == "1234")
            {
                AyarlarForm ayarFormu = new AyarlarForm();
                ayarFormu.ShowDialog();

                // Form kapandýktan sonra ayarlarý hemen tazele (Restart gerekmeksizin)
                _ayarlar = AyarYoneticisi.Yukle() ?? new MakineAyarlari();
                GorselGuncelle();
            }
            else MessageBox.Show("Hatalý Þifre!");
        }

        // Renk Deðiþtirme (Görsel toggle mantýðý)
        private void RenkDegistir(CheckBox cb, Control panel)
        {
            if (cb.Checked) { cb.Checked = false; panel.BackColor = Color.Red; }
            else { cb.Checked = true; panel.BackColor = Color.Green; }
        }

        private void cb1_Click(object sender, EventArgs e) { RenkDegistir(checkBox1, cb1); }
        private void cb2_Click(object sender, EventArgs e) { RenkDegistir(checkBox2, cb2); }
        private void cb3_Click(object sender, EventArgs e) { RenkDegistir(checkBox3, cb3); }
        private void cb4_Click(object sender, EventArgs e) { RenkDegistir(checkBox4, cb4); }

        // Placeholderlar (Görsel güncelleme fonksiyonlarý)
        private void UpdateEvyeGorsel() { }
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { UpdateEvyeGorsel(); }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { UpdateEvyeGorsel(); }
        private void dikdortgenx2_CheckedChanged(object sender, EventArgs e) { UpdateEvyeGorsel(); }
        private void dikdortgendaire_CheckedChanged(object sender, EventArgs e) { UpdateEvyeGorsel(); }

        private void button3_Click(object sender, EventArgs e) { Application.Exit(); }
        private void label2_Click(object sender, EventArgs e) { }
        private void tasKalinligi_TextChanged(object sender, EventArgs e) { }

        // Evye butonlarýný tek bir fonksiyona yönlendirdik
        private void button7_Click(object sender, EventArgs e) { BtnEvyeYonet_Click(sender, e); }
        private void button6_Click(object sender, EventArgs e) { BtnEvyeYonet_Click(sender, e); }
        private void button5_Click(object sender, EventArgs e) { BtnEvyeYonet_Click(sender, e); }
        private void button4_Click(object sender, EventArgs e) { BtnEvyeYonet_Click(sender, e); }
    }
}