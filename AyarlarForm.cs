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

        // 2. Kafa / Pnömatik
        private CheckBox chkMotorlu;
        private GroupBox grpPnomatik;
        private TextBox txtPnoBekleme;
        private TextBox txtKodYatirTetik, txtKodYatirIslem;
        private TextBox txtKodKaldirTetik, txtKodKaldirIslem;

        // 3. Freze (Checkbox YOK, sadece değerler)
        private TextBox txtFrezeX, txtFrezeY, txtFrezeZ, txtFrezeCap, txtFrezeAktif, txtFrezePasif;

        // 4. Toleranslar
        private TextBox txtOnZ, txtOnKacik, txtArkaZ, txtArkaKacik;
        private TextBox txtSagZ, txtSagKacik, txtSolZ, txtSolKacik;

        // Hesaplayıcı Araçlar
        private TextBox txtIcOfset, txtTestKalinlik;
        private TextBox txtCalibCap, txtCalibZ_Dik, txtCalibZ_Yatik;

        public AyarlarForm()
        {
            // Ayarları yükle
            _ayarlar = AyarYoneticisi.Yukle();

            // Null kontrolü
            if (_ayarlar == null) _ayarlar = new MakineAyarlari();
            if (_ayarlar.Freze == null) _ayarlar.Freze = new FrezeAyarlari();
            if (_ayarlar.Kalibrasyon == null) _ayarlar.Kalibrasyon = new Toleranslar();
            if (_ayarlar.Pnomatik == null) _ayarlar.Pnomatik = new PnomatikAyarlari();

            InitializeUI();
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            // --- GENEL ---
            txtPivot.Text = _ayarlar.PivotMesafesi.ToString();
            txtCitaBoslugu.Text = _ayarlar.TezgahCitaBoslugu.ToString();
            txtTahtayaDaldir.Text = _ayarlar.DalmaMiktari.ToString();
            txtYatayKesimYaklasmaMesafesi.Text = _ayarlar.YatayKesimYaklasmaMesafesi.ToString();
            txtDevir.Text = _ayarlar.DevirHizi.ToString();
            txtIlerleme.Text = _ayarlar.IlerlemeHizi.ToString();
            txtDalma.Text = _ayarlar.DalmaHizi.ToString();
            txtKesimAcisi.Text = _ayarlar.KesimAcisi.ToString();
            txtGuvenlikMesafe.Text = _ayarlar.GuvenlikMesafesi.ToString();
            txtDuzGuvenlik.Text = _ayarlar.DuzKesimGuvenlikMesafesi.ToString();
            txtIcOfset.Text = _ayarlar.EvyeIcOfset.ToString();

            // --- KAFA / PNÖMATİK ---
            chkMotorlu.Checked = _ayarlar.MotorluAciEkseni;
            txtPnoBekleme.Text = _ayarlar.Pnomatik.BeklemeSuresi.ToString();

            txtKodYatirTetik.Text = _ayarlar.Pnomatik.Kod_Yatir_Tetik;
            txtKodYatirIslem.Text = _ayarlar.Pnomatik.Kod_Yatir_Islem;

            txtKodKaldirTetik.Text = _ayarlar.Pnomatik.Kod_Kaldir_Tetik;
            txtKodKaldirIslem.Text = _ayarlar.Pnomatik.Kod_Kaldir_Islem;

            grpPnomatik.Enabled = !chkMotorlu.Checked;

            // --- FREZE ---
            txtFrezeX.Text = _ayarlar.Freze.X_Ofseti.ToString();
            txtFrezeY.Text = _ayarlar.Freze.Y_Ofseti.ToString();
            txtFrezeZ.Text = _ayarlar.Freze.Z_Ofseti.ToString();
            txtFrezeCap.Text = _ayarlar.Freze.Cap.ToString();
            txtFrezeAktif.Text = _ayarlar.Freze.AktifEtmeKodu;
            txtFrezePasif.Text = _ayarlar.Freze.PasifEtmeKodu;

            // --- TOLERANSLAR ---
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

            // Genel
            double cap = Oku(txtCalibCap);
            _ayarlar.TestereCapi = (cap > 0) ? cap : 350;
            _ayarlar.PivotMesafesi = Oku(txtPivot);
            _ayarlar.DevirHizi = Oku(txtDevir);
            _ayarlar.IlerlemeHizi = Oku(txtIlerleme);
            _ayarlar.DalmaHizi = Oku(txtDalma);
            _ayarlar.GuvenlikMesafesi = Oku(txtGuvenlikMesafe);
            _ayarlar.DuzKesimGuvenlikMesafesi = Oku(txtDuzGuvenlik);
            _ayarlar.EvyeIcOfset = Oku(txtIcOfset);
            _ayarlar.TezgahCitaBoslugu = Oku(txtCitaBoslugu);
            _ayarlar.DalmaMiktari = Oku(txtTahtayaDaldir);
            _ayarlar.YatayKesimYaklasmaMesafesi = Oku(txtYatayKesimYaklasmaMesafesi);

            double aci = Oku(txtKesimAcisi);
            _ayarlar.KesimAcisi = (aci > 0 && aci <= 90) ? aci : 45.0;

            // Kafa / Pnömatik
            _ayarlar.MotorluAciEkseni = chkMotorlu.Checked;
            if (_ayarlar.Pnomatik == null) _ayarlar.Pnomatik = new PnomatikAyarlari();

            _ayarlar.Pnomatik.BeklemeSuresi = Oku(txtPnoBekleme);
            _ayarlar.Pnomatik.Kod_Yatir_Tetik = txtKodYatirTetik.Text;
            _ayarlar.Pnomatik.Kod_Yatir_Islem = txtKodYatirIslem.Text;
            _ayarlar.Pnomatik.Kod_Kaldir_Tetik = txtKodKaldirTetik.Text;
            _ayarlar.Pnomatik.Kod_Kaldir_Islem = txtKodKaldirIslem.Text;

            // Freze
            if (_ayarlar.Freze == null) _ayarlar.Freze = new FrezeAyarlari();

            _ayarlar.Freze.X_Ofseti = Oku(txtFrezeX);
            _ayarlar.Freze.Y_Ofseti = Oku(txtFrezeY);
            _ayarlar.Freze.Z_Ofseti = Oku(txtFrezeZ);
            _ayarlar.Freze.Cap = Oku(txtFrezeCap);
            _ayarlar.Freze.AktifEtmeKodu = txtFrezeAktif.Text;
            _ayarlar.Freze.PasifEtmeKodu = txtFrezePasif.Text;

            // Toleranslar
            if (_ayarlar.Kalibrasyon == null) _ayarlar.Kalibrasyon = new Toleranslar();
            _ayarlar.Kalibrasyon.On_Z_Farki = Oku(txtOnZ);
            _ayarlar.Kalibrasyon.On_Kaciklik_Farki = Oku(txtOnKacik);
            _ayarlar.Kalibrasyon.Arka_Z_Farki = Oku(txtArkaZ);
            _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki = Oku(txtArkaKacik);
            _ayarlar.Kalibrasyon.Sag_Z_Farki = Oku(txtSagZ);
            _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki = Oku(txtSagKacik);
            _ayarlar.Kalibrasyon.Sol_Z_Farki = Oku(txtSolZ);
            _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki = Oku(txtSolKacik);

            // Diske Kaydet
            AyarYoneticisi.Kaydet(_ayarlar);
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

        private void chkMotorlu_CheckedChanged(object sender, EventArgs e)
        {
            grpPnomatik.Enabled = !chkMotorlu.Checked;
        }

        private void InitializeUI()
        {
            this.Size = new Size(540, 780);
            this.Text = "Makine Ayarları";
            this.StartPosition = FormStartPosition.CenterParent;

            TabControl tabs = new TabControl { Dock = DockStyle.Top, Height = 650 };

            // --- TAB 1: GENEL ---
            TabPage tabGenel = new TabPage("Genel / Kinematik");
            AddLabelText(tabGenel, "Pivot Mesafesi (mm):", ref txtPivot, 20);
            AddLabelText(tabGenel, "Yatma Açısı (Derece):", ref txtKesimAcisi, 60);
            AddLabelText(tabGenel, "Z Güvenlik (45°):", ref txtGuvenlikMesafe, 100);
            AddLabelText(tabGenel, "Z Güvenlik (Düz/Freze):", ref txtDuzGuvenlik, 140);
            AddLabelText(tabGenel, "Varsayılan Devir (S):", ref txtDevir, 180);
            AddLabelText(tabGenel, "Varsayılan İlerleme (F):", ref txtIlerleme, 220);
            AddLabelText(tabGenel, "Varsayılan Dalma (Z F):", ref txtDalma, 260);
            AddLabelText(tabGenel, "Bukmec Ara Toleransı:", ref txtCitaBoslugu, 300);
            AddLabelText(tabGenel, "Tahtaya Daldır (mm):", ref txtTahtayaDaldir, 340);
            AddLabelText(tabGenel, "Açılı Kesim Dalma Mesafesi(mm):", ref txtYatayKesimYaklasmaMesafesi, 380);

            // Pivot Hesaplayıcı
            GroupBox grpCalib = new GroupBox
            {
                Text = "Pivot Hesaplayıcı",
                Top = 420,
                Left = 15,
                Width = 480,
                Height = 100,
                BackColor = Color.WhiteSmoke
            };
            Label l1 = new Label { Text = "Testere Çapı:", Top = 25, Left = 10, AutoSize = true };
            txtCalibCap = new TextBox { Top = 22, Left = 90, Width = 50 };
            if (_ayarlar != null) txtCalibCap.Text = _ayarlar.TestereCapi.ToString();

            Label l2 = new Label { Text = "Dik Z:", Top = 25, Left = 150, AutoSize = true };
            txtCalibZ_Dik = new TextBox { Top = 22, Left = 190, Width = 50 };
            Label l3 = new Label { Text = "Yatık Z:", Top = 25, Left = 250, AutoSize = true };
            txtCalibZ_Yatik = new TextBox { Top = 22, Left = 300, Width = 50 };
            Button btnCalib = new Button { Text = "HESAPLA", Top = 55, Left = 150, Width = 100, Height = 30, BackColor = Color.Orange };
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
                Top = 530,
                Left = 15,
                Width = 480,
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

            // --- TAB 2: KAFA AYARLARI ---
            TabPage tabKafa = new TabPage("Kafa / Açı Sistemi");
            chkMotorlu = new CheckBox { Text = "Servo Motorlu Açı Ekseni (A) Var", Top = 20, Left = 20, AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };
            chkMotorlu.CheckedChanged += chkMotorlu_CheckedChanged;
            tabKafa.Controls.Add(chkMotorlu);

            grpPnomatik = new GroupBox { Text = "Pnömatik (Valfli) Sistem Parametreleri", Top = 60, Left = 15, Width = 480, Height = 300 };
            AddLabelTextToGroup(grpPnomatik, "Bekleme Süresi (Sn):", ref txtPnoBekleme, 30);
            Label lblBilgi = new Label { Text = "Makine M Kodlarını Aşağıya Tanımlayınız:", Top = 70, Left = 20, AutoSize = true, ForeColor = Color.Blue };
            grpPnomatik.Controls.Add(lblBilgi);
            AddLabelTextToGroup(grpPnomatik, "45'e Yatır - 1. Tetik (Örn: M61):", ref txtKodYatirTetik, 100);
            AddLabelTextToGroup(grpPnomatik, "45'e Yatır - 2. İşlem (Örn: M60):", ref txtKodYatirIslem, 140);
            AddLabelTextToGroup(grpPnomatik, "0'a Kaldır - 1. Tetik (Örn: M62):", ref txtKodKaldirTetik, 190);
            AddLabelTextToGroup(grpPnomatik, "0'a Kaldır - 2. İşlem (Örn: M63):", ref txtKodKaldirIslem, 230);
            tabKafa.Controls.Add(grpPnomatik);
            tabs.TabPages.Add(tabKafa);

            // --- TAB 3: FREZE (KOŞULLU EKLEME) ---
            TabPage tabFreze = new TabPage("Freze");
            AddLabelText(tabFreze, "X Ofseti:", ref txtFrezeX, 20);
            AddLabelText(tabFreze, "Y Ofseti:", ref txtFrezeY, 60);
            AddLabelText(tabFreze, "Z Ofseti:", ref txtFrezeZ, 100);
            AddLabelText(tabFreze, "Uç Çapı:", ref txtFrezeCap, 140);
            AddLabelText(tabFreze, "Aktif Kodu:", ref txtFrezeAktif, 180);
            AddLabelText(tabFreze, "Pasif Kodu:", ref txtFrezePasif, 220);

            // DÜZELTME BURADA: Sadece Freze Modu Aktifse Sekmeyi Ekle
            if (_ayarlar.FrezeModuAktif)
            {
                tabs.TabPages.Add(tabFreze);
            }

            // --- TAB 4: KALİBRASYON ---
            TabPage tabTol = new TabPage("Kalibrasyon");
            AddLabelText(tabTol, "ÖN 0° - Z Farkı:", ref txtOnZ, 20);
            AddLabelText(tabTol, "ÖN 0° - Kaçıklık Farkı:", ref txtOnKacik, 50);
            AddLabelText(tabTol, "ARKA 180° - Z Farkı:", ref txtArkaZ, 100);
            AddLabelText(tabTol, "ARKA 180° - Kaçıklık Farkı:", ref txtArkaKacik, 130);
            AddLabelText(tabTol, "SAĞ 90° - Z Farkı:", ref txtSagZ, 180);
            AddLabelText(tabTol, "SAĞ 90° - Kaçıklık Farkı:", ref txtSagKacik, 210);
            AddLabelText(tabTol, "SOL -90° - Z Farkı:", ref txtSolZ, 260);
            AddLabelText(tabTol, "SOL -90° - Kaçıklık Farkı:", ref txtSolKacik, 290);
            tabs.TabPages.Add(tabTol);

            Button btnKaydet = new Button { Text = "KAYDET", Top = 660, Left = 200, Width = 120, Height = 40, BackColor = Color.Green, ForeColor = Color.White };
            btnKaydet.Click += btnKaydet_Click;

            this.Controls.Add(tabs);
            this.Controls.Add(btnKaydet);
        }

        private void AddLabelText(TabPage page, string lbl, ref TextBox txt, int top)
        {
            Label l = new Label { Text = lbl, Top = top, Left = 20, AutoSize = true };
            txt = new TextBox { Top = top - 3, Left = 220, Width = 100 };
            page.Controls.Add(l);
            page.Controls.Add(txt);
        }

        private void AddLabelTextToGroup(GroupBox grp, string lbl, ref TextBox txt, int top)
        {
            Label l = new Label { Text = lbl, Top = top, Left = 20, AutoSize = true };
            txt = new TextBox { Top = top - 3, Left = 250, Width = 100 };
            grp.Controls.Add(l);
            grp.Controls.Add(txt);
        }
    }
}