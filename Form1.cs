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

        // --- DÝNAMÝK KONTROLLER ---
        private CheckBox chkDamarSol;
        private CheckBox chkDamarOn;
        private CheckBox chkDamarSag;
        private CheckBox chkDamarArka;
         private Label lblCitaEtiket;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _ayarlar = AyarYoneticisi.Yukle();
            this.Text = $"CNC Mermer - Testere: {_ayarlar.TestereCapi}mm";

            // Varsayýlanlar
            if (string.IsNullOrEmpty(testereHizi.Text)) testereHizi.Text = _ayarlar.DevirHizi.ToString();
            if (string.IsNullOrEmpty(ilerlemeHizi.Text)) ilerlemeHizi.Text = _ayarlar.IlerlemeHizi.ToString();
            if (string.IsNullOrEmpty(dalmaHizi.Text)) dalmaHizi.Text = _ayarlar.DalmaHizi.ToString();
            if (string.IsNullOrEmpty(testerecap.Text)) testerecap.Text = _ayarlar.TestereCapi.ToString();

            if (string.IsNullOrEmpty(yuzSeksenZsifir.Text)) yuzSeksenZsifir.Text = "40";
            if (string.IsNullOrEmpty(zKacikligi.Text)) zKacikligi.Text = "0";
            if (string.IsNullOrEmpty(xyKacikligi.Text)) xyKacikligi.Text = "0";

            DamarTakibiKontrolleriniEkle();

            // Baþlangýçta Freze Modunu Kontrol Et
            FrezeArayuzunuGuncelle();
        }

        // --- YENÝ: GLOBAL KISAYOL YAKALAMA ---
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // CTRL + SHIFT + ALT + 1 -> KAPAT
            if (keyData == (Keys.Control | Keys.Shift | Keys.Alt | Keys.D1))
            {
               string mesaj = (_ayarlar.FrezeModuAktif == false) ? "Freeze modu zaten kapalý." : "Freze Modu KAPATILDI";

                _ayarlar.FrezeModuAktif = false;
                AyarYoneticisi.Kaydet(_ayarlar); // Kalýcý olsun
                FrezeArayuzunuGuncelle();
                MessageBox.Show(mesaj, "Sistem Ayarý");
                return true;
            }
            // CTRL + SHIFT + ALT + 2 -> AÇ
            if (keyData == (Keys.Control | Keys.Shift | Keys.Alt | Keys.D2))
            {
                _ayarlar.FrezeModuAktif = true;
                AyarYoneticisi.Kaydet(_ayarlar);
                FrezeArayuzunuGuncelle();
                MessageBox.Show("Freze Modu AÇILDI.", "Sistem Ayarý");
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Freze Moduna Göre Arayüzü Düzenle
        private void FrezeArayuzunuGuncelle()
        {
            // Eðer freze kapalýysa, freze ile ilgili UI elemanlarýný gizle veya pasif yap
            // Örnek: Freze çapý gösteren bir label varsa gizle.
            // Þimdilik sadece baþlýkta belirtiyoruz.
            if (_ayarlar.FrezeModuAktif)
                this.Text = $"CNC Mermer (FREZE AKTÝF) - T:{_ayarlar.TestereCapi}mm";
            else
                this.Text = $"CNC Mermer (SADECE TESTERE) - T:{_ayarlar.TestereCapi}mm";
        }

        private void DamarTakibiKontrolleriniEkle()
        {
            CheckBox DamarKutusuYap(string isim, int x, int y)
            {
                CheckBox chk = new CheckBox();
                chk.Text = "D";
                chk.AutoSize = true;
                chk.Location = new Point(x, y);
                chk.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                chk.ForeColor = Color.DarkBlue;
                chk.BackColor = Color.Transparent;
                this.Controls.Add(chk);
                chk.BringToFront();
                return chk;
            }

            chkDamarSol = DamarKutusuYap("chkDamarSol", cb1.Location.X - 40, cb1.Location.Y + (cb1.Height / 2));
            chkDamarOn = DamarKutusuYap("chkDamarOn", cb2.Location.X + (cb2.Width / 2), cb2.Location.Y + 25);
            chkDamarSag = DamarKutusuYap("chkDamarSag", cb3.Location.X + 25, cb3.Location.Y + (cb3.Height / 2));
            chkDamarArka = DamarKutusuYap("chkDamarArka", cb4.Location.X + (cb4.Width / 2), cb4.Location.Y - 25);

          
        }

        private void button21_Click(object sender, EventArgs e)
        {
            try
            {
                GuncelAyarlariVeOfsetleriOku();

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

                KesimMotoru motor = new KesimMotoru(_ayarlar);
                string dosyaAdi = "GELÝSÝMOTOMASYON.txt";

                motor.GCodeDosyasiOlustur(tas, plan, dosyaAdi);
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void GuncelAyarlariVeOfsetleriOku()
        {
            if (double.TryParse(testereHizi.Text, out double devir)) _ayarlar.DevirHizi = devir;
            if (double.TryParse(ilerlemeHizi.Text, out double ilerleme)) _ayarlar.IlerlemeHizi = ilerleme;
            if (double.TryParse(dalmaHizi.Text, out double dalma)) _ayarlar.DalmaHizi = dalma;
            if (double.TryParse(testerecap.Text, out double cap)) _ayarlar.TestereCapi = cap;

            var teorik = KinematikHesaplayici.OfsetleriHesapla(_ayarlar);

            if (double.TryParse(zKacikligi.Text, out double manuelZ) && manuelZ != 0)
            {
                double farkZ = manuelZ - teorik.Z_Kaymasi;
                _ayarlar.Kalibrasyon.On_Z_Farki = farkZ;
                _ayarlar.Kalibrasyon.Arka_Z_Farki = farkZ;
                _ayarlar.Kalibrasyon.Sag_Z_Farki = farkZ;
                _ayarlar.Kalibrasyon.Sol_Z_Farki = farkZ;
            }

            if (double.TryParse(xyKacikligi.Text, out double manuelXY) && manuelXY != 0)
            {
                double farkXY = manuelXY - teorik.X_Kaymasi;
                _ayarlar.Kalibrasyon.On_Kaciklik_Farki = farkXY;
                _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki = farkXY;
                _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki = farkXY;
                _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki = farkXY;
            }

            if (double.TryParse(altkacik.Text, out double altK)) _ayarlar.Kalibrasyon.On_Kaciklik_Farki += altK;
            if (double.TryParse(ustkacik.Text, out double ustK)) _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki += ustK;
            if (double.TryParse(solkacik.Text, out double solK)) _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki += solK;
            if (double.TryParse(sagkacik.Text, out double sagK)) _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki += sagK;
        }

        private double SayiAl(string text, string alanAdi = "Deðer")
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            if (!double.TryParse(text.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double sonuc))
                throw new Exception($"{alanAdi} alanýna geçerli bir sayý giriniz.");
            return sonuc;
        }

        private TasBilgisi VerileriOkuyanFonksiyon()
        {
            TasBilgisi t = new TasBilgisi();
            t.En = SayiAl(tasEnA.Text, "Taþ Eni");
            t.Boy = SayiAl(tasBoyB.Text, "Taþ Boyu");
            t.Kalinlik = SayiAl(tasKalinligi.Text, "Tabla Sýfýrý");

            double pay = SayiAl(testerePayi.Text, "Testere Payý");
            t.TesterePayi = (pay == 0) ? 3.5 : pay; 

            double zRef = SayiAl(tasKalinligi.Text, "Z Referans (180)");
            t.TablaReferansMesafesi = (zRef == 0) ? 40 : zRef;

            t.DalmaMiktari = _ayarlar.DalmaMiktari;
            t.GercekKalinlik = SayiAl(realstone.Text, "Taþýn gerçek Kalýnlýðý");
            t.CitaGenisligi = SayiAl(txtCitaGenislik.Text);

            return t;
        }

        private void BtnEvyeYonet_Click(object sender, EventArgs e)
        {
            // Freze Modu Kapalýysa, Evye Tipinde "Radiuslu" seçeneðini göstermemeliyiz veya uyarmalýyýz.
            // Þimdilik sadece açýyoruz.
            using (var yoneticiFormu = new EvyeYoneticiForm(_aktifEvyeler))
            {
                if (yoneticiFormu.ShowDialog() == DialogResult.OK || _aktifEvyeler.Count > 0 )
                {
                    _aktifEvyeler = yoneticiFormu.EvyeListesi;

                    // EÐER FREZE KAPALIYSA ve Radiuslu evye eklendiyse UYAR
                    if (!_ayarlar.FrezeModuAktif && _aktifEvyeler.Any(x => x.Tip == EvyeTipi.Radiuslu))
                    {
                        MessageBox.Show("Dikkat: Freze Modu KAPALI ancak Radiuslu Evye eklendi.\nBu evyeler sadece testere ile dikdörtgen olarak açýlacak, köþeler dönülmeyecek.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    MessageBox.Show($"{_aktifEvyeler.Count} adet evye tanýmlandý.", "Bilgi");
                }
            }
        }

        private void RenkDegistir(CheckBox cb, Control panel)
        {
            if (cb.Checked) { cb.Checked = false; panel.BackColor = Color.Red; }
            else { cb.Checked = true; panel.BackColor = Color.Green; }
        }

        private void cb1_Click(object sender, EventArgs e) { RenkDegistir(checkBox1, cb1); }
        private void cb2_Click(object sender, EventArgs e) { RenkDegistir(checkBox2, cb2); }
        private void cb3_Click(object sender, EventArgs e) { RenkDegistir(checkBox3, cb3); }
        private void cb4_Click(object sender, EventArgs e) { RenkDegistir(checkBox4, cb4); }

        private void UpdateEvyeGorsel() { }
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { UpdateEvyeGorsel(); }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { UpdateEvyeGorsel(); }
        private void dikdortgenx2_CheckedChanged(object sender, EventArgs e) { UpdateEvyeGorsel(); }
        private void dikdortgendaire_CheckedChanged(object sender, EventArgs e) { UpdateEvyeGorsel(); }

        private void button3_Click(object sender, EventArgs e) { Application.Exit(); }
        private void label2_Click(object sender, EventArgs e) { }
        private void tasKalinligi_TextChanged(object sender, EventArgs e) { }
        private void button7_Click(object sender, EventArgs e) { BtnEvyeYonet_Click(sender, e); }
        private void button6_Click(object sender, EventArgs e) { BtnEvyeYonet_Click(sender, e); }
        private void button5_Click(object sender, EventArgs e) { BtnEvyeYonet_Click(sender, e); }
        private void button4_Click(object sender, EventArgs e) { BtnEvyeYonet_Click(sender, e); }

        private void button2_Click(object sender, EventArgs e)
        {
            if (sifre.Text == "1234")
            {
                AyarlarForm ayarFormu = new AyarlarForm();

                // Freze kapalýysa Ayar Formunda "Freze" sekmesini gizleyebiliriz
                // (Bunu AyarlarForm içinde yapmak lazým ama þimdilik böyle kalsýn)
                ayarFormu.ShowDialog();
                _ayarlar = AyarYoneticisi.Yukle();
                FrezeArayuzunuGuncelle();
            }
            else MessageBox.Show("Hatalý Þifre!");
        }
    }
}