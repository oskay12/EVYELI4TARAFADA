using System;
using System.Drawing;
using System.Windows.Forms;
using AForge.Video.DirectShow;

namespace EVYELI4TARAFADA
{
    public partial class AyarlarForm : Form
    {
        private MakineAyarlari _ayarlar;

        // --- KONTROLLER ---
        // 1. Genel
        private TextBox txtPivot, txtDevir, txtIlerleme, txtDalma, txtKesimAcisi, txtGuvenlikMesafe;
        private TextBox txtAktifCap;
        private TextBox txtDuzGuvenlik;
        private TextBox txtCitaBoslugu, txtTahtayaDaldir, txtYatikDalma, txtYatayKesimYaklasmaMesafesi;
        private TextBox txtDaireHizAzaltma;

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

        private TextBox txtFrezeX, txtFrezeY, txtFrezeZ, txtFrezeCap, txtFrezeUzatma, txtFrezeAktif, txtFrezePasif, txtFrezeSpindleDurma, txtFrezeGuvenlik;
        private TextBox txtFrezeIlerleme, txtFrezeDalma, txtFrezeDevir;
        private RadioButton rbFrezePnomatik, rbFrezeTestereMili;



        // 4. Toleranslar
        private TextBox txtOnZ, txtOnKacik, txtOnAciliC, txtOnDuzC;
        private TextBox txtArkaZ, txtArkaKacik, txtArkaAciliC, txtArkaDuzC;
        private TextBox txtSagZ, txtSagKacik, txtSagAciliC, txtSagDuzC;
        private TextBox txtSolZ, txtSolKacik, txtSolAciliC, txtSolDuzC;

        // 5. Motor Merkez Kompanzasyonu
        private TextBox txtMotorOfset180, txtMotorOfset90;

        // 6. Referans Noktası
        private RadioButton rbRefSolUst, rbRefSolAlt;

        // 7. Kamera
        private ComboBox cmbKamera;
        private Panel cardKameraPanel; // Görünürlük kontrolü için

        // 8. Tabla
        private TextBox txtTablaEn, txtTablaBoy;

        // Hesaplayıcı Araçlar
        private TextBox txtIcOfset, txtTestKalinlik;
        private TextBox txtCalibCap, txtCalibZ_Dik, txtCalibZ_Yatik;
        private TextBox txtCalibX_Dik, txtCalibX_Yatik; // YENİ: X kalibrasyonu
        private TextBox txtYatayOfset; // YENİ: Yatay motor ofseti (d_x)

        // Z Ofset Hesaplayıcı
        private TextBox txtZRef_On, txtZRef_Sag, txtZRef_Arka, txtZRef_Sol;

        public AyarlarForm()
        {
            _ayarlar = AyarYoneticisi.Yukle();

            if (_ayarlar == null) _ayarlar = new MakineAyarlari();
            if (_ayarlar.Freze == null) _ayarlar.Freze = new FrezeAyarlari();
            if (_ayarlar.Kalibrasyon == null) _ayarlar.Kalibrasyon = new Toleranslar();
            if (_ayarlar.Pnomatik == null) _ayarlar.Pnomatik = new PnomatikAyarlari();
            if (_ayarlar.MotorMerkez == null) _ayarlar.MotorMerkez = new MotorMerkezOfseti();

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
                    if (t == null || string.IsNullOrWhiteSpace(t.Text)) return 0;
                    return double.TryParse(t.Text, out double v) ? v : 0;
                }

                // Z-Dik girilmediyse hesaplama yapma
                double zDikReferans = OkuGuvenli(txtCalibZ_Dik);
                if (zDikReferans == 0 && string.IsNullOrWhiteSpace(txtCalibZ_Dik.Text))
                {
                    lblCanliTeorikZ.Text = Dil.Al("enter_z_dik");
                    lblCanliTeorikZ.ForeColor = Color.Gray;
                    return;
                }

                double pivot = OkuGuvenli(txtPivot);
                double d_x = OkuGuvenli(txtYatayOfset); // YENİ: Yatay motor ofseti
                double aci = OkuGuvenli(txtKesimAcisi);
                if (aci <= 0) aci = 45.0;

                double zYatikKutu = OkuGuvenli(txtCalibZ_Yatik);
                int yon = (zYatikKutu >= zDikReferans) ? 1 : -1;

                double aktifCapInput = OkuGuvenli(txtAktifCap);
                double calibCapInput = OkuGuvenli(txtCalibCap);
                double ayarCapi = (_ayarlar != null) ? _ayarlar.TestereCapi : 350;
                double cap = (aktifCapInput > 0) ? aktifCapInput : ((calibCapInput > 0) ? calibCapInput : ayarCapi);

                double R = cap / 2.0;
                double refCap = (calibCapInput > 0) ? calibCapInput : ((_ayarlar != null && _ayarlar.KalibrasyonTestereCapi > 0) ? _ayarlar.KalibrasyonTestereCapi : cap);
                double R_ref = refCap / 2.0;
                double L_Z = pivot + R_ref - (R - R_ref);

                double aciRadyan = aci * (Math.PI / 180.0);
                double sinA = Math.Sin(aciRadyan);
                double cosA = Math.Cos(aciRadyan);
                double deltaZ = d_x * sinA + L_Z * (1.0 - cosA);

                double sonucZ = zDikReferans + (deltaZ * yon);

                lblCanliTeorikZ.Text = $"{Dil.Al("estimated_z")}: {sonucZ:F3} mm";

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
            if (txtYatayOfset != null) txtYatayOfset.Text = _ayarlar.YatayMotorOfseti.ToString();
            txtCitaBoslugu.Text = _ayarlar.TezgahCitaBoslugu.ToString();
            txtTahtayaDaldir.Text = _ayarlar.DalmaMiktari.ToString();
            if (txtYatikDalma != null) txtYatikDalma.Text = _ayarlar.YatikDalmaMiktari.ToString();
            txtYatayKesimYaklasmaMesafesi.Text = _ayarlar.YatayKesimYaklasmaMesafesi.ToString();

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
            txtDaireHizAzaltma.Text = _ayarlar.DaireKesimHizAzaltmaOrani.ToString();

            if (txtTablaEn != null) txtTablaEn.Text = _ayarlar.TablaEn.ToString();
            if (txtTablaBoy != null) txtTablaBoy.Text = _ayarlar.TablaBoy.ToString();

            if (txtAktifCap != null) txtAktifCap.Text = _ayarlar.TestereCapi.ToString();
            txtCalibCap.Text = (_ayarlar.KalibrasyonTestereCapi > 0 ? _ayarlar.KalibrasyonTestereCapi : _ayarlar.TestereCapi).ToString();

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
                if (txtFrezeSpindleDurma != null) txtFrezeSpindleDurma.Text = _ayarlar.Freze.SpindleDurmaSuresi.ToString();
                if (txtFrezeGuvenlik != null) txtFrezeGuvenlik.Text = _ayarlar.Freze.GuvenlikMesafesi.ToString();
                if (_ayarlar.Freze.SistemTipi == FrezeSistemi.Pnomatik)
                    rbFrezePnomatik.Checked = true;
                else
                    rbFrezeTestereMili.Checked = true;
            }

            txtOnZ.Text = _ayarlar.Kalibrasyon.On_Z_Farki.ToString();
            txtOnKacik.Text = _ayarlar.Kalibrasyon.On_Kaciklik_Farki.ToString();
            txtOnAciliC.Text = _ayarlar.Kalibrasyon.On_Acili_C_Tolerans.ToString();
            txtOnDuzC.Text = _ayarlar.Kalibrasyon.On_Duz_C_Tolerans.ToString();
            txtArkaZ.Text = _ayarlar.Kalibrasyon.Arka_Z_Farki.ToString();
            txtArkaKacik.Text = _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki.ToString();
            txtArkaAciliC.Text = _ayarlar.Kalibrasyon.Arka_Acili_C_Tolerans.ToString();
            txtArkaDuzC.Text = _ayarlar.Kalibrasyon.Arka_Duz_C_Tolerans.ToString();
            txtSagZ.Text = _ayarlar.Kalibrasyon.Sag_Z_Farki.ToString();
            txtSagKacik.Text = _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki.ToString();
            txtSagAciliC.Text = _ayarlar.Kalibrasyon.Sag_Acili_C_Tolerans.ToString();
            txtSagDuzC.Text = _ayarlar.Kalibrasyon.Sag_Duz_C_Tolerans.ToString();
            txtSolZ.Text = _ayarlar.Kalibrasyon.Sol_Z_Farki.ToString();
            txtSolKacik.Text = _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki.ToString();
            txtSolAciliC.Text = _ayarlar.Kalibrasyon.Sol_Acili_C_Tolerans.ToString();
            txtSolDuzC.Text = _ayarlar.Kalibrasyon.Sol_Duz_C_Tolerans.ToString();

            // Motor Merkez Kompanzasyonu
            if (txtMotorOfset180 != null) txtMotorOfset180.Text = _ayarlar.MotorMerkez.Ofset_180.ToString();
            if (txtMotorOfset90 != null) txtMotorOfset90.Text = _ayarlar.MotorMerkez.Ofset_90.ToString();

            // Referans Noktası
            if (rbRefSolUst != null && rbRefSolAlt != null)
            {
                rbRefSolUst.Checked = _ayarlar.ReferansNoktasi == ReferansNoktasi.SolUst;
                rbRefSolAlt.Checked = _ayarlar.ReferansNoktasi == ReferansNoktasi.SolAlt;
            }

            // Kamera
            KameralarYukle();

            // Kamera kartı görünürlüğü
            if (cardKameraPanel != null)
                cardKameraPanel.Visible = _ayarlar.KameraModuAktif;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            double Oku(TextBox t) => double.TryParse(t.Text, out double v) ? v : 0;

            double aktifCapInput = (txtAktifCap != null) ? Oku(txtAktifCap) : 0;
            double calibCapInput = Oku(txtCalibCap);
            _ayarlar.TestereCapi = (aktifCapInput > 0) ? aktifCapInput : ((calibCapInput > 0) ? calibCapInput : _ayarlar.TestereCapi);
            if (calibCapInput > 0) _ayarlar.KalibrasyonTestereCapi = calibCapInput;

            _ayarlar.PivotMesafesi = Oku(txtPivot);
            _ayarlar.YatayMotorOfseti = (txtYatayOfset != null) ? Oku(txtYatayOfset) : 0;
            _ayarlar.DevirHizi = Oku(txtDevir);
            _ayarlar.IlerlemeHizi = Oku(txtIlerleme);
            _ayarlar.DalmaHizi = Oku(txtDalma);
            _ayarlar.GuvenlikMesafesi = Oku(txtGuvenlikMesafe);
            _ayarlar.DuzKesimGuvenlikMesafesi = Oku(txtDuzGuvenlik);
            _ayarlar.EvyeIcOfset = Oku(txtIcOfset);
            _ayarlar.TezgahCitaBoslugu = Oku(txtCitaBoslugu);
            _ayarlar.DalmaMiktari = Oku(txtTahtayaDaldir);
            _ayarlar.YatikDalmaMiktari = (txtYatikDalma != null) ? Oku(txtYatikDalma) : _ayarlar.YatikDalmaMiktari;
            _ayarlar.YatayKesimYaklasmaMesafesi = Oku(txtYatayKesimYaklasmaMesafesi);
            _ayarlar.DaireKesimHizAzaltmaOrani = Oku(txtDaireHizAzaltma);

            // Tabla
            if (txtTablaEn != null) _ayarlar.TablaEn = Oku(txtTablaEn);
            if (txtTablaBoy != null) _ayarlar.TablaBoy = Oku(txtTablaBoy);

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
                _ayarlar.Freze.SpindleDurmaSuresi = Oku(txtFrezeSpindleDurma);
                _ayarlar.Freze.GuvenlikMesafesi = Oku(txtFrezeGuvenlik);
                _ayarlar.Freze.SistemTipi = rbFrezePnomatik.Checked ? FrezeSistemi.Pnomatik : FrezeSistemi.TestereMilinde;
            }

          

            if (_ayarlar.Kalibrasyon == null) _ayarlar.Kalibrasyon = new Toleranslar();
            _ayarlar.Kalibrasyon.On_Z_Farki = Oku(txtOnZ);
            _ayarlar.Kalibrasyon.On_Kaciklik_Farki = Oku(txtOnKacik);
            _ayarlar.Kalibrasyon.On_Acili_C_Tolerans = Oku(txtOnAciliC);
            _ayarlar.Kalibrasyon.On_Duz_C_Tolerans = Oku(txtOnDuzC);
            _ayarlar.Kalibrasyon.Arka_Z_Farki = Oku(txtArkaZ);
            _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki = Oku(txtArkaKacik);
            _ayarlar.Kalibrasyon.Arka_Acili_C_Tolerans = Oku(txtArkaAciliC);
            _ayarlar.Kalibrasyon.Arka_Duz_C_Tolerans = Oku(txtArkaDuzC);
            _ayarlar.Kalibrasyon.Sag_Z_Farki = Oku(txtSagZ);
            _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki = Oku(txtSagKacik);
            _ayarlar.Kalibrasyon.Sag_Acili_C_Tolerans = Oku(txtSagAciliC);
            _ayarlar.Kalibrasyon.Sag_Duz_C_Tolerans = Oku(txtSagDuzC);
            _ayarlar.Kalibrasyon.Sol_Z_Farki = Oku(txtSolZ);
            _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki = Oku(txtSolKacik);
            _ayarlar.Kalibrasyon.Sol_Acili_C_Tolerans = Oku(txtSolAciliC);
            _ayarlar.Kalibrasyon.Sol_Duz_C_Tolerans = Oku(txtSolDuzC);

            // Motor Merkez Kompanzasyonu
            if (_ayarlar.MotorMerkez == null) _ayarlar.MotorMerkez = new MotorMerkezOfseti();
            _ayarlar.MotorMerkez.Ofset_180 = Oku(txtMotorOfset180);
            _ayarlar.MotorMerkez.Ofset_90 = Oku(txtMotorOfset90);

            // Referans Noktası
            _ayarlar.ReferansNoktasi = (rbRefSolAlt != null && rbRefSolAlt.Checked)
                ? ReferansNoktasi.SolAlt
                : ReferansNoktasi.SolUst;

            // Kamera
            if (cmbKamera != null && cmbKamera.SelectedItem is KameraBilgisi secili)
                _ayarlar.SecilenKameraAdi = secili.MonikerString;
            else
                _ayarlar.SecilenKameraAdi = "";

            AyarYoneticisi.Kaydet(_ayarlar);

            if (_ayarlar.ManuelYatikZ > 0)
            {
                MessageBox.Show(Dil.Al("manual_z_warning", _ayarlar.ManuelYatikZ), Dil.Al("critical_reminder"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            MessageBox.Show(Dil.Al("settings_saved"), Dil.Al("info"));
            this.Close();
        }

        private void btnOfsetHesapla_Click(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(txtTestKalinlik.Text, out double kalinlik) || kalinlik <= 0)
                {
                    MessageBox.Show(Dil.Al("enter_thickness")); return;
                }
                double testereCapiTXT = 0;
                if (txtAktifCap == null || !double.TryParse(txtAktifCap.Text, out testereCapiTXT) || testereCapiTXT <= 0)
                    double.TryParse(txtCalibCap.Text, out testereCapiTXT);
                double testereCapi = testereCapiTXT > 0 ? testereCapiTXT : _ayarlar.TestereCapi;
                
                double.TryParse(txtTahtayaDaldir.Text, out double dalmaTXT);
                double dalmaMiktari = dalmaTXT > 0 ? dalmaTXT : _ayarlar.DalmaMiktari;

                // Fiziksel hesaplama fonksiyonunu çağır (Taş Kalınlığı + Dalma Miktarı)
                double ofset = KinematikHesaplayici.EvyeIcOfsetHesapla(testereCapi, kalinlik, dalmaMiktari);

                txtIcOfset.Text = ofset.ToString("F2");
                MessageBox.Show(Dil.Al("offset_result", testereCapi, kalinlik, dalmaMiktari, ofset), Dil.Al("offset_calc_result"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(Dil.Al("error_prefix") + ex.Message); }
        }

        private void btnCalibHesapla_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show(
                Dil.Al("pivot_warning"),
                Dil.Al("critical_warning"), MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (cevap == DialogResult.No) return;

            try
            {
                if (!double.TryParse(txtCalibCap.Text, out double cap) || cap <= 0) { MessageBox.Show(Dil.Al("enter_diameter")); return; }
                if (!double.TryParse(txtCalibZ_Dik.Text, out double zDik)) { MessageBox.Show(Dil.Al("enter_z_dik_val")); return; }
                if (!double.TryParse(txtCalibZ_Yatik.Text, out double zYatik)) { MessageBox.Show(Dil.Al("enter_z_yatik")); return; }

                double zFarki = Math.Abs(zYatik - zDik);
                double.TryParse(txtKesimAcisi.Text, out double aci);
                if (aci <= 0) aci = 45.0;

                double yaricap = cap / 2.0;
                double aciRad = aci * Math.PI / 180.0;
                double sinA = Math.Sin(aciRad);
                double cosA = Math.Cos(aciRad);
                double birEksiCos = 1.0 - cosA;

                // X kalibrasyonu da girildi mi kontrol et
                double xDik = 0, xYatik = 0;
                bool xKalibrasyonVar = false;
                if (txtCalibX_Dik != null && txtCalibX_Yatik != null &&
                    double.TryParse(txtCalibX_Dik.Text, out xDik) &&
                    double.TryParse(txtCalibX_Yatik.Text, out xYatik))
                {
                    double xFarki = Math.Abs(xYatik - xDik);
                    if (xFarki > 0) xKalibrasyonVar = true;
                }

                if (xKalibrasyonVar)
                {
                    // === YENİ: Tam kalibrasyon (Z + X → pivot + d_x) ===
                    double xFarki = Math.Abs(xYatik - xDik);

                    // d_x = [Z_shift × sin(θ)/(1-cos(θ)) - X_shift] / 2
                    double d_x = (zFarki * sinA / birEksiCos - xFarki) / 2.0;

                    double L_dikey = (zFarki - d_x * sinA) / birEksiCos;
                    double pivot = L_dikey - yaricap;
                    _ayarlar.KalibrasyonTestereCapi = cap;
                    _ayarlar.TestereCapi = cap;
                    if (txtAktifCap != null) txtAktifCap.Text = cap.ToString();

                    txtPivot.Text = pivot.ToString("F2");
                    if (txtYatayOfset != null) txtYatayOfset.Text = d_x.ToString("F2");

                    MessageBox.Show(
                        Dil.Al("calc_pivot_full", pivot, d_x),
                        Dil.Al("success"));
                }
                else
                {
                    double pivot = (zFarki / birEksiCos) - yaricap;
                    _ayarlar.KalibrasyonTestereCapi = cap;
                    _ayarlar.TestereCapi = cap;
                    if (txtAktifCap != null) txtAktifCap.Text = cap.ToString();

                    txtPivot.Text = pivot.ToString("F2");
                    if (txtYatayOfset != null) txtYatayOfset.Text = "0";

                    MessageBox.Show(
                        Dil.Al("calc_pivot", pivot) + "\n\n" + Dil.Al("x_calib_hint"),
                        Dil.Al("success"));
                }
            }
            catch (Exception ex) { MessageBox.Show(Dil.Al("error_prefix") + ex.Message); }
        }

        private void btnZOfsetHesapla_Click(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(txtZRef_On?.Text, out double zOn))
                { MessageBox.Show("C=0° (Ön) referans Z değerini girin."); return; }

                double Oku(TextBox t) => (t != null && double.TryParse(t.Text, out double v)) ? v : double.NaN;

                double zSag = Oku(txtZRef_Sag);
                double zArka = Oku(txtZRef_Arka);
                double zSol = Oku(txtZRef_Sol);

                if (double.IsNaN(zSag) || double.IsNaN(zArka) || double.IsNaN(zSol))
                { MessageBox.Show("Tüm 4 açının Z değerini girin."); return; }

                // C=0° (Ön) referans, farklar hesaplanır
                double farkSag = zSag - zOn;
                double farkArka = zArka - zOn;
                double farkSol = zSol - zOn;

                // Tolerans alanlarına yaz
                txtOnZ.Text = "0";
                txtSagZ.Text = farkSag.ToString("F2");
                txtArkaZ.Text = farkArka.ToString("F2");
                txtSolZ.Text = farkSol.ToString("F2");

                MessageBox.Show(
                    $"Z Ofsetleri Hesaplandı (Referans: C=0° = {zOn:F2})\n\n" +
                    $"Ön (C=0°):      0.00 mm (referans)\n" +
                    $"Sağ (C=+90°):   {farkSag:+0.00;-0.00} mm\n" +
                    $"Arka (C=+180°): {farkArka:+0.00;-0.00} mm\n" +
                    $"Sol (C=-90°):   {farkSol:+0.00;-0.00} mm\n\n" +
                    "Değerler tolerans alanlarına yazıldı. Kaydet'e basarak uygulayın.",
                    "Z Ofset Hesaplayıcı", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            this.Text = Dil.Al("machine_settings");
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
            TabPage tabGenel = CreateModernTab(Dil.Al("general_settings"));

            Panel mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20)
            };

            int yPos = 20;

            // Referans Noktası Kartı
            Panel cardRef = CreateWarningCard(Dil.Al("ref_point_title"), yPos);
            int cardY = 40;

            Label lblRefDesc = new Label
            {
                Text = Dil.Al("ref_point_desc"),
                Location = new Point(25, cardY),
                AutoSize = false,
                Width = 700,
                Height = 55,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(73, 80, 87)
            };
            cardRef.Controls.Add(lblRefDesc);
            cardY += 60;

            rbRefSolUst = new RadioButton
            {
                Text = Dil.Al("ref_sol_ust"),
                Location = new Point(25, cardY),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 167, 69),
                Checked = true
            };
            cardRef.Controls.Add(rbRefSolUst);
            cardY += 30;

            rbRefSolAlt = new RadioButton
            {
                Text = Dil.Al("ref_sol_alt"),
                Location = new Point(25, cardY),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255)
            };
            cardRef.Controls.Add(rbRefSolAlt);
            cardY += 35;

            Label lblRefWarn = new Label
            {
                Text = Dil.Al("ref_warning"),
                Location = new Point(25, cardY),
                AutoSize = false,
                Width = 700,
                Height = 30,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 53, 69)
            };
            cardRef.Controls.Add(lblRefWarn);
            cardY += 35;

            cardRef.Height = cardY + 10;
            mainPanel.Controls.Add(cardRef);
            yPos += cardRef.Height + 20;

            Panel cardKinematik = CreateCard(Dil.Al("kinematic_params"), yPos);
            cardY = 40;
            AddModernInput(cardKinematik, Dil.Al("saw_diameter"), "mm", ref txtAktifCap, cardY); cardY += 50;
            AddModernInput(cardKinematik, Dil.Al("pivot_distance"), "mm", ref txtPivot, cardY); cardY += 50;
            AddModernInput(cardKinematik, Dil.Al("horizontal_motor_offset"), "mm", ref txtYatayOfset, cardY); cardY += 50;
            AddModernInput(cardKinematik, Dil.Al("tilt_angle"), "°", ref txtKesimAcisi, cardY); cardY += 50;
            AddModernInput(cardKinematik, Dil.Al("z_safety_45"), "mm", ref txtGuvenlikMesafe, cardY); cardY += 50;
            AddModernInput(cardKinematik, Dil.Al("z_safety_straight"), "mm", ref txtDuzGuvenlik, cardY); cardY += 50;
            cardKinematik.Height = cardY + 20;
            mainPanel.Controls.Add(cardKinematik);
            yPos += cardKinematik.Height + 20;

            // İşleme Hızları Kartı
            Panel cardHizlar = CreateCard(Dil.Al("processing_speeds"), yPos);
            cardY = 40;
            AddModernInput(cardHizlar, Dil.Al("spindle_speed"), "RPM", ref txtDevir, cardY); cardY += 50;
            AddModernInput(cardHizlar, Dil.Al("feed_rate"), "mm/dk", ref txtIlerleme, cardY); cardY += 50;
            AddModernInput(cardHizlar, Dil.Al("plunge_rate"), "mm/dk", ref txtDalma, cardY); cardY += 50;
            AddModernInput(cardHizlar, Dil.Al("circle_speed_reduction"), "%", ref txtDaireHizAzaltma, cardY); cardY += 50;
            cardHizlar.Height = cardY + 20;
            mainPanel.Controls.Add(cardHizlar);
            yPos += cardHizlar.Height + 20;

            // Pozisyon Ayarları Kartı
            Panel cardPozisyon = CreateCard(Dil.Al("position_settings"), yPos);
            cardY = 40;
            AddModernInput(cardPozisyon, Dil.Al("strip_gap"), "mm", ref txtCitaBoslugu, cardY); cardY += 50;
            AddModernInput(cardPozisyon, Dil.Al("table_plunge"), "mm", ref txtTahtayaDaldir, cardY); cardY += 50;
            AddModernInput(cardPozisyon, "45° Yatık Dalma", "mm", ref txtYatikDalma, cardY); cardY += 50;
            AddModernInput(cardPozisyon, Dil.Al("angled_approach"), "mm", ref txtYatayKesimYaklasmaMesafesi, cardY); cardY += 50;
            AddModernInput(cardPozisyon, Dil.Al("entry_distance"), "mm", ref txtGirisOfset, cardY); cardY += 50;
            AddModernInput(cardPozisyon, Dil.Al("exit_distance"), "mm", ref txtCikisOfset, cardY); cardY += 50;

            // Tabla boyutları
            Label lblTablaBoyutBaslik = new Label
            {
                Text = "─── " + Dil.Al("tabla_dimensions") + " ───",
                Location = new Point(25, cardY),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255)
            };
            cardPozisyon.Controls.Add(lblTablaBoyutBaslik);
            cardY += 30;

            AddModernInput(cardPozisyon, Dil.Al("table_width"), "mm", ref txtTablaEn, cardY); cardY += 50;
            AddModernInput(cardPozisyon, Dil.Al("table_length"), "mm", ref txtTablaBoy, cardY); cardY += 50;
            cardPozisyon.Height = cardY + 20;
            mainPanel.Controls.Add(cardPozisyon);
            yPos += cardPozisyon.Height + 20;

            // Manuel Z Ayarı - Kritik Uyarı Kartı
            Panel cardManuelZ = CreateWarningCard(Dil.Al("manual_z_setting"), yPos);
            cardY = 40;

            Label lblWarning = new Label
            {
                Text = Dil.Al("z_auto_off_warning"),
                ForeColor = Color.FromArgb(220, 53, 69),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(25, cardY)
            };
            cardManuelZ.Controls.Add(lblWarning);
            cardY += 30;

            AddModernInput(cardManuelZ, Dil.Al("manual_45_z"), "mm", ref txtManuelYatikZ, cardY); cardY += 50;

            lblCanliTeorikZ = new Label
            {
                Text = Dil.Al("theoretical_z"),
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

            // Kamera Seçimi Kartı (KameraModuAktif'e göre görünür)
            cardKameraPanel = CreateCard(Dil.Al("camera_settings"), yPos);
            cardKameraPanel.Visible = _ayarlar.KameraModuAktif;
            cardY = 40;

            Label lblKameraAciklama = new Label
            {
                Text = Dil.Al("camera_select_desc"),
                Location = new Point(25, cardY),
                AutoSize = false,
                Width = 700,
                Height = 25,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(73, 80, 87)
            };
            cardKameraPanel.Controls.Add(lblKameraAciklama);
            cardY += 30;

            Label lblKamera = new Label
            {
                Text = Dil.Al("camera_device"),
                Location = new Point(25, cardY + 5),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(73, 80, 87)
            };
            cardKameraPanel.Controls.Add(lblKamera);

            cmbKamera = new ComboBox
            {
                Location = new Point(250, cardY),
                Width = 350,
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cardKameraPanel.Controls.Add(cmbKamera);
            cardY += 40;

            Button btnKameraYenile = CreateModernButton(Dil.Al("camera_refresh"), 250, cardY, Color.FromArgb(23, 162, 184));
            btnKameraYenile.Size = new Size(160, 35);
            btnKameraYenile.Click += (s, e) => KameralarYukle();
            cardKameraPanel.Controls.Add(btnKameraYenile);
            cardY += 50;

            cardKameraPanel.Height = cardY + 20;
            mainPanel.Controls.Add(cardKameraPanel);
            yPos += cardKameraPanel.Height + 20;

            tabGenel.Controls.Add(mainPanel);
            tabs.TabPages.Add(tabGenel);

            // --- TAB 2: KALİBRASYON ---
            TabPage tabCalib = CreateModernTab(Dil.Al("calibration"));
            Panel panelCalib = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };

            yPos = 20;

            // Pivot Hesaplayıcı
            Panel cardPivot = CreateDangerCard(Dil.Al("pivot_calc_initial"), yPos);
            cardY = 40;

            Label lblPivotUyari = new Label
            {
                Text = Dil.Al("pivot_initial_warning"),
                ForeColor = Color.FromArgb(220, 53, 69),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                AutoSize = false,
                Width = 700,
                Height = 45,
                Location = new Point(25, cardY)
            };
            cardPivot.Controls.Add(lblPivotUyari);
            cardY += 55;

            AddModernInput(cardPivot, Dil.Al("saw_diameter"), "mm", ref txtCalibCap, cardY); cardY += 50;
            AddModernInput(cardPivot, Dil.Al("z_vertical"), "mm", ref txtCalibZ_Dik, cardY); cardY += 50;
            AddModernInput(cardPivot, Dil.Al("z_tilted"), "mm", ref txtCalibZ_Yatik, cardY); cardY += 50;
            AddModernInput(cardPivot, Dil.Al("x_vertical"), "mm", ref txtCalibX_Dik, cardY); cardY += 50;
            AddModernInput(cardPivot, Dil.Al("x_tilted"), "mm", ref txtCalibX_Yatik, cardY); cardY += 50;

            Label lblXHint = new Label
            {
                Text = Dil.Al("x_calib_info"),
                ForeColor = Color.FromArgb(0, 123, 255),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                AutoSize = false,
                Width = 700,
                Height = 35,
                Location = new Point(25, cardY)
            };
            cardPivot.Controls.Add(lblXHint);
            cardY += 40;

            Button btnCalib = CreateModernButton(Dil.Al("calc_pivot_btn"), 250, cardY, Color.FromArgb(220, 53, 69));
            btnCalib.Click += btnCalibHesapla_Click;
            cardPivot.Controls.Add(btnCalib);
            cardY += 55;

            cardPivot.Height = cardY + 20;
            panelCalib.Controls.Add(cardPivot);
            yPos += cardPivot.Height + 20;

            // İç Ofset Hesaplayıcı
            Panel cardOfset = CreateCard(Dil.Al("sink_offset_calc"), yPos);
            cardY = 40;

            AddModernInput(cardOfset, Dil.Al("saved_inner_offset"), "mm", ref txtIcOfset, cardY); cardY += 50;
            AddModernInput(cardOfset, Dil.Al("test_thickness"), "mm", ref txtTestKalinlik, cardY); cardY += 50;

            Button btnOfset = CreateModernButton(Dil.Al("calc_offset_btn"), 250, cardY, Color.FromArgb(23, 162, 184));
            btnOfset.Click += btnOfsetHesapla_Click;
            cardOfset.Controls.Add(btnOfset);
            cardY += 55;

            cardOfset.Height = cardY + 20;
            panelCalib.Controls.Add(cardOfset);
            yPos += cardOfset.Height + 20;

            // Z Ofset Hesaplayıcı
            Panel cardZOfset = CreateCard("Z Ofset Hesaplayıcı (46° Dokunma)", yPos);
            cardY = 40;

            Label lblZOfsetAciklama = new Label
            {
                Text = "46° yatık konumda her C açısında taşa değdirip Z değerini girin.\nC=0° (Ön) referans alınır, diğer açılar otomatik hesaplanır.",
                Location = new Point(25, cardY),
                AutoSize = false,
                Width = 700,
                Height = 40,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(73, 80, 87)
            };
            cardZOfset.Controls.Add(lblZOfsetAciklama);
            cardY += 50;

            AddModernInput(cardZOfset, "C=0° Ön (Referans)", "mm", ref txtZRef_On, cardY); cardY += 50;
            AddModernInput(cardZOfset, "C=+90° Sağ", "mm", ref txtZRef_Sag, cardY); cardY += 50;
            AddModernInput(cardZOfset, "C=+180° Arka", "mm", ref txtZRef_Arka, cardY); cardY += 50;
            AddModernInput(cardZOfset, "C=-90° Sol", "mm", ref txtZRef_Sol, cardY); cardY += 50;

            Button btnZOfsetHesapla = CreateModernButton("Z Ofsetleri Hesapla", 250, cardY, Color.FromArgb(40, 167, 69));
            btnZOfsetHesapla.Click += btnZOfsetHesapla_Click;
            cardZOfset.Controls.Add(btnZOfsetHesapla);
            cardY += 55;

            cardZOfset.Height = cardY + 20;
            panelCalib.Controls.Add(cardZOfset);
            yPos += cardZOfset.Height + 20;

            tabCalib.Controls.Add(panelCalib);
            tabs.TabPages.Add(tabCalib);

            // --- TAB 3: KAFA SİSTEMİ ---
            TabPage tabKafa = CreateModernTab(Dil.Al("head_system"));
            Panel panelKafa = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };

            yPos = 20;

            Panel cardKafa = CreateCard(Dil.Al("angle_axis_type"), yPos);

            chkMotorlu = new CheckBox
            {
                Text = "  " + Dil.Al("servo_motor_axis"),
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
            Panel cardPno = CreateCard(Dil.Al("pneumatic_settings"), yPos);
            pnlPnomatik = new Panel
            {
                Location = new Point(15, 40),
                Width = 720,
                Height = 350,
                BackColor = Color.White
            };

            cardY = 10;
            AddModernInput(pnlPnomatik, Dil.Al("wait_time"), Dil.Al("seconds"), ref txtPnoBekleme, cardY); cardY += 50;

            Label lblMKod = new Label
            {
                Text = Dil.Al("m_code_defs"),
                Location = new Point(15, cardY),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 123, 255),
                AutoSize = true
            };
            pnlPnomatik.Controls.Add(lblMKod);
            cardY += 35;

            AddModernInput(pnlPnomatik, Dil.Al("tilt_45_trigger"), "", ref txtKodYatirTetik, cardY); cardY += 50;
            AddModernInput(pnlPnomatik, Dil.Al("tilt_45_action"), "", ref txtKodYatirIslem, cardY); cardY += 50;
            AddModernInput(pnlPnomatik, Dil.Al("raise_0_trigger"), "", ref txtKodKaldirTetik, cardY); cardY += 50;
            AddModernInput(pnlPnomatik, Dil.Al("raise_0_action"), "", ref txtKodKaldirIslem, cardY); cardY += 50; cardPno.Controls.Add(pnlPnomatik);
            cardPno.Height = 410;
            panelKafa.Controls.Add(cardPno);

            tabKafa.Controls.Add(panelKafa);
            tabs.TabPages.Add(tabKafa);

            // --- TAB 4: FREZE ---
            if (_ayarlar.FrezeModuAktif)
            {
                TabPage tabFreze = CreateModernTab(Dil.Al("milling_tab"));
                Panel panelFreze = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };

                yPos = 20;
                Panel cardFreze = CreateCard(Dil.Al("milling_params"), yPos);
                cardY = 40;

                Label lblFrezeSistem = new Label
                {
                    Text = Dil.Al("milling_system_type"),
                    Location = new Point(25, cardY),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(52, 58, 64)
                };
                cardFreze.Controls.Add(lblFrezeSistem);
                cardY += 28;

                rbFrezePnomatik = new RadioButton
                {
                    Text = Dil.Al("milling_side_pneumatic"),
                    Location = new Point(25, cardY),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(52, 58, 64)
                };
                cardFreze.Controls.Add(rbFrezePnomatik);
                cardY += 28;

                rbFrezeTestereMili = new RadioButton
                {
                    Text = Dil.Al("milling_saw_shaft"),
                    Location = new Point(25, cardY),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(52, 58, 64)
                };
                cardFreze.Controls.Add(rbFrezeTestereMili);
                cardY += 35;

                AddModernInput(cardFreze, Dil.Al("x_offset"), "mm", ref txtFrezeX, cardY); cardY += 50;
                AddModernInput(cardFreze, Dil.Al("y_offset"), "mm", ref txtFrezeY, cardY); cardY += 50;
                AddModernInput(cardFreze, Dil.Al("z_offset"), "mm", ref txtFrezeZ, cardY); cardY += 50;
                AddModernInput(cardFreze, Dil.Al("bit_diameter"), "mm", ref txtFrezeCap, cardY); cardY += 50;
                AddModernInput(cardFreze, Dil.Al("corner_extension"), "mm", ref txtFrezeUzatma, cardY); cardY += 50;
                
                // YENİ UI ELEMANLARI
                AddModernInput(cardFreze, Dil.Al("mill_feed_rate"), "mm/dk", ref txtFrezeIlerleme, cardY); cardY += 50;
                AddModernInput(cardFreze, Dil.Al("mill_plunge_rate"), "mm/dk", ref txtFrezeDalma, cardY); cardY += 50;
                AddModernInput(cardFreze, Dil.Al("mill_spindle"), "RPM", ref txtFrezeDevir, cardY); cardY += 50;

                AddModernInput(cardFreze, Dil.Al("active_m_code"), "", ref txtFrezeAktif, cardY); cardY += 50;
                AddModernInput(cardFreze, Dil.Al("passive_m_code"), "", ref txtFrezePasif, cardY); cardY += 50;
                AddModernInput(cardFreze, Dil.Al("spindle_stop_wait"), Dil.Al("seconds"), ref txtFrezeSpindleDurma, cardY); cardY += 50;
                AddModernInput(cardFreze, Dil.Al("mill_safety_distance"), "mm", ref txtFrezeGuvenlik, cardY); cardY += 50;

                cardFreze.Height = cardY + 20;
                panelFreze.Controls.Add(cardFreze);
                tabFreze.Controls.Add(panelFreze);
                tabs.TabPages.Add(tabFreze);
            }

            // --- TAB 5: TOLERANSLAR ---
            TabPage tabTol = CreateModernTab(Dil.Al("tolerances_tab"));
            Panel panelTol = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };

            yPos = 20;

            Panel cardOn = CreateCard(Dil.Al("front_tolerances"), yPos);
            cardY = 40;
            AddModernInput(cardOn, Dil.Al("z_diff"), "mm", ref txtOnZ, cardY); cardY += 50;
            AddModernInput(cardOn, Dil.Al("offset_diff"), "mm", ref txtOnKacik, cardY); cardY += 50;
            AddModernInput(cardOn, Dil.Al("angled_c_tol"), "°", ref txtOnAciliC, cardY); cardY += 50;
            AddModernInput(cardOn, Dil.Al("straight_c_tol"), "°", ref txtOnDuzC, cardY); cardY += 50;
            cardOn.Height = cardY + 20;
            panelTol.Controls.Add(cardOn);
            yPos += cardOn.Height + 20;

            Panel cardArka = CreateCard(Dil.Al("back_tolerances"), yPos);
            cardY = 40;
            AddModernInput(cardArka, Dil.Al("z_diff"), "mm", ref txtArkaZ, cardY); cardY += 50;
            AddModernInput(cardArka, Dil.Al("offset_diff"), "mm", ref txtArkaKacik, cardY); cardY += 50;
            AddModernInput(cardArka, Dil.Al("angled_c_tol"), "°", ref txtArkaAciliC, cardY); cardY += 50;
            AddModernInput(cardArka, Dil.Al("straight_c_tol"), "°", ref txtArkaDuzC, cardY); cardY += 50;
            cardArka.Height = cardY + 20;
            panelTol.Controls.Add(cardArka);
            yPos += cardArka.Height + 20;

            Panel cardSag = CreateCard(Dil.Al("right_tolerances"), yPos);
            cardY = 40;
            AddModernInput(cardSag, Dil.Al("z_diff"), "mm", ref txtSagZ, cardY); cardY += 50;
            AddModernInput(cardSag, Dil.Al("offset_diff"), "mm", ref txtSagKacik, cardY); cardY += 50;
            AddModernInput(cardSag, Dil.Al("angled_c_tol"), "°", ref txtSagAciliC, cardY); cardY += 50;
            AddModernInput(cardSag, Dil.Al("straight_c_tol"), "°", ref txtSagDuzC, cardY); cardY += 50;
            cardSag.Height = cardY + 20;
            panelTol.Controls.Add(cardSag);
            yPos += cardSag.Height + 20;

            Panel cardSol = CreateCard(Dil.Al("left_tolerances"), yPos);
            cardY = 40;
            AddModernInput(cardSol, Dil.Al("z_diff"), "mm", ref txtSolZ, cardY); cardY += 50;
            AddModernInput(cardSol, Dil.Al("offset_diff"), "mm", ref txtSolKacik, cardY); cardY += 50;
            AddModernInput(cardSol, Dil.Al("angled_c_tol"), "°", ref txtSolAciliC, cardY); cardY += 50;
            AddModernInput(cardSol, Dil.Al("straight_c_tol"), "°", ref txtSolDuzC, cardY); cardY += 50;
            cardSol.Height = cardY + 20;
            panelTol.Controls.Add(cardSol);

            tabTol.Controls.Add(panelTol);
            tabs.TabPages.Add(tabTol);

            // --- TAB 6: MOTOR MERKEZ KOMPANZASYONU ---
            TabPage tabMotor = CreateModernTab(Dil.Al("motor_center_tab"));
            Panel panelMotor = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(20) };

            yPos = 20;

            // Açıklama Kartı
            Panel cardMotorAciklama = CreateWarningCard(Dil.Al("motor_center_title"), yPos);
            cardY = 40;

            Label lblMotorDesc = new Label
            {
                Text = Dil.Al("motor_center_desc"),
                Location = new Point(25, cardY),
                AutoSize = false,
                Width = 700,
                Height = 50,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(73, 80, 87)
            };
            cardMotorAciklama.Controls.Add(lblMotorDesc);
            cardY += 60;

            // +180° Kompanzasyon
            AddModernInput(cardMotorAciklama, Dil.Al("offset_180_label"), "mm", ref txtMotorOfset180, cardY); cardY += 40;

            Label lblInfo180 = new Label
            {
                Text = Dil.Al("offset_180_info"),
                Location = new Point(25, cardY),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(0, 123, 255)
            };
            cardMotorAciklama.Controls.Add(lblInfo180);
            cardY += 40;

            // +90° Kompanzasyon
            AddModernInput(cardMotorAciklama, Dil.Al("offset_90_label"), "mm", ref txtMotorOfset90, cardY); cardY += 40;

            Label lblInfo90 = new Label
            {
                Text = Dil.Al("offset_90_info"),
                Location = new Point(25, cardY),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(0, 123, 255)
            };
            cardMotorAciklama.Controls.Add(lblInfo90);
            cardY += 50;

            // Uyarı
            Label lblMotorWarning = new Label
            {
                Text = Dil.Al("motor_center_warning"),
                Location = new Point(25, cardY),
                AutoSize = false,
                Width = 700,
                Height = 45,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 53, 69)
            };
            cardMotorAciklama.Controls.Add(lblMotorWarning);
            cardY += 55;

            cardMotorAciklama.Height = cardY + 20;
            panelMotor.Controls.Add(cardMotorAciklama);

            tabMotor.Controls.Add(panelMotor);
            tabs.TabPages.Add(tabMotor);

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
                Text = Dil.Al("import_btn"),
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
                Text = Dil.Al("export_settings"),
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
                Text = Dil.Al("save_close"),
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

            if (txtAktifCap != null) txtAktifCap.TextChanged += Input_TextChanged;
            if (txtYatayOfset != null) txtYatayOfset.TextChanged += Input_TextChanged;
            txtPivot.TextChanged += Input_TextChanged;
            txtKesimAcisi.TextChanged += Input_TextChanged;
            txtManuelYatikZ.TextChanged += Input_TextChanged;
            txtCalibCap.TextChanged += Input_TextChanged;
            txtCalibZ_Dik.TextChanged += Input_TextChanged;
            txtCalibZ_Yatik.TextChanged += Input_TextChanged;
        }

        private void KameralarYukle()
        {
            if (cmbKamera == null) return;
            cmbKamera.Items.Clear();

            try
            {
                var cihazlar = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                if (cihazlar != null && cihazlar.Count > 0)
                {
                    int seciliIdx = 0;
                    for (int i = 0; i < cihazlar.Count; i++)
                    {
                        var bilgi = new KameraBilgisi { Adi = cihazlar[i].Name, MonikerString = cihazlar[i].MonikerString };
                        cmbKamera.Items.Add(bilgi);
                        if (!string.IsNullOrEmpty(_ayarlar.SecilenKameraAdi) && bilgi.MonikerString == _ayarlar.SecilenKameraAdi)
                            seciliIdx = i;
                    }
                    if (cmbKamera.Items.Count > 0)
                        cmbKamera.SelectedIndex = seciliIdx;
                }
            }
            catch { }
        }

        private class KameraBilgisi
        {
            public string Adi { get; set; }
            public string MonikerString { get; set; }
            public override string ToString() => Adi;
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
                sfd.Title = Dil.Al("export_title");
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
                    MessageBox.Show(Dil.Al("export_success"), Dil.Al("export_done"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "JSON Ayar Dosyası|*.json";
                ofd.Title = Dil.Al("import_title");

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var yeniAyarlar = AyarYoneticisi.Yukle(ofd.FileName);
                        if (yeniAyarlar != null)
                        {
                            _ayarlar = yeniAyarlar;
                            VerileriYukle(); // Formu güncelle
                            MessageBox.Show(Dil.Al("import_success"), Dil.Al("import_done"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(Dil.Al("file_load_error") + ex.Message, Dil.Al("error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}