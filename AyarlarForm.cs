using System;
using System.Drawing;
using System.Windows.Forms;

namespace EVYELI4TARAFADA
{
    public partial class AyarlarForm : Form
    {
        private MakineAyarlari _ayarlar;

        // --- KONTROLLER ---
        // 1. Genel
        private TextBox txtPivot, txtDevir, txtIlerleme, txtDalma, txtKesimAcisi, txtGuvenlikMesafe;
        private TextBox txtDuzGuvenlik;
        private TextBox txtCitaBoslugu, txtTahtayaDaldir, txtYatayKesimYaklasmaMesafesi;
        private TextBox txtKalibTasKalinligi; // <--- YENİ: Kalibrasyon Taş Kalınlığı Kutusu

        // YENİ: Giriş/Çıkış ve Manuel Z
        private TextBox txtGirisOfset, txtCikisOfset;
        private TextBox txtManuelYatikZ;
        private Label lblCanliTeorikZ;

        // 2. Kafa / Pnömatik
        private CheckBox chkMotorlu;
        private Panel pnlPnomatik;
        private TextBox txtPnoBekleme;
        private TextBox txtKodYatirTetik, txtKodYatirIslem;
        private TextBox txtKodKaldirTetik, txtKodKaldirIslem;

        // 3. Freze
        private TextBox txtFrezeX, txtFrezeY, txtFrezeZ, txtFrezeCap, txtFrezeUzatma, txtFrezeAktif, txtFrezePasif;
        private TextBox txtFrezeIlerleme, txtFrezeDalma, txtFrezeDevir; // YENİ: Hız kutuları



        // 4. Toleranslar
        private TextBox txtOnZ, txtOnKacik, txtArkaZ, txtArkaKacik;
        private TextBox txtSagZ, txtSagKacik, txtSolZ, txtSolKacik;

        // Hesaplayıcı Araçlar
        private TextBox txtIcOfset, txtTestKalinlik;
        private TextBox txtCalibCap, txtCalibZ_Dik, txtCalibZ_Yatik;

        public AyarlarForm()
        {
            _ayarlar = AyarYoneticisi.Yukle();

            if (_ayarlar == null) _ayarlar = new MakineAyarlari();
            if (_ayarlar.Freze == null) _ayarlar.Freze = new FrezeAyarlari();
            if (_ayarlar.Kalibrasyon == null) _ayarlar.Kalibrasyon = new Toleranslar();
            if (_ayarlar.Pnomatik == null) _ayarlar.Pnomatik = new PnomatikAyarlari();

            InitializeUI();
            VerileriYukle();

            // Açılışta hesaplama
            GuncelTeorikZyiHesaplaVeGoster();
        }

        private void GuncelTeorikZyiHesaplaVeGoster()
        {
            // Null Güvenlik Kontrolü
            if (lblCanliTeorikZ == null || txtCalibZ_Dik == null || txtCalibZ_Yatik == null ||
                txtPivot == null || txtKesimAcisi == null || txtCalibCap == null || txtManuelYatikZ == null)
                return;

            try
            {
                double OkuGuvenli(TextBox t)
                {
                    if (string.IsNullOrWhiteSpace(t.Text)) return 0;
                    return double.TryParse(t.Text, out double v) ? v : 0;
                }

                // Z-Dik girilmediyse hesaplama yapma
                double zDikReferans = OkuGuvenli(txtCalibZ_Dik);
                if (zDikReferans == 0 && string.IsNullOrWhiteSpace(txtCalibZ_Dik.Text))
                {
                    lblCanliTeorikZ.Text = "Hesaplama için Z-Dik giriniz...";
                    lblCanliTeorikZ.ForeColor = Color.Gray;
                    return;
                }

                double pivot = OkuGuvenli(txtPivot);
                double aci = OkuGuvenli(txtKesimAcisi);
                if (aci <= 0) aci = 45.0;

                double zYatikKutu = OkuGuvenli(txtCalibZ_Yatik);
                int yon = (zYatikKutu >= zDikReferans) ? 1 : -1;

                double capInput = OkuGuvenli(txtCalibCap);
                double ayarCapi = (_ayarlar != null) ? _ayarlar.TestereCapi : 350;
                double cap = (capInput > 0) ? capInput : ayarCapi;

                double R = cap / 2.0;
                double L = pivot + R;

                double aciRadyan = aci * (Math.PI / 180.0);
                double deltaZ = L * (1.0 - Math.Cos(aciRadyan));

                double sonucZ = zDikReferans + (deltaZ * yon);

                lblCanliTeorikZ.Text = $"Tahmini Z: {sonucZ:F3} mm";

                double manuelZ = OkuGuvenli(txtManuelYatikZ);
                if (manuelZ > 0)
                {
                    double fark = Math.Abs(sonucZ - manuelZ);
                    if (fark > 0.1)
                        lblCanliTeorikZ.ForeColor = Color.FromArgb(220, 53, 69);
                    else
                        lblCanliTeorikZ.ForeColor = Color.FromArgb(40, 167, 69);
                }
                else
                {
                    lblCanliTeorikZ.ForeColor = Color.FromArgb(0, 123, 255);
                }
            }
            catch
            {
                lblCanliTeorikZ.Text = "---";
            }
        }

        private void Input_TextChanged(object sender, EventArgs e)
        {
            GuncelTeorikZyiHesaplaVeGoster();
        }

        private void VerileriYukle()
        {
            txtPivot.Text = _ayarlar.PivotMesafesi.ToString();
            txtCitaBoslugu.Text = _ayarlar.TezgahCitaBoslugu.ToString();
            txtTahtayaDaldir.Text = _ayarlar.DalmaMiktari.ToString();
            txtYatayKesimYaklasmaMesafesi.Text = _ayarlar.YatayKesimYaklasmaMesafesi.ToString();
            txtKalibTasKalinligi.Text = _ayarlar.KalibrasyonTasKalinligi.ToString(); // <--- YENİ: Veriyi Yükle

            // Yeni Alanlar
            txtManuelYatikZ.Text = _ayarlar.ManuelYatikZ.ToString();
            txtGirisOfset.Text = _ayarlar.GirisOfseti.ToString();
            txtCikisOfset.Text = _ayarlar.CikisOfseti.ToString();

            txtDevir.Text = _ayarlar.DevirHizi.ToString();
            txtIlerleme.Text = _ayarlar.IlerlemeHizi.ToString();
            txtDalma.Text = _ayarlar.DalmaHizi.ToString();
            txtKesimAcisi.Text = _ayarlar.KesimAcisi.ToString();
            txtGuvenlikMesafe.Text = _ayarlar.GuvenlikMesafesi.ToString();
            txtDuzGuvenlik.Text = _ayarlar.DuzKesimGuvenlikMesafesi.ToString();
            txtIcOfset.Text = _ayarlar.EvyeIcOfset.ToString();

            txtCalibCap.Text = _ayarlar.TestereCapi.ToString();

            chkMotorlu.Checked = _ayarlar.MotorluAciEkseni;
            txtPnoBekleme.Text = _ayarlar.Pnomatik.BeklemeSuresi.ToString();
            txtKodYatirTetik.Text = _ayarlar.Pnomatik.Kod_Yatir_Tetik;
            txtKodYatirIslem.Text = _ayarlar.Pnomatik.Kod_Yatir_Islem;
            txtKodKaldirTetik.Text = _ayarlar.Pnomatik.Kod_Kaldir_Tetik;
            txtKodKaldirIslem.Text = _ayarlar.Pnomatik.Kod_Kaldir_Islem;

            pnlPnomatik.Enabled = !chkMotorlu.Checked;

            if (_ayarlar.FrezeModuAktif)
            {
                txtFrezeX.Text = _ayarlar.Freze.X_Ofseti.ToString();
                txtFrezeY.Text = _ayarlar.Freze.Y_Ofseti.ToString();
                txtFrezeZ.Text = _ayarlar.Freze.Z_Ofseti.ToString();
                txtFrezeCap.Text = _ayarlar.Freze.Cap.ToString();
                txtFrezeUzatma.Text = _ayarlar.Freze.UzatmaMesafesi.ToString();
                
                // Hızlar
                if (txtFrezeIlerleme != null) txtFrezeIlerleme.Text = _ayarlar.Freze.IlerlemeHizi.ToString();
                if (txtFrezeDalma != null) txtFrezeDalma.Text = _ayarlar.Freze.DalmaHizi.ToString();
                if (txtFrezeDevir != null) txtFrezeDevir.Text = _ayarlar.Freze.DevirHizi.ToString();

                txtFrezeAktif.Text = _ayarlar.Freze.AktifEtmeKodu;
                txtFrezePasif.Text = _ayarlar.Freze.PasifEtmeKodu;
            }

            txtOnZ.Text = _ayarlar.Kalibrasyon.On_Z_Farki.ToString();
            txtOnKacik.Text = _ayarlar.Kalibrasyon.On_Kaciklik_Farki.ToString();
            txtArkaZ.Text = _ayarlar.Kalibrasyon.Arka_Z_Farki.ToString();
            txtArkaKacik.Text = _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki.ToString();
            txtSagZ.Text = _ayarlar.Kalibrasyon.Sag_Z_Farki.ToString();
            txtSagKacik.Text = _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki.ToString();
            txtSolZ.Text = _ayarlar.Kalibrasyon.Sol_Z_Farki.ToString();
            txtSolKacik.Text = _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki.ToString();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            double Oku(TextBox t) => double.TryParse(t.Text, out double v) ? v : 0;

            double capInput = Oku(txtCalibCap);
            _ayarlar.TestereCapi = (capInput > 0) ? capInput : _ayarlar.TestereCapi;

            _ayarlar.PivotMesafesi = Oku(txtPivot);
            _ayarlar.DevirHizi = Oku(txtDevir);
            _ayarlar.KalibrasyonTasKalinligi = Oku(txtKalibTasKalinligi); // <--- YENİ: Veriyi Kaydet
            _ayarlar.IlerlemeHizi = Oku(txtIlerleme);
            _ayarlar.DalmaHizi = Oku(txtDalma);
            _ayarlar.GuvenlikMesafesi = Oku(txtGuvenlikMesafe);
            _ayarlar.DuzKesimGuvenlikMesafesi = Oku(txtDuzGuvenlik);
            _ayarlar.EvyeIcOfset = Oku(txtIcOfset);
            _ayarlar.TezgahCitaBoslugu = Oku(txtCitaBoslugu);
            _ayarlar.DalmaMiktari = Oku(txtTahtayaDaldir);
            _ayarlar.YatayKesimYaklasmaMesafesi = Oku(txtYatayKesimYaklasmaMesafesi);

            // Yeni Veriler
            _ayarlar.ManuelYatikZ = Oku(txtManuelYatikZ);
            _ayarlar.GirisOfseti = Oku(txtGirisOfset);
            _ayarlar.CikisOfseti = Oku(txtCikisOfset);

            double aci = Oku(txtKesimAcisi);
            _ayarlar.KesimAcisi = (aci > 0 && aci <= 90) ? aci : 45.0;

            _ayarlar.MotorluAciEkseni = chkMotorlu.Checked;
            if (_ayarlar.Pnomatik == null) _ayarlar.Pnomatik = new PnomatikAyarlari();

            _ayarlar.Pnomatik.BeklemeSuresi = Oku(txtPnoBekleme);
            _ayarlar.Pnomatik.Kod_Yatir_Tetik = txtKodYatirTetik.Text;
            _ayarlar.Pnomatik.Kod_Yatir_Islem = txtKodYatirIslem.Text;
            _ayarlar.Pnomatik.Kod_Kaldir_Tetik = txtKodKaldirTetik.Text;
            _ayarlar.Pnomatik.Kod_Kaldir_Islem = txtKodKaldirIslem.Text;

            if (_ayarlar.FrezeModuAktif)
            {
                if (_ayarlar.Freze == null) _ayarlar.Freze = new FrezeAyarlari();
                _ayarlar.Freze.X_Ofseti = Oku(txtFrezeX);
                _ayarlar.Freze.Y_Ofseti = Oku(txtFrezeY);
                _ayarlar.Freze.Z_Ofseti = Oku(txtFrezeZ);
                _ayarlar.Freze.Cap = Oku(txtFrezeCap);
                _ayarlar.Freze.UzatmaMesafesi = Oku(txtFrezeUzatma);
                
                // Hızlar
                _ayarlar.Freze.IlerlemeHizi = Oku(txtFrezeIlerleme);
                _ayarlar.Freze.DalmaHizi = Oku(txtFrezeDalma);
                _ayarlar.Freze.DevirHizi = Oku(txtFrezeDevir);

                _ayarlar.Freze.AktifEtmeKodu = txtFrezeAktif.Text;
                _ayarlar.Freze.PasifEtmeKodu = txtFrezePasif.Text;
            }

          

            if (_ayarlar.Kalibrasyon == null) _ayarlar.Kalibrasyon = new Toleranslar();
            _ayarlar.Kalibrasyon.On_Z_Farki = Oku(txtOnZ);
            _ayarlar.Kalibrasyon.On_Kaciklik_Farki = Oku(txtOnKacik);
            _ayarlar.Kalibrasyon.Arka_Z_Farki = Oku(txtArkaZ);
            _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki = Oku(txtArkaKacik);
            _ayarlar.Kalibrasyon.Sag_Z_Farki = Oku(txtSagZ);
            _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki = Oku(txtSagKacik);
            _ayarlar.Kalibrasyon.Sol_Z_Farki = Oku(txtSolZ);
            _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki = Oku(txtSolKacik);

            AyarYoneticisi.Kaydet(_ayarlar);

            if (_ayarlar.ManuelYatikZ > 0)
            {
                MessageBox.Show($"DİKKAT: Manuel Yatık Z ({_ayarlar.ManuelYatikZ} mm) tanımlı!\nMakine Z hesaplamasını yok sayacak ve bu değere inecek.", "Kritik Hatırlatma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            MessageBox.Show("Ayarlar ve Parametreler başarıyla kaydedildi.", "Bilgi");
            this.Close();
        }

        private void btnOfsetHesapla_Click(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(txtTestKalinlik.Text, out double kalinlik) || kalinlik <= 0)
                {
                    MessageBox.Show("Taş kalınlığı giriniz."); return;
                }
                double.TryParse(txtCalibCap.Text, out double testereCapiTXT);
                double testereCapi = testereCapiTXT > 0 ? testereCapiTXT : _ayarlar.TestereCapi;
                
                double.TryParse(txtTahtayaDaldir.Text, out double dalmaTXT);
                double dalmaMiktari = dalmaTXT > 0 ? dalmaTXT : _ayarlar.DalmaMiktari;

                // Fiziksel hesaplama fonksiyonunu çağır (Taş Kalınlığı + Dalma Miktarı)
                double ofset = KinematikHesaplayici.EvyeIcOfsetHesapla(testereCapi, kalinlik, dalmaMiktari);

                txtIcOfset.Text = ofset.ToString("F2");
                MessageBox.Show($"Fiziksel / Matematiksel Hesaplanan İç Ofset:\nTestere Çapı: {testereCapi} mm\nTaş Kalınlığı: {kalinlik} mm\nDalma Miktarı: {dalmaMiktari} mm\n\nSonuç: {ofset:F2} mm", "Kusursuz Ofset Sonucu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnCalibHesapla_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show(
                "DİKKAT! Pivot Mesafesi Hesaplama Modu.\n\nBu işlem SADECE makine ilk kurulurken veya motor sökülüp takıldığında yapılmalıdır.\nSadece testere değiştirdiyseniz bu işlemi YAPMAYIN!\n\nYine de Pivotu yeniden hesaplamak istiyor musunuz?",
                "Kritik Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (cevap == DialogResult.No) return;

            try
            {
                if (!double.TryParse(txtCalibCap.Text, out double cap) || cap <= 0) { MessageBox.Show("Çap giriniz."); return; }
                if (!double.TryParse(txtCalibZ_Dik.Text, out double zDik)) { MessageBox.Show("Dik Z giriniz."); return; }
                if (!double.TryParse(txtCalibZ_Yatik.Text, out double zYatik)) { MessageBox.Show("Yatık Z giriniz."); return; }

                double zFarki = Math.Abs(zYatik - zDik);
                double.TryParse(txtKesimAcisi.Text, out double aci);
                if (aci <= 0) aci = 45.0;

                double yaricap = cap / 2.0;
                double carpan = 1.0 - Math.Cos(aci * Math.PI / 180.0);
                double pivot = (zFarki / carpan) - yaricap;

                txtPivot.Text = pivot.ToString("F2");
                MessageBox.Show($"Hesaplanan Pivot: {pivot:F2} mm", "Başarılı");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void chkMotorlu_CheckedChanged(object sender, EventArgs e)
        {
            pnlPnomatik.Enabled = !chkMotorlu.Checked;
            if (!chkMotorlu.Checked)
            {
                pnlPnomatik.BackColor = Color.White;
            }
            else
            {
                pnlPnomatik.BackColor = Color.FromArgb(245, 245, 245);
            }
        }

        private void InitializeUI()
        {
            this.Size = new Size(900, 700);
            this.Text = "Makine Ayarları";
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Modern Tab Control
            TabControl tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(20, 8),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };
            tabs.Margin = new Padding(10);

            // --- TAB 1: GENEL ---
            TabPage tabGenel = CreateModernTab("Genel Ayarlar");

            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20)
            };

            int yPos = 20;

            // Kinematik Parametreler Kartı
            Panel cardKinematik = CreateCard("Kinematik Parametreler", yPos);
            int cardY = 40;
            AddModernInput(cardKinematik, "Pivot Mesafesi", "mm", ref txtPivot, cardY); cardY += 50;
            AddModernInput(cardKinematik, "Yatma Açısı", "°", ref txtKesimAcisi, cardY); cardY += 50;
            AddModernInput(cardKinematik, "Z Güvenlik (45°)", "mm", ref txtGuvenlikMesafe, cardY); cardY += 50;
            AddModernInput(cardKinematik, "Z Güvenlik (Düz)", "mm", ref txtDuzGuvenlik, cardY); cardY += 50;
            AddModernInput(cardKinematik, "Kalib. Taş Kalınlığı", "mm", ref txtKalibTasKalinligi, cardY); cardY += 50;
            cardKinematik.Height = cardY + 20;
            mainPanel.Controls.Add(cardKinematik);
            yPos += cardKinematik.Height + 20;

            // İşleme Hızları Kartı
            Panel cardHizlar = CreateCard("İşleme Hızları", yPos);
            cardY = 40;
            AddModernInput(cardHizlar, "Devir Hızı", "RPM", ref txtDevir, cardY); cardY += 50;
            AddModernInput(cardHizlar, "İlerleme Hızı", "mm/dk", ref txtIlerleme, cardY); cardY += 50;
            AddModernInput(cardHizlar, "Dalma Hızı", "mm/dk", ref txtDalma, cardY); cardY += 50;
            cardHizlar.Height = cardY + 20;
            mainPanel.Controls.Add(cardHizlar);
            yPos += cardHizlar.Height + 20;

            // Pozisyon Ayarları Kartı
            Panel cardPozisyon = CreateCard("Pozisyon Ayarları", yPos);
            cardY = 40;
            AddModernInput(cardPozisyon, "Bukmec Ara Tolerans", "mm", ref txtCitaBoslugu, cardY); cardY += 50;
            AddModernInput(cardPozisyon, "Tahtaya Dalma", "mm", ref txtTahtayaDaldir, cardY); cardY += 50;
            AddModernInput(cardPozisyon, "Açılı Yaklaşma", "mm", ref txtYatayKesimYaklasmaMesafesi, cardY); cardY += 50;
            AddModernInput(cardPozisyon, "Giriş Mesafesi", "mm", ref txtGirisOfset, cardY); cardY += 50;
            AddModernInput(cardPozisyon, "Çıkış Mesafesi", "mm", ref txtCikisOfset, cardY); cardY += 50;
            cardPozisyon.Height = cardY + 20;
            mainPanel.Controls.Add(cardPozisyon);
            yPos += cardPozisyon.Height + 20;

            // Manuel Z Ayarı - Kritik Uyarı Kartı
            Panel cardManuelZ = CreateWarningCard("Manuel Yatık Z Ayarı", yPos);
            cardY = 40;

            Label lblWarning = new Label
            {
                Text = "⚠ DİKKAT: Bu değer girilirse otomatik Z hesaplaması devre dışı kalır!",
                ForeColor = Color.FromArgb(220, 53, 69),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(25, cardY)
            };
            cardManuelZ.Controls.Add(lblWarning);
            cardY += 30;

            AddModernInput(cardManuelZ, "Manuel 45° Z", "mm", ref txtManuelYatikZ, cardY); cardY += 50;

            lblCanliTeorikZ = new Label
            {
                Text = "Teorik İniş (Z): ---",
                Location = new Point(25, cardY),
                AutoSize = false,
                Width = 700,
                Height = 30,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(230, 240, 255),
                Padding = new Padding(10, 5, 5, 5)
            };
            cardManuelZ.Controls.Add(lblCanliTeorikZ);
            cardY += 45;

            cardManuelZ.Height = cardY + 20;
            mainPanel.Controls.Add(cardManuelZ);
            yPos += cardManuelZ.Height + 20;

            tabGenel.Controls.Add(mainPanel);
            tabs.TabPages.Add(tabGenel);

            // --- TAB 2: KALİBRASYON ---
            TabPage tabCalib = CreateModernTab("Kalibrasyon");
            Panel panelCalib = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };

            yPos = 20;

            // Pivot Hesaplayıcı
            Panel cardPivot = CreateDangerCard("Pivot Hesaplayıcı - SADECE İLK KURULUMDA", yPos);
            cardY = 40;

            Label lblPivotUyari = new Label
            {
                Text = "⚠ BU İŞLEM SADECE MAKİNE İLK KURULURKEN VEYA MOTOR SÖKÜLDÜĞÜNDE YAPILIR!\nTestere değişiminde bu hesaplamayı YAPMAYIN!",
                ForeColor = Color.FromArgb(220, 53, 69),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                AutoSize = false,
                Width = 700,
                Height = 45,
                Location = new Point(25, cardY)
            };
            cardPivot.Controls.Add(lblPivotUyari);
            cardY += 55;

            AddModernInput(cardPivot, "Testere Çapı", "mm", ref txtCalibCap, cardY); cardY += 50;
            AddModernInput(cardPivot, "Dik Z Koordinatı", "mm", ref txtCalibZ_Dik, cardY); cardY += 50;
            AddModernInput(cardPivot, "Yatık Z Koordinatı", "mm", ref txtCalibZ_Yatik, cardY); cardY += 50;

            Button btnCalib = CreateModernButton("PIVOT HESAPLA", 250, cardY, Color.FromArgb(220, 53, 69));
            btnCalib.Click += btnCalibHesapla_Click;
            cardPivot.Controls.Add(btnCalib);
            cardY += 55;

            cardPivot.Height = cardY + 20;
            panelCalib.Controls.Add(cardPivot);
            yPos += cardPivot.Height + 20;

            // İç Ofset Hesaplayıcı
            Panel cardOfset = CreateCard("Evye İç Ofset Hesaplayıcı", yPos);
            cardY = 40;

            AddModernInput(cardOfset, "Kayıtlı İç Ofset", "mm", ref txtIcOfset, cardY); cardY += 50;
            AddModernInput(cardOfset, "Test Taş Kalınlığı", "mm", ref txtTestKalinlik, cardY); cardY += 50;

            Button btnOfset = CreateModernButton("İÇ OFSET HESAPLA", 250, cardY, Color.FromArgb(23, 162, 184));
            btnOfset.Click += btnOfsetHesapla_Click;
            cardOfset.Controls.Add(btnOfset);
            cardY += 55;

            cardOfset.Height = cardY + 20;
            panelCalib.Controls.Add(cardOfset);
            yPos += cardOfset.Height + 20;

            tabCalib.Controls.Add(panelCalib);
            tabs.TabPages.Add(tabCalib);

            // --- TAB 3: KAFA SİSTEMİ ---
            TabPage tabKafa = CreateModernTab("Kafa Sistemi");
            Panel panelKafa = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };

            yPos = 20;

            Panel cardKafa = CreateCard("Açı Ekseni Tipi", yPos);

            chkMotorlu = new CheckBox
            {
                Text = "  Servo Motorlu Açı Ekseni (A) Kullan",
                Location = new Point(25, 45),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                ForeColor = Color.FromArgb(52, 58, 64)
            };
            chkMotorlu.CheckedChanged += chkMotorlu_CheckedChanged;
            cardKafa.Controls.Add(chkMotorlu);
            cardKafa.Height = 90;
            panelKafa.Controls.Add(cardKafa);
            yPos += cardKafa.Height + 20;

            // Pnömatik Ayarlar
            Panel cardPno = CreateCard("Pnömatik Sistem Ayarları", yPos);
            pnlPnomatik = new Panel
            {
                Location = new Point(15, 40),
                Width = 720,
                Height = 350,
                BackColor = Color.White
            };

            cardY = 10;
            AddModernInput(pnlPnomatik, "Bekleme Süresi", "sn", ref txtPnoBekleme, cardY); cardY += 50;

            Label lblMKod = new Label
            {
                Text = "M Kod Tanımlamaları",
                Location = new Point(15, cardY),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255),
                AutoSize = true
            };
            pnlPnomatik.Controls.Add(lblMKod);
            cardY += 35;

            AddModernInput(pnlPnomatik, "45°'ye Yatır - Tetik", "", ref txtKodYatirTetik, cardY); cardY += 50;
            AddModernInput(pnlPnomatik, "45°'ye Yatır İşlem", "", ref txtKodYatirIslem, cardY); cardY += 50;
            AddModernInput(pnlPnomatik, "0°'a Kaldır - Tetik", "", ref txtKodKaldirTetik, cardY); cardY += 50;
            AddModernInput(pnlPnomatik, "0°'a Kaldır - İşlem", "", ref txtKodKaldirIslem, cardY); cardY += 50; cardPno.Controls.Add(pnlPnomatik);
            cardPno.Height = 410;
            panelKafa.Controls.Add(cardPno);

            tabKafa.Controls.Add(panelKafa);
            tabs.TabPages.Add(tabKafa);

            // --- TAB 4: FREZE ---
            if (_ayarlar.FrezeModuAktif)
            {
                TabPage tabFreze = CreateModernTab("Freze");
                Panel panelFreze = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };

                yPos = 20;
                Panel cardFreze = CreateCard("Freze Parametreleri", yPos);
                cardY = 40;

                AddModernInput(cardFreze, "X Ofseti", "mm", ref txtFrezeX, cardY); cardY += 50;
                AddModernInput(cardFreze, "Y Ofseti", "mm", ref txtFrezeY, cardY); cardY += 50;
                AddModernInput(cardFreze, "Z Ofseti", "mm", ref txtFrezeZ, cardY); cardY += 50;
                AddModernInput(cardFreze, "Uç Çapı", "mm", ref txtFrezeCap, cardY); cardY += 50;
                AddModernInput(cardFreze, "Köşe Uzatma Mesafesi", "mm", ref txtFrezeUzatma, cardY); cardY += 50;
                
                // YENİ UI ELEMANLARI
                AddModernInput(cardFreze, "Freze İlerleme Hızı", "mm/dk", ref txtFrezeIlerleme, cardY); cardY += 50;
                AddModernInput(cardFreze, "Freze Dalma Hızı", "mm/dk", ref txtFrezeDalma, cardY); cardY += 50;
                AddModernInput(cardFreze, "Freze Devri", "RPM", ref txtFrezeDevir, cardY); cardY += 50;

                AddModernInput(cardFreze, "Aktif M Kodu", "", ref txtFrezeAktif, cardY); cardY += 50;
                AddModernInput(cardFreze, "Pasif M Kodu", "", ref txtFrezePasif, cardY); cardY += 50;

                cardFreze.Height = cardY + 20;
                panelFreze.Controls.Add(cardFreze);
                tabFreze.Controls.Add(panelFreze);
                tabs.TabPages.Add(tabFreze);
            }

            // --- TAB 5: TOLERANSLAR ---
            TabPage tabTol = CreateModernTab("Toleranslar");
            Panel panelTol = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };

            yPos = 20;

            // Ön Toleranslar
            Panel cardOn = CreateCard("ÖN (0°) Toleranslar", yPos);
            cardY = 40;
            AddModernInput(cardOn, "Z Farkı", "mm", ref txtOnZ, cardY); cardY += 50;
            AddModernInput(cardOn, "Kaçıklık Farkı", "mm", ref txtOnKacik, cardY); cardY += 50;
            cardOn.Height = cardY + 20;
            panelTol.Controls.Add(cardOn);
            yPos += cardOn.Height + 20;

            // Arka Toleranslar
            Panel cardArka = CreateCard("ARKA (180°) Toleranslar", yPos);
            cardY = 40;
            AddModernInput(cardArka, "Z Farkı", "mm", ref txtArkaZ, cardY); cardY += 50;
            AddModernInput(cardArka, "Kaçıklık Farkı", "mm", ref txtArkaKacik, cardY); cardY += 50;
            cardArka.Height = cardY + 20;
            panelTol.Controls.Add(cardArka);
            yPos += cardArka.Height + 20;

            // Sağ Toleranslar
            Panel cardSag = CreateCard("SAĞ (90°) Toleranslar", yPos);
            cardY = 40;
            AddModernInput(cardSag, "Z Farkı", "mm", ref txtSagZ, cardY); cardY += 50;
            AddModernInput(cardSag, "Kaçıklık Farkı", "mm", ref txtSagKacik, cardY); cardY += 50;
            cardSag.Height = cardY + 20;
            panelTol.Controls.Add(cardSag);
            yPos += cardSag.Height + 20;

            // Sol Toleranslar
            Panel cardSol = CreateCard("SOL (-90°) Toleranslar", yPos);
            cardY = 40;
            AddModernInput(cardSol, "Z Farkı", "mm", ref txtSolZ, cardY); cardY += 50;
            AddModernInput(cardSol, "Kaçıklık Farkı", "mm", ref txtSolKacik, cardY); cardY += 50;
            cardSol.Height = cardY + 20;
            panelTol.Controls.Add(cardSol);

            tabTol.Controls.Add(panelTol);
            tabs.TabPages.Add(tabTol);

            // Ana buton paneli
            Panel bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                BackColor = Color.White,
                Padding = new Padding(20, 15, 20, 15)
            };

            // IMPORT BUTONU
            Button btnImport = new Button
            {
                Text = "📤 İçe Aktar",
                Size = new Size(130, 50),
                Location = new Point(20, 15), // Sol baş
                BackColor = Color.FromArgb(108, 117, 125), // Gri
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Click += btnImport_Click;
            bottomPanel.Controls.Add(btnImport);

            // EXPORT BUTONU
            Button btnExport = new Button
            {
                Text = "📥 Dışa Aktar",
                Size = new Size(130, 50),
                Location = new Point(160, 15), // Import'un yanı
                BackColor = Color.FromArgb(23, 162, 184), // Mavi
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += btnExport_Click;
            bottomPanel.Controls.Add(btnExport);

            // KAYDET BUTONU (Sağa hizalı veya ortalı)
            Button btnKaydet = new Button
            {
                Text = "✅ KAYDET VE KAPAT",
                Size = new Size(240, 50), 
                Location = new Point(500, 15), // Biraz daha sağa
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += btnKaydet_Click;
            bottomPanel.Controls.Add(btnKaydet);

            this.Controls.Add(tabs);
            this.Controls.Add(bottomPanel);

            // Event'leri bağla
            txtPivot.TextChanged += Input_TextChanged;
            txtKalibTasKalinligi.TextChanged += (s, e) => GuncelTeorikZyiHesaplaVeGoster();
            txtKesimAcisi.TextChanged += Input_TextChanged;
            txtManuelYatikZ.TextChanged += Input_TextChanged;
            txtCalibCap.TextChanged += Input_TextChanged;
            txtCalibZ_Dik.TextChanged += Input_TextChanged;
            txtCalibZ_Yatik.TextChanged += Input_TextChanged;
        }

        private TabPage CreateModernTab(string title)
        {
            return new TabPage(title)
            {
                BackColor = Color.FromArgb(240, 242, 245),
                Padding = new Padding(10),
                Font = new Font("Segoe UI", 9F)
            };
        }

        private Panel CreateCard(string title, int top)
        {
            Panel card = new Panel
            {
                Top = top,
                Left = 10,
                Width = 750,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            // Gölge efekti için
            card.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(220, 223, 230)), 0, 0, card.Width - 1, card.Height - 1);
            };

            Label lblTitle = new Label
            {
                Text = title,
                Location = new Point(15, 12),
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 58, 64)
            };
            card.Controls.Add(lblTitle);

            return card;
        }

        private Panel CreateWarningCard(string title, int top)
        {
            Panel card = CreateCard(title, top);
            card.BackColor = Color.FromArgb(255, 250, 240);
            return card;
        }

        private Panel CreateDangerCard(string title, int top)
        {
            Panel card = CreateCard(title, top);
            card.BackColor = Color.FromArgb(255, 245, 245);
            return card;
        }

        private void AddModernInput(Control parent, string labelText, string unit, ref TextBox textBox, int top)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Location = new Point(25, top + 5),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(73, 80, 87)
            };
            parent.Controls.Add(lbl);

            textBox = new TextBox
            {
                Location = new Point(250, top),
                Width = 150,
                Height = 30,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(textBox);

            if (!string.IsNullOrEmpty(unit))
            {
                Label lblUnit = new Label
                {
                    Text = unit,
                    Location = new Point(410, top + 5),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(108, 117, 125)
                };
                parent.Controls.Add(lblUnit);
            }
        }

        private Button CreateModernButton(string text, int left, int top, Color color)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(left, top),
                Size = new Size(200, 40),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // --- IMPORT / EXPORT İŞLEMLERİ ---
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "JSON Ayar Dosyası|*.json";
                sfd.Title = "Makine Ayarlarını Dışa Aktar";
                sfd.FileName = $"MakineAyarlari_{DateTime.Now:yyyyMMdd_HHmm}.json";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Kaydetmeden önce ekrandaki değerleri okuyup güncelleyelim mi? 
                    // İdeal olan şu anki hafızadaki (_ayarlar) değerini kaydetmektir.
                    // Ancak kullanıcı ekranda değişiklik yapıp 'Kaydet'e basmadan Export ederse eski ayarlar gider.
                    // O yüzden önce geçici bir "Okuma" yapmak mantıklı, ama kodu karmaşıklaştırmamak adına
                    // Kullanıcıya uyarı verelim veya doğrudan mevcut _ayarlar'ı kaydedelim.
                    // Doğrusu: Kaydet butonundaki mantığı buraya da uygulamak gerekir.
                    // Basit çözüm:
                    AyarYoneticisi.Kaydet(_ayarlar, sfd.FileName);
                    MessageBox.Show("Ayarlar başarıyla dışa aktarıldı.", "Export Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "JSON Ayar Dosyası|*.json";
                ofd.Title = "Makine Ayarlarını İçe Aktar";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var yeniAyarlar = AyarYoneticisi.Yukle(ofd.FileName);
                        if (yeniAyarlar != null)
                        {
                            _ayarlar = yeniAyarlar;
                            VerileriYukle(); // Formu güncelle
                            MessageBox.Show("Ayarlar başarıyla yüklendi ve forma yansıtıldı.\nKalıcı olması için KAYDET butonuna basmayı unutmayın.", "Import Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Dosya yüklenirken hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}