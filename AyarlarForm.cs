using System;
using System.Drawing;
using System.Windows.Forms;

namespace EVYELI4TARAFADA
{
    public partial class AyarlarForm : Form
    {
        private MakineAyarlari _ayarlar;

        // Kontroller
        private TextBox txtPivot, txtDevir, txtIlerleme, txtDalma, txtKesimAcisi, txtGuvenlikMesafe;
        private TextBox txtDuzGuvenlik; // YENİ
        private TextBox txtFrezeX, txtFrezeY, txtFrezeZ, txtFrezeCap, txtFrezeAktif, txtFrezePasif;

        // İç Ofset Hesaplayıcı
        private TextBox txtIcOfset, txtTestKalinlik;

        // Pivot Hesaplayıcı
        private TextBox txtCalibCap, txtCalibZ_Dik, txtCalibZ_Yatik;

        // Diğer Ayarlar
        private TextBox txtCitaBoslugu;
        private TextBox txtTahtayaDaldir;

        // Toleranslar
        private TextBox txtOnZ, txtOnKacik, txtArkaZ, txtArkaKacik;
        private TextBox txtSagZ, txtSagKacik, txtSolZ, txtSolKacik;

        public AyarlarForm()
        {
            // Ayarları ÖNCE yükle
            _ayarlar = AyarYoneticisi.Yukle();

            // Güvenlik Kontrolü (Null Check)
            if (_ayarlar == null) _ayarlar = new MakineAyarlari();
            if (_ayarlar.Freze == null) _ayarlar.Freze = new FrezeAyarlari();
            if (_ayarlar.Kalibrasyon == null) _ayarlar.Kalibrasyon = new Toleranslar();

            InitializeUI();
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            // _ayarlar nesnesi Constructor'da zaten güvenli yüklendi.

            // Genel
            txtPivot.Text = _ayarlar.PivotMesafesi.ToString();
            txtCitaBoslugu.Text = _ayarlar.TezgahCitaBoslugu.ToString();
            txtTahtayaDaldir.Text = _ayarlar.DalmaMiktari.ToString();

            txtDevir.Text = _ayarlar.DevirHizi.ToString();
            txtIlerleme.Text = _ayarlar.IlerlemeHizi.ToString();
            txtDalma.Text = _ayarlar.DalmaHizi.ToString();
            txtKesimAcisi.Text = _ayarlar.KesimAcisi.ToString();
            txtGuvenlikMesafe.Text = _ayarlar.GuvenlikMesafesi.ToString();
            txtDuzGuvenlik.Text = _ayarlar.DuzKesimGuvenlikMesafesi.ToString(); // YENİ

            txtIcOfset.Text = _ayarlar.EvyeIcOfset.ToString();

            if (_ayarlar.FrezeModuAktif)
            {

                // Freze
                txtFrezeX.Text = _ayarlar.Freze.X_Ofseti.ToString();
                txtFrezeY.Text = _ayarlar.Freze.Y_Ofseti.ToString();
                txtFrezeZ.Text = _ayarlar.Freze.Z_Ofseti.ToString();
                txtFrezeCap.Text = _ayarlar.Freze.Cap.ToString();
                txtFrezeAktif.Text = _ayarlar.Freze.AktifEtmeKodu;
                txtFrezePasif.Text = _ayarlar.Freze.PasifEtmeKodu;
            }

            // Toleranslar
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

            double cap = Oku(txtCalibCap);
            _ayarlar.TestereCapi = (cap > 0) ? cap : 350;

            _ayarlar.PivotMesafesi = Oku(txtPivot);
            _ayarlar.DevirHizi = Oku(txtDevir);
            _ayarlar.IlerlemeHizi = Oku(txtIlerleme);
            _ayarlar.DalmaHizi = Oku(txtDalma);
            _ayarlar.GuvenlikMesafesi = Oku(txtGuvenlikMesafe);
            _ayarlar.DuzKesimGuvenlikMesafesi = Oku(txtDuzGuvenlik); // YENİ

            _ayarlar.EvyeIcOfset = Oku(txtIcOfset);
            _ayarlar.TezgahCitaBoslugu = Oku(txtCitaBoslugu);
            _ayarlar.DalmaMiktari = Oku(txtTahtayaDaldir);

            double aci = Oku(txtKesimAcisi);
            _ayarlar.KesimAcisi = (aci > 0 && aci <= 90) ? aci : 45.0;

            // Güvenlik
            if (_ayarlar.Freze == null) _ayarlar.Freze = new FrezeAyarlari();
            _ayarlar.Freze.X_Ofseti = Oku(txtFrezeX);
            _ayarlar.Freze.Y_Ofseti = Oku(txtFrezeY);
            _ayarlar.Freze.Z_Ofseti = Oku(txtFrezeZ);
            _ayarlar.Freze.Cap = Oku(txtFrezeCap);
            _ayarlar.Freze.AktifEtmeKodu = txtFrezeAktif.Text;
            _ayarlar.Freze.PasifEtmeKodu = txtFrezePasif.Text;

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
            MessageBox.Show("Ayarlar kaydedildi.", "Bilgi");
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

                double testereCapi = testereCapiTXT > 0 ? testereCapiTXT: _ayarlar.TestereCapi;
                double yaricap = testereCapi / 2.0;
                double dikeyMesafe = yaricap - kalinlik;
                double ofset = (dikeyMesafe > 0) ? Math.Sqrt(Math.Pow(yaricap, 2) - Math.Pow(dikeyMesafe, 2)) : yaricap;

                txtIcOfset.Text = ofset.ToString("F2");
                MessageBox.Show($"Hesaplanan İç Ofset: {ofset:F2} mm", "Sonuç");
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnCalibHesapla_Click(object sender, EventArgs e)
        {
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

        private void InitializeUI()
        {
            this.Size = new Size(520, 760);
            this.Text = "Makine Ayarları";
            this.StartPosition = FormStartPosition.CenterParent;

            TabControl tabs = new TabControl { Dock = DockStyle.Top, Height = 630 };

            // TAB 1: GENEL
            TabPage tabGenel = new TabPage("Genel / Kinematik");
            AddLabelText(tabGenel, "Pivot Mesafesi (mm):", ref txtPivot, 20);
            AddLabelText(tabGenel, "Yatma Açısı (Derece):", ref txtKesimAcisi, 60);
            AddLabelText(tabGenel, "Z Güvenlik (45°):", ref txtGuvenlikMesafe, 100);
            AddLabelText(tabGenel, "Z Güvenlik (Düz/Freze):", ref txtDuzGuvenlik, 140); // YENİ

            AddLabelText(tabGenel, "Varsayılan Devir (S):", ref txtDevir, 180);
            AddLabelText(tabGenel, "Varsayılan İlerleme (F):", ref txtIlerleme, 220);
            AddLabelText(tabGenel, "Varsayılan Dalma (Z F):", ref txtDalma, 260);
            AddLabelText(tabGenel, "Bukmec Ara Toleransı:", ref txtCitaBoslugu, 300);
            AddLabelText(tabGenel, "Tahtaya Daldır (mm):", ref txtTahtayaDaldir, 340);

            // Pivot Hesaplayıcı
            GroupBox grpCalib = new GroupBox
            {
                Text = "Pivot Hesaplayıcı",
                Top = 380,
                Left = 15,
                Width = 460,
                Height = 100,
                BackColor = Color.WhiteSmoke
            };
            Label l1 = new Label { Text = "Testere Çapı:", Top = 25, Left = 10, AutoSize = true };
            txtCalibCap = new TextBox { Top = 22, Left = 90, Width = 50 };
            // GÜNCELLEME: Mevcut ayarı buraya doldur
            if (_ayarlar != null) txtCalibCap.Text = _ayarlar.TestereCapi.ToString();

            Label l2 = new Label { Text = "Dik Z:", Top = 25, Left = 150, AutoSize = true };
            txtCalibZ_Dik = new TextBox { Top = 22, Left = 190, Width = 50 };
            Label l3 = new Label { Text = "Yatık Z:", Top = 25, Left = 250, AutoSize = true };
            txtCalibZ_Yatik = new TextBox { Top = 22, Left = 300, Width = 50 };
            Button btnCalib = new Button { Text = "HESAPLA", Top = 55, Left = 150, Width = 100, Height = 30, BackColor = Color.Orange };
            // ... (Events bağlanmalı) ...
            btnCalib.Click += btnCalibHesapla_Click;

            grpCalib.Controls.Add(l1); grpCalib.Controls.Add(txtCalibCap);
            grpCalib.Controls.Add(l2); grpCalib.Controls.Add(txtCalibZ_Dik);
            grpCalib.Controls.Add(l3); grpCalib.Controls.Add(txtCalibZ_Yatik);
            grpCalib.Controls.Add(btnCalib);
            tabGenel.Controls.Add(grpCalib);

            // İç Ofset Ayarı
            GroupBox grpOfset = new GroupBox
            {
                Text = "Evye İç Ofset Ayarı",
                Top = 490,
                Left = 15,
                Width = 460,
                Height = 100,
                BackColor = Color.LightYellow
            };
            Label l4 = new Label { Text = "Kayıtlı Ofset:", Top = 25, Left = 10, AutoSize = true };
            txtIcOfset = new TextBox { Top = 22, Left = 100, Width = 80 };
            Label l5 = new Label { Text = "Taş Kalınlık:", Top = 60, Left = 10, AutoSize = true };
            txtTestKalinlik = new TextBox { Top = 57, Left = 100, Width = 80 };
            Button btnOfset = new Button { Text = "HESAPLA", Top = 55, Left = 200, Width = 100, Height = 25, BackColor = Color.CadetBlue };
            btnOfset.Click += btnOfsetHesapla_Click;

            grpOfset.Controls.Add(l4); grpOfset.Controls.Add(txtIcOfset);
            grpOfset.Controls.Add(l5); grpOfset.Controls.Add(txtTestKalinlik); grpOfset.Controls.Add(btnOfset);
            tabGenel.Controls.Add(grpOfset);

            tabs.TabPages.Add(tabGenel);

            // TAB 2: FREZE
            TabPage tabFreze = new TabPage("Freze");
            if (!_ayarlar.FrezeModuAktif)
            {
                tabFreze.Enabled = false;
                Label lblKilit = new Label { Text = "FREZE MODU KAPALI", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Arial", 14, FontStyle.Bold), ForeColor = Color.Red };
                tabFreze.Controls.Add(lblKilit);
            }
            else
            {
                AddLabelText(tabFreze, "X Ofseti:", ref txtFrezeX, 20);
                AddLabelText(tabFreze, "Y Ofseti:", ref txtFrezeY, 60);
                AddLabelText(tabFreze, "Z Ofseti:", ref txtFrezeZ, 100);
                AddLabelText(tabFreze, "Uç Çapı:", ref txtFrezeCap, 140);
                AddLabelText(tabFreze, "Aktif Kodu:", ref txtFrezeAktif, 180);
                AddLabelText(tabFreze, "Pasif Kodu:", ref txtFrezePasif, 220);
            }
            tabs.TabPages.Add(tabFreze);

            // TAB 3: TOLERANSLAR
            TabPage tabTol = new TabPage("Kalibrasyon");
            AddLabelText(tabTol, "ÖN - Z Farkı:", ref txtOnZ, 20);
            AddLabelText(tabTol, "ÖN - Kaçıklık Farkı:", ref txtOnKacik, 50);
            AddLabelText(tabTol, "ARKA - Z Farkı:", ref txtArkaZ, 100);
            AddLabelText(tabTol, "ARKA - Kaçıklık Farkı:", ref txtArkaKacik, 130);
            AddLabelText(tabTol, "SAĞ - Z Farkı:", ref txtSagZ, 180);
            AddLabelText(tabTol, "SAĞ - Kaçıklık Farkı:", ref txtSagKacik, 210);
            AddLabelText(tabTol, "SOL - Z Farkı:", ref txtSolZ, 260);
            AddLabelText(tabTol, "SOL - Kaçıklık Farkı:", ref txtSolKacik, 290);
            tabs.TabPages.Add(tabTol);

            Button btnKaydet = new Button { Text = "KAYDET", Top = 650, Left = 180, Width = 120, Height = 40, BackColor = Color.Green, ForeColor = Color.White };
            btnKaydet.Click += btnKaydet_Click;

            this.Controls.Add(tabs);
            this.Controls.Add(btnKaydet);
        }

        private void AddLabelText(TabPage page, string lbl, ref TextBox txt, int top)
        {
            Label l = new Label { Text = lbl, Top = top, Left = 20, AutoSize = true };
            txt = new TextBox { Top = top - 3, Left = 200, Width = 100 };
            page.Controls.Add(l);
            page.Controls.Add(txt);
        }
    }
}