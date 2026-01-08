using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace EVYELI4TARAFADA
{
    public class KesimMotoru
    {
        private MakineAyarlari _ayarlar;
        private GCodeUretici _gcode;
        private struct PointD { public double X; public double Y; public PointD(double x, double y) { X = x; Y = y; } }

        public KesimMotoru(MakineAyarlari ayarlar)
        {
            _ayarlar = ayarlar;
            _gcode = new GCodeUretici();
        }

        // --- KAFA HAREKETLERİ ---
        private void KafayiYatir(double cAcisi, double hedefAci)
        {
            _gcode.HizliGit(c: cAcisi);
            if (_ayarlar.MotorluAciEkseni) _gcode.HizliGit(a: -hedefAci);
            else
            {
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Yatir_Tetik)) _gcode.KodEkle(_ayarlar.Pnomatik.Kod_Yatir_Tetik);
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Yatir_Islem)) _gcode.KodEkle($"{_ayarlar.Pnomatik.Kod_Yatir_Islem} (Kafa Yatiyor)");
                if (_ayarlar.Pnomatik.BeklemeSuresi > 0) _gcode.KodEkle($"G4 P{_ayarlar.Pnomatik.BeklemeSuresi}");
            }
        }

        private void KafayiKaldir(double cAcisi)
        {
            if (_ayarlar.MotorluAciEkseni) { _gcode.HizliGit(a: 0); _gcode.HizliGit(c: cAcisi); }
            else
            {
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Kaldir_Tetik)) _gcode.KodEkle(_ayarlar.Pnomatik.Kod_Kaldir_Tetik);
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Kaldir_Islem)) _gcode.KodEkle($"{_ayarlar.Pnomatik.Kod_Kaldir_Islem} (Kafa Kalkiyor)");
                if (_ayarlar.Pnomatik.BeklemeSuresi > 0) _gcode.KodEkle($"G4 P{_ayarlar.Pnomatik.BeklemeSuresi}");
                _gcode.HizliGit(c: cAcisi);
            }
        }

        // --- ANA G-CODE ÜRETİMİ ---
        public void GCodeDosyasiOlustur(TasBilgisi tas, KesimPlani plan, string dosyaYolu)
        {
            // 1. GÜVENLİK YÜKSEKLİKLERİ
            double tahtaYuzeyiZ = -tas.TablaReferansMesafesi;
            double tasUstuZ = tahtaYuzeyiZ + tas.GercekKalinlik;
            double kafaYatmaGuvenlikZ = _ayarlar.GuvenlikMesafesi;
            double duzGuvenliZ = tasUstuZ + _ayarlar.DuzKesimGuvenlikMesafesi;
            if (duzGuvenliZ > kafaYatmaGuvenlikZ) duzGuvenliZ = kafaYatmaGuvenlikZ;

            _gcode.BaslangicKodlari(_ayarlar.DevirHizi, _ayarlar.IlerlemeHizi, kafaYatmaGuvenlikZ);
            OfsetSonucu teorikOfset = KinematikHesaplayici.OfsetleriHesapla(_ayarlar, tas.GercekKalinlik);

            double yArka = 0; double yOn = -tas.Boy; double xSol = 0; double xSag = tas.En;
            double duzKesimZ = tahtaYuzeyiZ - tas.DalmaMiktari;
            double kesimAcisi = _ayarlar.KesimAcisi > 0 ? _ayarlar.KesimAcisi : 45.0;
            double aciRadyan = kesimAcisi * (Math.PI / 180.0);
            double tanAci = Math.Tan(aciRadyan);

            double GIRIS_PAYI = _ayarlar.GirisOfseti > 0 ? _ayarlar.GirisOfseti : 10.0;
            double CIKIS_PAYI = _ayarlar.CikisOfseti > 0 ? _ayarlar.CikisOfseti : 10.0;

            // =============================================================================
            // A) ÇITA (DAMAR TAKİBİ) KESİMLERİ 
            // =============================================================================
            // DAMAR FARKI İPTAL EDİLDİ. 
            // Sadece Boşluk ve Genişlik ile "Zincirleme" hesap yapılıyor.

            double CITA_ARA_BOSLUK = _ayarlar.TezgahCitaBoslugu > 0 ? _ayarlar.TezgahCitaBoslugu : 0;

            if (tas.CitaGenisligi > 0)
            {
                // 1. ADIM MESAFESİ: Tezgah sınırından ne kadar uzaklaşacağız?
                // = Bıçak Payı + Boşluk
                double adim1_45lik = tas.TesterePayi + CITA_ARA_BOSLUK;

                // 2. ADIM MESAFESİ: 45'lik kesimden ne kadar daha uzaklaşacağız?
                // = Çıta Genişliği + Boşluk (Güvenlik payı olarak yine boşluk kadar açıyoruz)
                double adim2_Duz = tas.CitaGenisligi + CITA_ARA_BOSLUK;

                // -------------------------------------------------------------------------
                // 1. SOL ÇITA (Tezgah: -90 / Çıta: +90) -> Ters Açı
                // -------------------------------------------------------------------------
                if (plan.Kenar1_Cita)
                {
                    // A) DÜZ KESİM (Kaba Kesim) -> En uzağa git
                    // Konum: xSol - (Adım1 + Adım2)
                    double xDuzleme = xSol - adim1_45lik - adim2_Duz;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ); KafayiKaldir(-90);
                    _gcode.HizliGit(x: xDuzleme, y: yArka + GIRIS_PAYI); _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ);

                    // B) 45 KESİM (NET/PERDAH) -> +90 Derece
                    // Konum: xSol - Adım1
                    double xCita45 = xSol - adim1_45lik;

                    double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki; // +90 (Sağ) ayarı
                    double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;

                    // Bıçak +90 (/) durduğu için, ofseti EKLİYORUZ.
                    double xHedef = xCita45 + xyOfset;

                    double zHedef = (_ayarlar.ManuelYatikZ > 0) ? _ayarlar.ManuelYatikZ : (duzKesimZ + zOfset);
                    double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                    double xBaslangic = xHedef + (zFarkiKisa * tanAci);

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ); KafayiYatir(90, kesimAcisi);
                    _gcode.HizliGit(x: xBaslangic, y: yOn - GIRIS_PAYI); _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yArka + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2); _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                }

                // -------------------------------------------------------------------------
                // 2. ÖN ÇITA (Tezgah: 0 / Çıta: 180) -> Ters Açı
                // -------------------------------------------------------------------------
                if (plan.Kenar2_Cita)
                {
                    // A) DÜZ KESİM
                    double yDuzleme = yOn - adim1_45lik - adim2_Duz;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ); KafayiKaldir(0);
                    _gcode.HizliGit(x: xSol - GIRIS_PAYI, y: yDuzleme); _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ);

                    // B) 45 KESİM -> 180 Derece (Arkaya Yatık)
                    double yCita45 = yOn - adim1_45lik;

                    double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki; // 180 (Arka) ayarı
                    double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;

                    double yHedef = yCita45 + xyOfset;

                    double zHedef = (_ayarlar.ManuelYatikZ > 0) ? _ayarlar.ManuelYatikZ : (duzKesimZ + zOfset);
                    double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                    double yBaslangic = yHedef + (zFarkiKisa * tanAci);

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ); KafayiYatir(180, kesimAcisi);
                    _gcode.HizliGit(x: xSag + GIRIS_PAYI, y: yBaslangic); _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSol - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2); _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                }

                // -------------------------------------------------------------------------
                // 3. SAĞ ÇITA (Tezgah: +90 / Çıta: -90) -> Ters Açı
                // -------------------------------------------------------------------------
                if (plan.Kenar3_Cita)
                {
                    // A) DÜZ KESİM
                    double xDuzleme = xSag + adim1_45lik + adim2_Duz;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ); KafayiKaldir(-90);
                    _gcode.HizliGit(x: xDuzleme, y: yArka + GIRIS_PAYI); _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ);

                    // B) 45 KESİM -> -90 Derece
                    double xCita45 = xSag + adim1_45lik;

                    double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki; // -90 (Sol) ayarı
                    double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;

                    // Bıçak -90 (\) durduğu için ofseti ÇIKARIYORUZ.
                    double xHedef = xCita45 - xyOfset;

                    double zHedef = (_ayarlar.ManuelYatikZ > 0) ? _ayarlar.ManuelYatikZ : (duzKesimZ + zOfset);
                    double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                    double xBaslangic = xHedef - (zFarkiKisa * tanAci);

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ); KafayiYatir(-90, kesimAcisi);
                    _gcode.HizliGit(x: xBaslangic, y: yArka + GIRIS_PAYI); _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2); _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                }

                // -------------------------------------------------------------------------
                // 4. ARKA ÇITA (Tezgah: 180 / Çıta: 0) -> Ters Açı
                // -------------------------------------------------------------------------
                if (plan.Kenar4_Cita)
                {
                    // A) DÜZ KESİM
                    double yDuzleme = yArka + adim1_45lik + adim2_Duz;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ); KafayiKaldir(0);
                    _gcode.HizliGit(x: xSol - GIRIS_PAYI, y: yDuzleme); _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ);

                    // B) 45 KESİM -> 0 Derece (Dik)
                    double yCita45 = yArka + adim1_45lik;

                    double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki; // 0 (Ön) ayarı
                    double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki;

                    double yHedef = yCita45 - xyOfset;

                    double zHedef = (_ayarlar.ManuelYatikZ > 0) ? _ayarlar.ManuelYatikZ : (duzKesimZ + zOfset);
                    double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                    double yBaslangic = yHedef - (zFarkiKisa * tanAci);

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ); KafayiYatir(0, kesimAcisi);
                    _gcode.HizliGit(x: xSol - GIRIS_PAYI, y: yBaslangic); _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2); _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                }
            }

            // =========================================================
            // B) DIŞ TEZGAH KESİMLERİ 
            // =========================================================
            // DAMAR FARKI SİLİNDİ. (solDamarOfseti gibi değişkenler kaldırıldı)

            bool sonPozisyonYukarida = true;

            // 1. SOL KENAR
            if (plan.Kenar1_45Derece)
            {
                if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;
                double xHedef = xSol - xyOfset - tas.TesterePayi;
                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? _ayarlar.ManuelYatikZ : (duzKesimZ + zOfset);
                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi; double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef); double xBaslangic = xHedef - (zFarkiKisa * tanAci);
                _gcode.HizliGit(z: kafaYatmaGuvenlikZ); KafayiYatir(-90, kesimAcisi);
                _gcode.HizliGit(x: xBaslangic, y: yArka + GIRIS_PAYI); _gcode.HizliGit(z: yaklasmaZ);
                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                _gcode.HizliGit(z: kafaYatmaGuvenlikZ); sonPozisyonYukarida = true;
            }
            else
            {
                if (sonPozisyonYukarida) { _gcode.HizliGit(z: kafaYatmaGuvenlikZ); KafayiKaldir(-90); _gcode.HizliGit(z: duzGuvenliZ); } else { KafayiKaldir(-90); }
                _gcode.HizliGit(x: xSol, y: yArka + GIRIS_PAYI); _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ); sonPozisyonYukarida = false;
            }

            // 2. ÖN KENAR
            if (plan.Kenar2_45Derece)
            {
                if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki;
                double yHedef = yOn - xyOfset - tas.TesterePayi;
                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? _ayarlar.ManuelYatikZ : (duzKesimZ + zOfset);
                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi; double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef); double yBaslangic = yHedef - (zFarkiKisa * tanAci);
                KafayiYatir(0, kesimAcisi);
                _gcode.HizliGit(x: xSol - GIRIS_PAYI, y: yBaslangic); _gcode.HizliGit(z: yaklasmaZ);
                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                _gcode.HizliGit(z: kafaYatmaGuvenlikZ); sonPozisyonYukarida = true;
            }
            else
            {
                if (sonPozisyonYukarida) { KafayiKaldir(0); _gcode.HizliGit(z: duzGuvenliZ); } else { KafayiKaldir(0); }
                _gcode.HizliGit(x: xSol - GIRIS_PAYI, y: yOn - tas.TesterePayi); _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ); sonPozisyonYukarida = false;
            }

            // 3. SAĞ KENAR
            if (plan.Kenar3_45Derece)
            {
                if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;
                double xHedef = xSag + xyOfset + tas.TesterePayi;
                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? _ayarlar.ManuelYatikZ : (duzKesimZ + zOfset);
                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi; double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef); double xBaslangic = xHedef + (zFarkiKisa * tanAci);
                KafayiYatir(90, kesimAcisi);
                _gcode.HizliGit(x: xBaslangic, y: yOn - GIRIS_PAYI); _gcode.HizliGit(z: yaklasmaZ);
                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yArka + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                _gcode.HizliGit(z: kafaYatmaGuvenlikZ); sonPozisyonYukarida = true;
            }
            else
            {
                if (sonPozisyonYukarida) { KafayiKaldir(-90); _gcode.HizliGit(z: duzGuvenliZ); } else { KafayiKaldir(-90); }
                _gcode.HizliGit(x: xSag + tas.TesterePayi, y: yArka + GIRIS_PAYI); _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ); sonPozisyonYukarida = false;
            }

            // 4. ARKA KENAR
            if (plan.Kenar4_45Derece)
            {
                if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;
                double yHedef = yArka + xyOfset + tas.TesterePayi;
                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? _ayarlar.ManuelYatikZ : (duzKesimZ + zOfset);
                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi; double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef); double yBaslangic = yHedef + (zFarkiKisa * tanAci);
                KafayiYatir(180, kesimAcisi);
                _gcode.HizliGit(x: xSag + GIRIS_PAYI, y: yBaslangic); _gcode.HizliGit(z: yaklasmaZ);
                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSol - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                _gcode.HizliGit(z: kafaYatmaGuvenlikZ); sonPozisyonYukarida = true;
            }
            else
            {
                if (sonPozisyonYukarida) { KafayiKaldir(0); _gcode.HizliGit(z: duzGuvenliZ); } else { KafayiKaldir(0); }
                _gcode.HizliGit(x: xSol - GIRIS_PAYI, y: yArka); _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ); sonPozisyonYukarida = false;
            }

            EvyeKesimleriniYap(tas, tahtaYuzeyiZ, kafaYatmaGuvenlikZ, duzGuvenliZ, teorikOfset, duzKesimZ, yOn, yArka, xSol, xSag, kesimAcisi, tanAci, tasUstuZ);

            _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
            KafayiKaldir(0);
            _gcode.Bitir();
            _gcode.DosyayaKaydet(dosyaYolu);
        }
        private void EvyeKesimleriniYap(TasBilgisi tas, double tahtaZ, double kafaYatmaGuvenlikZ, double duzGuvenliZ, OfsetSonucu teorikOfset, double duzKesimZ, double yReferansOn, double yReferansArka, double xSol, double xSag, double aci, double tanAci, double tasUstuZ)
        {
            if (tas.Evyeler == null || tas.Evyeler.Count == 0) return;

            double num5_xy_ofset = teorikOfset.X_Kaymasi;
            double num6_z_ofset = teorikOfset.Z_Kaymasi;
            double eskiHedefZ = tahtaZ; // Tahta yüzeyi
            double icOfset = _ayarlar.EvyeIcOfset;
            foreach (var evye in tas.Evyeler)
            {
                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                double evyeAbsY = (yReferansArka - evye.BaslangicY) - evye.Boy;
                double evyeAbsX = xSol + evye.BaslangicX;

                // 45 DERECELİK EVYE KESİMLERİ (Testere Payı Yönleri: X+ , Y-)
                if (evye.Tip == EvyeTipi.Kose45)
                {
                    // Evyede de Manuel Z Override kullanıyoruz
                    double zHedef45 = (_ayarlar.ManuelYatikZ > 0)
                        ? _ayarlar.ManuelYatikZ
                        : (eskiHedefZ + num6_z_ofset);

                    double yaklasmaZ = tasUstuZ + num6_z_ofset + _ayarlar.YatayKesimYaklasmaMesafesi;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef45);
                    double yatayFark = zFarkiKisa * tanAci;

                    // --- EVYE 45 DÜZELTMESİ YAPILDI ---
                    // Testere Payı hesaptan çıkarıldı. Saf kinematik kullanılıyor.

                    // 1. ÜST (Arka)
                    double yUst = evyeAbsY + evye.Boy;
                    double yKonumUst = yUst + num5_xy_ofset + _ayarlar.Kalibrasyon.On_Kaciklik_Farki;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatir(0, aci);
                    _gcode.HizliGit(x: evyeAbsX+icOfset, y: yKonumUst - yatayFark);
                    _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(y: yKonumUst, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: (evyeAbsX + evye.En)-icOfset, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yKonumUst - yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                    // 2. ALT (Ön)
                    double yAlt = evyeAbsY;
                    double yKonumAlt = yAlt - num5_xy_ofset + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatir(180, aci);
                    _gcode.HizliGit(x: (evyeAbsX + evye.En)-icOfset, y: yKonumAlt + yatayFark);
                    _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(y: yKonumAlt, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: evyeAbsX+icOfset, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yKonumAlt + yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                    // 3. SOL
                    double xSolEvye = evyeAbsX;
                    double xKonumSol = xSolEvye - num5_xy_ofset + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatir(90, aci);
                    _gcode.HizliGit(x: xKonumSol + yatayFark, y: evyeAbsY+icOfset);
                    _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(x: xKonumSol, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: (evyeAbsY + evye.Boy)-icOfset, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xKonumSol + yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                    // 4. SAĞ
                    double xSagEvye = evyeAbsX + evye.En;
                    double xKonumSag = xSagEvye + num5_xy_ofset + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatir(-90, aci);
                    _gcode.HizliGit(x: xKonumSag - yatayFark, y: evyeAbsY + evye.Boy-icOfset);
                    _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(x: xKonumSag, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: evyeAbsY+icOfset, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xKonumSag - yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                }
                else
                {
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiKaldir(0); // Düz Kesimler

                   
                    double guvenlikPayi = icOfset + evye.KoseRadiusu;
                    double minX = evyeAbsX;
                    double maxX = evyeAbsX + evye.En;
                    double minY = evyeAbsY;
                    double maxY = evyeAbsY + evye.Boy;

                    // 1. SOL (Düz) -> X + PAY
                    _gcode.HizliGit(c: -90);
                    _gcode.HizliGit(x: minX + tas.TesterePayi, y: maxY - guvenlikPayi);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: minY + guvenlikPayi, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    // 2. ALT (Düz) -> Y - PAY
                    _gcode.HizliGit(c: 0);
                    _gcode.HizliGit(x: minX + guvenlikPayi, y: minY - tas.TesterePayi);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: maxX - guvenlikPayi, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    // 3. SAĞ (Düz) -> X + PAY
                    _gcode.HizliGit(c: -90);
                    _gcode.HizliGit(x: maxX + tas.TesterePayi, y: maxY - guvenlikPayi);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: minY + guvenlikPayi, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    // 4. ÜST (Düz) -> Y - PAY
                    _gcode.HizliGit(c: 0);
                    _gcode.HizliGit(x: minX + guvenlikPayi, y: maxY - tas.TesterePayi);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: maxX - guvenlikPayi, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    // --- FREZE İŞLEMİ ---
                    if (evye.Tip == EvyeTipi.Radiuslu && _ayarlar.FrezeModuAktif)
                    {
                        double fX = _ayarlar.Freze.X_Ofseti;
                        double fY = _ayarlar.Freze.Y_Ofseti;
                        double fZ = _ayarlar.Freze.Z_Ofseti;
                        double frezeGuvenliZ = duzGuvenliZ + fZ;
                        double frezeDalmaZ = duzKesimZ + fZ;

                        double R = evye.KoseRadiusu;
                        double takimYaricap = _ayarlar.Freze.Cap / 2.0;
                        double netRadius = R - takimYaricap;
                        if (netRadius < 0.1) netRadius = 0.1;

                        _gcode.HizliGit(c: 0);
                        _gcode.HizliGit(z: frezeGuvenliZ);
                        _gcode.KodEkle(_ayarlar.Freze.AktifEtmeKodu);
                        _gcode.KodEkle("G4 X1");

                        // ADIM KALİTESİ: step = 1 olarak güncellendi
                        List<PointD> ptsSagAlt = GetArcPoints(maxX - R, minY + R, netRadius, 270, 360, 1);
                        ZigzagKesimYap(ptsSagAlt, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ);

                        List<PointD> ptsSagUst = GetArcPoints(maxX - R, maxY - R, netRadius, 0, 90, 1);
                        ZigzagKesimYap(ptsSagUst, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ);

                        List<PointD> ptsSolUst = GetArcPoints(minX + R, maxY - R, netRadius, 90, 180, 1);
                        ZigzagKesimYap(ptsSolUst, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ);

                        List<PointD> ptsSolAlt = GetArcPoints(minX + R, minY + R, netRadius, 180, 270, 1);
                        ZigzagKesimYap(ptsSolAlt, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ);

                        if (evye.CokertmeGenisligi > 0 && evye.CokertmeDerinligi > 0)
                        {
                            _gcode.KodEkle("(--- COKERTME BASLIYOR ---)");
                            CokertmeYazdir(minX, minY, maxX, maxY, evye.KoseRadiusu, evye.CokertmeGenisligi, evye.CokertmeDerinligi, _ayarlar.Freze.Cap, fX, fY, fZ, tahtaZ, tas.GercekKalinlik, frezeGuvenliZ);
                        }

                        _gcode.HizliGit(z: frezeGuvenliZ);
                        _gcode.KodEkle(_ayarlar.Freze.PasifEtmeKodu);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    }
                }
            }
        }

        private void ZigzagKesimYap(List<PointD> noktalar, double fX, double fY, double hedefDipZ, double tasKalinligi, double guvenliZ)
        {
            if (noktalar.Count < 2) return;
            double pasoMiktari = 2.0;
            double baslangicZ = hedefDipZ + tasKalinligi + 2.0;
            PointD startPt = noktalar[0];
            _gcode.HizliGit(x: startPt.X + fX, y: startPt.Y + fY);
            _gcode.HizliGit(z: baslangicZ);
            double anlikZ = baslangicZ;
            bool ileriYon = true;
            int limit = 0;
            while (anlikZ > hedefDipZ && limit < 1000)
            {
                limit++;
                double sonrakiZ = anlikZ - pasoMiktari;
                if (sonrakiZ < hedefDipZ) sonrakiZ = hedefDipZ;
                double turFarki = anlikZ - sonrakiZ;
                double noktaBasiDusum = turFarki / (noktalar.Count - 1);
                double tempZ = anlikZ;
                if (ileriYon)
                {
                    for (int k = 0; k < noktalar.Count; k++)
                    {
                        if (k > 0) tempZ -= noktaBasiDusum;
                        if (tempZ < hedefDipZ) tempZ = hedefDipZ;
                        _gcode.KesimYap(x: noktalar[k].X + fX, y: noktalar[k].Y + fY, z: tempZ, f: _ayarlar.DalmaHizi);
                    }
                }
                else
                {
                    for (int k = noktalar.Count - 1; k >= 0; k--)
                    {
                        if (k < noktalar.Count - 1) tempZ -= noktaBasiDusum;
                        if (tempZ < hedefDipZ) tempZ = hedefDipZ;
                        _gcode.KesimYap(x: noktalar[k].X + fX, y: noktalar[k].Y + fY, z: tempZ, f: _ayarlar.DalmaHizi);
                    }
                }
                anlikZ = sonrakiZ;
                ileriYon = !ileriYon;
            }
            _gcode.KodEkle("(--- FINISH PASS ---)");
            if (ileriYon)
            {
                for (int k = 0; k < noktalar.Count; k++) _gcode.KesimYap(x: noktalar[k].X + fX, y: noktalar[k].Y + fY, z: hedefDipZ, f: _ayarlar.DalmaHizi);
            }
            else
            {
                for (int k = noktalar.Count - 1; k >= 0; k--) _gcode.KesimYap(x: noktalar[k].X + fX, y: noktalar[k].Y + fY, z: hedefDipZ, f: _ayarlar.DalmaHizi);
            }
            _gcode.HizliGit(z: guvenliZ);
        }

        private void CokertmeYazdir(double minX, double minY, double maxX, double maxY, double cornerR, double offsetWidth, double targetDepth, double toolDia, double fX, double fY, double fZ, double tablaZ, double tasKalinligi, double guvenliZ)
        {
            double toolRad = toolDia / 2.0;
            double stepDownZ = 3.0;
            double stepOverXY = toolDia * 0.6;
            double tasUstuZ = (tablaZ + tasKalinligi) + fZ;
            double currentDepth = 0;

            while (currentDepth < targetDepth)
            {
                currentDepth += stepDownZ;
                if (currentDepth > targetDepth) currentDepth = targetDepth;
                double machineZ = tasUstuZ - currentDepth;
                _gcode.KodEkle($"(Z Seviyesi: -{currentDepth}mm | Absolute Z: {machineZ:F3})");

                double currentOffset = 0;
                bool isLastPass = false;
                bool isFirstXYPass = true;
                while (true)
                {
                    double virtualMinX = minX - currentOffset;
                    double virtualMaxX = maxX + currentOffset;
                    double virtualMinY = minY - currentOffset;
                    double virtualMaxY = maxY + currentOffset;

                    double pathMinX = virtualMinX + toolRad;
                    double pathMaxX = virtualMaxX - toolRad;
                    double pathMinY = virtualMinY + toolRad;
                    double pathMaxY = virtualMaxY - toolRad;

                    double effectiveCornerR = (cornerR + currentOffset) - toolRad;
                    if (effectiveCornerR < 0.1) effectiveCornerR = 0.1;

                    double cL = pathMinX + effectiveCornerR;
                    double cR = pathMaxX - effectiveCornerR;
                    double cB = pathMinY + effectiveCornerR;
                    double cT = pathMaxY - effectiveCornerR;

                    double startX = cL + fX;
                    double startY = pathMaxY + fY;

                    if (isFirstXYPass)
                    {
                        _gcode.HizliGit(z: guvenliZ);
                        _gcode.HizliGit(x: startX, y: startY);
                        _gcode.KesimYap(z: machineZ, f: _ayarlar.DalmaHizi);
                        isFirstXYPass = false;
                    }
                    else
                    {
                        _gcode.KesimYap(x: startX, y: startY, f: _ayarlar.IlerlemeHizi);
                    }

                    _gcode.KesimYap(x: cR + fX, f: _ayarlar.IlerlemeHizi);
                    RadiusuG1IleDon(cR, cT, effectiveCornerR, 90, 0, fX, fY, true);
                    _gcode.KesimYap(y: cB + fY);
                    RadiusuG1IleDon(cR, cB, effectiveCornerR, 360, 270, fX, fY, true);
                    _gcode.KesimYap(x: cL + fX);
                    RadiusuG1IleDon(cL, cB, effectiveCornerR, 270, 180, fX, fY, true);
                    _gcode.KesimYap(y: cT + fY);
                    RadiusuG1IleDon(cL, cT, effectiveCornerR, 180, 90, fX, fY, true);

                    if (isLastPass) break;
                    currentOffset += stepOverXY;
                    if (currentOffset >= offsetWidth)
                    {
                        currentOffset = offsetWidth;
                        isLastPass = true;
                    }
                }
                _gcode.HizliGit(z: guvenliZ);
            }
        }

        private void RadiusuG1IleDon(double merkezX, double merkezY, double radius, int baslangicAci, int bitisAci, double fX, double fY, bool saatYonu)
        {
            int step = 1;
            if (saatYonu)
            {
                for (int aci = baslangicAci; aci >= bitisAci; aci -= step)
                {
                    PointD p = Hesapla(merkezX, merkezY, radius, aci);
                    _gcode.KesimYap(x: p.X + fX, y: p.Y + fY);
                }
                PointD end = Hesapla(merkezX, merkezY, radius, bitisAci);
                _gcode.KesimYap(x: end.X + fX, y: end.Y + fY);
            }
            else
            {
                for (int aci = baslangicAci; aci <= bitisAci; aci += step)
                {
                    PointD p = Hesapla(merkezX, merkezY, radius, aci);
                    _gcode.KesimYap(x: p.X + fX, y: p.Y + fY);
                }
                PointD end = Hesapla(merkezX, merkezY, radius, bitisAci);
                _gcode.KesimYap(x: end.X + fX, y: end.Y + fY);
            }
        }

        private PointD Hesapla(double cx, double cy, double r, double aciDerece)
        {
            double rad = aciDerece * (Math.PI / 180.0);
            return new PointD(cx + r * Math.Cos(rad), cy + r * Math.Sin(rad));
        }
        private List<PointD> GetArcPoints(double cx, double cy, double r, double startAngle, double endAngle, double step)
        {
            List<PointD> list = new List<PointD>();
            for (double a = startAngle; a <= endAngle; a += step)
            {
                double rad = a * (Math.PI / 180.0);
                list.Add(new PointD(cx + r * Math.Cos(rad), cy + r * Math.Sin(rad)));
            }
            double endRad = endAngle * (Math.PI / 180.0);
            list.Add(new PointD(cx + r * Math.Cos(endRad), cy + r * Math.Sin(endRad)));
            return list;
        }
    }
}