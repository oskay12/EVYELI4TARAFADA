using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace EVYELI4TARAFADA
{
    public class KesimMotoru
    {
        private MakineAyarlari _ayarlar;
        private GCodeUretici _gcode;
        private struct PointD
        {
            public double X;
            public double Y;
            public PointD(double x, double y)
            {
                X = x;
                Y = y;
            }
        }
       
        public KesimMotoru(MakineAyarlari ayarlar)
        {
            _ayarlar = ayarlar;
          
            _gcode = new GCodeUretici();
        }


        // --- KAFA HAREKETLERİ ---

        private void KafayiYatir(double cAcisi, double hedefAci)
        {
            _gcode.HizliGit(c: cAcisi);

            if (_ayarlar.MotorluAciEkseni)
            {
                _gcode.HizliGit(a: -hedefAci);
            }
            else
            {
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Yatir_Tetik)) _gcode.KodEkle(_ayarlar.Pnomatik.Kod_Yatir_Tetik);

                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Yatir_Islem)) _gcode.KodEkle($"{_ayarlar.Pnomatik.Kod_Yatir_Islem} (Kafa Yatiyor)");

                if (_ayarlar.Pnomatik.BeklemeSuresi > 0) _gcode.KodEkle($"G4 P{_ayarlar.Pnomatik.BeklemeSuresi}");
            }
        }

        private void KafayiKaldir(double cAcisi)
        {
            if (_ayarlar.MotorluAciEkseni)
            {
                _gcode.HizliGit(a: 0);
                _gcode.HizliGit(c: cAcisi);
            }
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

            OfsetSonucu teorikOfset = KinematikHesaplayici.OfsetleriHesapla(_ayarlar);

            double yArka = 0;
            double yOn = -tas.Boy;
            double xSol = 0;
            double xSag = tas.En;

            double duzKesimZ = tahtaYuzeyiZ - tas.DalmaMiktari;

            double kesimAcisi = _ayarlar.KesimAcisi > 0 ? _ayarlar.KesimAcisi : 45.0;
            double aciRadyan = kesimAcisi * (Math.PI / 180.0);
            double tanAci = Math.Tan(aciRadyan);

            // =============================================================================
            // A) ÇITA (DAMAR TAKİBİ) KESİMLERİ 
            // =============================================================================

            double damarFarki = (tas.GercekKalinlik > 0) ? (20.0 - tas.GercekKalinlik) : 0;
            double CITA_ARA_BOSLUK = _ayarlar.TezgahCitaBoslugu > 0 ? _ayarlar.TezgahCitaBoslugu : 3.0;

            if (tas.CitaGenisligi > 0)
            {
                double citaMesafesi = tas.CitaGenisligi + tas.TesterePayi;

                // 1. SOL ÇITA (Açılı: +90)
                if (plan.Kenar1_Cita)
                {
                    double xDuzleme = xSol - citaMesafesi - tas.CitaGenisligi;
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiKaldir(-90);
                    _gcode.HizliGit(x: xDuzleme, y: yArka + 10);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: yOn - 10, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    // 45 KESİM
                    double xCita45 = xSol - citaMesafesi;
                    double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                    double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki + damarFarki;
                    double xHedef = xCita45 + xyOfset + tas.TesterePayi + CITA_ARA_BOSLUK;
                    double zHedef = duzKesimZ + zOfset;

                    double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                    double xBaslangic = xHedef + (zFarkiKisa * tanAci);

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatir(90, kesimAcisi);

                    _gcode.HizliGit(x: xBaslangic, y: yOn);
                    _gcode.HizliGit(z: yaklasmaZ);

                    _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: yArka, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                }

                // 2. ÖN ÇITA (Açılı: 180)
                if (plan.Kenar2_Cita)
                {
                    double yDuzleme = yOn - citaMesafesi - tas.CitaGenisligi - tas.TesterePayi;
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiKaldir(0);
                    _gcode.HizliGit(x: xSol - tas.TesterePayi, y: yDuzleme);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: xSag + 10, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    // 45 KESİM
                    double yCita45 = yOn - citaMesafesi;
                    double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                    double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki + damarFarki;
                    double yHedef = yCita45 + xyOfset + tas.TesterePayi + CITA_ARA_BOSLUK;
                    double zHedef = duzKesimZ + zOfset;

                    double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                    double yBaslangic = yHedef + (zFarkiKisa * tanAci);

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatir(180, kesimAcisi);

                    _gcode.HizliGit(x: xSag, y: yBaslangic);
                    _gcode.HizliGit(z: yaklasmaZ);

                    _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: xSol, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                }

                // 3. SAĞ ÇITA (Açılı: -90)
                if (plan.Kenar3_Cita)
                {
                    double xDuzleme = xSag + citaMesafesi + tas.CitaGenisligi + tas.TesterePayi;
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiKaldir(-90);
                    _gcode.HizliGit(x: xDuzleme, y: yArka + 10);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: yOn - 10, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    // 45 KESİM
                    double xCita45 = xSag + citaMesafesi;
                    double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                    double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki + damarFarki;
                    double xHedef = xCita45 - xyOfset - tas.TesterePayi - CITA_ARA_BOSLUK;
                    double zHedef = duzKesimZ + zOfset;

                    double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                    double xBaslangic = xHedef - (zFarkiKisa * tanAci);

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatir(-90, kesimAcisi);

                    _gcode.HizliGit(x: xBaslangic, y: yArka);
                    _gcode.HizliGit(z: yaklasmaZ);

                    _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: yOn, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                }

                // 4. ARKA ÇITA (Açılı: 0)
                if (plan.Kenar4_Cita)
                {
                    double yDuzleme = yArka + citaMesafesi + tas.CitaGenisligi;
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiKaldir(0);
                    _gcode.HizliGit(x: xSol - 10, y: yDuzleme);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: xSag + 10, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    // 45 KESİM
                    double yCita45 = yArka + citaMesafesi;
                    double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                    double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki + damarFarki;
                    double yHedef = yCita45 - xyOfset - tas.TesterePayi - CITA_ARA_BOSLUK;
                    double zHedef = duzKesimZ + zOfset;

                    double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                    double yBaslangic = yHedef - (zFarkiKisa * tanAci);

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatir(0, kesimAcisi);

                    _gcode.HizliGit(x: xSol, y: yBaslangic);
                    _gcode.HizliGit(z: yaklasmaZ);

                    _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: xSag, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                }
            }

            // =========================================================
            // B) DIŞ TEZGAH KESİMLERİ (OPTİMİZE EDİLMİŞ)
            // =========================================================

            /* DURUM TAKİBİ:
               Çıta kesimlerinden sonra makinenin nerede kaldığını tespit ediyoruz.
               Eğer hiç çıta kesilmediyse veya son çıta açılı kesildiyse kafa yukarıdadır.
               Güvenlik amacıyla dış kesime başlarken varsayılanı 'true' (yukarıda) kabul edip,
               ilk kesim düz ise aşağı inmesini sağlayacağız.
            */

            bool sonPozisyonYukarida = true;

            // Çıta varsa ve son işlem düz bittiyse durumu güncelle (Bu kısım opsiyonel, 
            // ama çıtadan dış kesime geçişte de hız kazanmak istersen son çıta bloğuna bakılmalı.
            // Şimdilik güvenlik için dış kesimin başına 'HizliGit(kafaYatma)' koymak yerine 
            // aşağıdaki mantık ilk girişi de yönetecektir.)

            // -------------------------------------------------------------------------
            // 1. SOL KENAR
            // -------------------------------------------------------------------------
            double solDamarOfseti = plan.Kenar1_Cita ? damarFarki : 0;

            if (plan.Kenar1_45Derece)
            {
                // --- 45 DERECE KESİM (Mecburen yukarı kalkmalı) ---
                if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki + solDamarOfseti;
                double xHedef = xSol - xyOfset - tas.TesterePayi;
                double zHedef = duzKesimZ + zOfset;

                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                double xBaslangic = xHedef - (zFarkiKisa * tanAci);

                // Kafa zaten yukarıdaysa tekrar komut yazma (G-Code şişmesin diye opsiyonel kontrol)
                // Ama garanti olsun diye yatma öncesi güvenlik noktasına gitmesi iyidir.
                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                KafayiYatir(-90, kesimAcisi);

                _gcode.HizliGit(x: xBaslangic, y: yArka);
                _gcode.HizliGit(z: yaklasmaZ);

                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(y: yOn, f: _ayarlar.IlerlemeHizi);
                _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);

                // İşlem bitince yukarı kalk
                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                sonPozisyonYukarida = true; // Kafa artık yukarıda
            }
            else
            {
                // --- DÜZ (90) KESİM ---

                if (sonPozisyonYukarida)
                {
                    // Eğer kafa yukarıdaysa (önceki işlemden veya başlangıçtan)
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ); // Garanti olsun
                    KafayiKaldir(-90); // Yukarıdayken kafayı düzelt
                    _gcode.HizliGit(x: xSol, y: yArka); // Pozisyona git
                    _gcode.HizliGit(z: duzGuvenliZ); // Ve aşağı in
                }
                else
                {
                    // OPTİMİZASYON: Kafa zaten aşağıda (duzGuvenliZ), yukarı kalkma!
                    KafayiKaldir(-90); // Olduğun yerde kafayı çevir
                    _gcode.HizliGit(x: xSol, y: yArka); // XY hareket et (zaten güvenli yükseklikteyiz)
                                                        // Z hareketi yok
                }

                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(y: yOn, f: _ayarlar.IlerlemeHizi);
                _gcode.HizliGit(z: duzGuvenliZ); // İşlem bitince düz güvenliğe çık

                sonPozisyonYukarida = false; // Kafa artık aşağıda (duzGuvenliZ)
            }

            // -------------------------------------------------------------------------
            // 2. ÖN (ALT) KENAR
            // -------------------------------------------------------------------------
            double onDamarOfseti = plan.Kenar2_Cita ? damarFarki : 0;

            if (plan.Kenar2_45Derece)
            {
                // Önceki işlem düz (aşağıda) bittiyse, 45 için yukarı kalkmak zorundayız.
                if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki + onDamarOfseti;
                double yHedef = yOn - xyOfset - tas.TesterePayi;
                double zHedef = duzKesimZ + zOfset;

                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                double yBaslangic = yHedef - (zFarkiKisa * tanAci);

                // Kafa Yatma Pozisyonu
                KafayiYatir(0, kesimAcisi);

                _gcode.HizliGit(x: xSol, y: yBaslangic);
                _gcode.HizliGit(z: yaklasmaZ);

                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(x: xSag, f: _ayarlar.IlerlemeHizi);
                _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);

                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                sonPozisyonYukarida = true;
            }
            else
            {
                // --- DÜZ (90) KESİM ---
                if (sonPozisyonYukarida)
                {
                    // Önceki işlem 45'ti, kafa yukarıda.
                    KafayiKaldir(0); // Düzelt
                    _gcode.HizliGit(x: xSol, y: yOn - tas.TesterePayi);
                    _gcode.HizliGit(z: duzGuvenliZ); // Aşağı in
                }
                else
                {
                    // Önceki işlem de DÜZ'dü. Kafa zaten aşağıda (duzGuvenliZ).
                    // Yukarı kalkmadan sadece kafayı çevir ve git.
                    KafayiKaldir(0);
                    _gcode.HizliGit(x: xSol, y: yOn - tas.TesterePayi);
                }

                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(x: xSag, f: _ayarlar.IlerlemeHizi);
                _gcode.HizliGit(z: duzGuvenliZ);

                sonPozisyonYukarida = false;
            }

            // -------------------------------------------------------------------------
            // 3. SAĞ KENAR
            // -------------------------------------------------------------------------
            double sagDamarOfseti = plan.Kenar3_Cita ? damarFarki : 0;

            if (plan.Kenar3_45Derece)
            {
                if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki + sagDamarOfseti;
                double xHedef = xSag + xyOfset + tas.TesterePayi;
                double zHedef = duzKesimZ + zOfset;

                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                double xBaslangic = xHedef + (zFarkiKisa * tanAci);

                KafayiYatir(90, kesimAcisi);

                _gcode.HizliGit(x: xBaslangic, y: yOn);
                _gcode.HizliGit(z: yaklasmaZ);

                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(y: yArka, f: _ayarlar.IlerlemeHizi);
                _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);

                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                sonPozisyonYukarida = true;
            }
            else
            {
                // --- DÜZ (90) KESİM ---
                if (sonPozisyonYukarida)
                {
                    KafayiKaldir(-90);
                    _gcode.HizliGit(x: xSag + tas.TesterePayi, y: yArka); // Başlangıç noktası düzeltildi (yArka'dan başlıyor orijinal kodda)
                                                                          // Not: Orijinal kodda sağ kesim "yArka"dan başlıyor görünüyor, 
                                                                          // ancak bir önceki işlem (Ön) xSag'da bitiyor. 
                                                                          // Burada yArka'ya gitmek için boydan boya gitmesi gerek. Aşağıdan gitmesi güvenli mi?
                                                                          // EVET: duzGuvenliZ (tasUstu + pay) olduğu için taşın üstünden gitmek güvenlidir.

                    _gcode.HizliGit(z: duzGuvenliZ);
                }
                else
                {
                    // Aşağıdasın, sadece dön ve git.
                    KafayiKaldir(-90);
                    _gcode.HizliGit(x: xSag + tas.TesterePayi, y: yArka);
                }

                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(y: yOn, f: _ayarlar.IlerlemeHizi);
                _gcode.HizliGit(z: duzGuvenliZ);

                sonPozisyonYukarida = false;
            }

            // -------------------------------------------------------------------------
            // 4. ARKA (ÜST) KENAR
            // -------------------------------------------------------------------------
            double arkaDamarOfseti = plan.Kenar4_Cita ? damarFarki : 0;

            if (plan.Kenar4_45Derece)
            {
                if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki + arkaDamarOfseti;
                double yHedef = yArka + xyOfset + tas.TesterePayi;
                double zHedef = duzKesimZ + zOfset;

                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                double yBaslangic = yHedef + (zFarkiKisa * tanAci);

                KafayiYatir(180, kesimAcisi);

                _gcode.HizliGit(x: xSag, y: yBaslangic);
                _gcode.HizliGit(z: yaklasmaZ);

                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(x: xSol, f: _ayarlar.IlerlemeHizi);
                _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);

                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                sonPozisyonYukarida = true;
            }
            else
            {
                // --- DÜZ (90) KESİM ---
                if (sonPozisyonYukarida)
                {
                    KafayiKaldir(0);
                    _gcode.HizliGit(x: xSol, y: yArka);
                    _gcode.HizliGit(z: duzGuvenliZ);
                }
                else
                {
                    // Aşağıdasın, devam et.
                    KafayiKaldir(0);
                    _gcode.HizliGit(x: xSol, y: yArka);
                }

                _gcode.HizliGit(z: duzGuvenliZ);
                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(x: xSag, f: _ayarlar.IlerlemeHizi);
                _gcode.HizliGit(z: duzGuvenliZ);

                sonPozisyonYukarida = false;
            }

            EvyeKesimleriniYap(tas, tahtaYuzeyiZ, kafaYatmaGuvenlikZ, duzGuvenliZ, teorikOfset, duzKesimZ, yOn, yArka, xSol, xSag, kesimAcisi, tanAci, tasUstuZ);

            // İşlem sonu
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
            double eskiHedefZ = tahtaZ;

            foreach (var evye in tas.Evyeler)
            {
                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                double evyeAbsY = (yReferansArka - evye.BaslangicY) - evye.Boy;
                double evyeAbsX = xSol + evye.BaslangicX;

                // 45 DERECELİK EVYE KESİMLERİ (Testere Payı Yönleri: X+ , Y-)
                if (evye.Tip == EvyeTipi.Kose45)
                {
                    double zHedef45 = eskiHedefZ + num6_z_ofset;
                    double yaklasmaZ = tasUstuZ + num6_z_ofset + _ayarlar.YatayKesimYaklasmaMesafesi;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef45);
                    double yatayFark = zFarkiKisa * tanAci;

                    // 1. ÜST (Arka) -> Y - PAY (-100 -> -103.5)
                    double yUst = evyeAbsY + evye.Boy;
                    double yKonumUst = yUst + num5_xy_ofset - tas.TesterePayi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatir(0, aci);
                    _gcode.HizliGit(x: evyeAbsX, y: yKonumUst - yatayFark);
                    _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(y: yKonumUst, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: evyeAbsX + evye.En, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yKonumUst - yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                    // 2. ALT (Ön) -> Y - PAY (-500 -> -503.5)
                    double yAlt = evyeAbsY;
                    double yKonumAlt = yAlt - num5_xy_ofset - tas.TesterePayi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatir(180, aci);
                    _gcode.HizliGit(x: evyeAbsX + evye.En, y: yKonumAlt + yatayFark);
                    _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(y: yKonumAlt, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: evyeAbsX, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yKonumAlt + yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                    // 3. SOL -> X + PAY (400 -> 403.5)
                    double xSolEvye = evyeAbsX;
                    double xKonumSol = xSolEvye - num5_xy_ofset + tas.TesterePayi+ _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatir(90, aci);
                    _gcode.HizliGit(x: xKonumSol + yatayFark, y: evyeAbsY);
                    _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(x: xKonumSol, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: evyeAbsY + evye.Boy, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xKonumSol + yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                    // 4. SAĞ -> X + PAY (800 -> 803.5)
                    double xSagEvye = evyeAbsX + evye.En;
                    double xKonumSag = xSagEvye + num5_xy_ofset + tas.TesterePayi+ _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatir(-90, aci);
                    _gcode.HizliGit(x: xKonumSag - yatayFark, y: evyeAbsY + evye.Boy);
                    _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(x: xKonumSag, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: evyeAbsY, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xKonumSag - yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                }
                else
                {
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiKaldir(0); // Düz Kesimler

                    double icOfset = _ayarlar.EvyeIcOfset;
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

                        List<PointD> ptsSagAlt = GetArcPoints(maxX - R, minY + R, netRadius, 270, 360, 15);
                        ZigzagKesimYap(ptsSagAlt, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ);

                        List<PointD> ptsSagUst = GetArcPoints(maxX - R, maxY - R, netRadius, 0, 90, 15);
                        ZigzagKesimYap(ptsSagUst, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ);

                        List<PointD> ptsSolUst = GetArcPoints(minX + R, maxY - R, netRadius, 90, 180, 15);
                        ZigzagKesimYap(ptsSolUst, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ);

                        List<PointD> ptsSolAlt = GetArcPoints(minX + R, minY + R, netRadius, 180, 270, 15);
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

                // İÇERİDE BAŞLAYAN DOĞRU ALGORİTMA (Takım Yarıçapını DÜŞ)
                // 1. İç sınır: minX - offset (Evye kenarından dışa doğru genişler)
                // 2. Takım Yolu: Bu sınırın 'toolRad' kadar İÇİNDE kalmalı.

                double currentOffset = 0;
                bool isLastPass = false;
                bool isFirstXYPass = true;
                while (true)
                {
                    // Efektif Sınırlar (Genişlemiş Havuz)
                    double virtualMinX = minX - currentOffset;
                    double virtualMaxX = maxX + currentOffset;
                    double virtualMinY = minY - currentOffset;
                    double virtualMaxY = maxY + currentOffset;

                    // Bu sınırlardan toolRad kadar İÇERİDE gezmeli
                    // Sol taraf (MinX): virtualMinX + toolRad
                    // Sağ taraf (MaxX): virtualMaxX - toolRad

                    double pathMinX = virtualMinX + toolRad;
                    double pathMaxX = virtualMaxX - toolRad;
                    double pathMinY = virtualMinY + toolRad;
                    double pathMaxY = virtualMaxY - toolRad;

                    // Radius: Köşe + Offset - toolRad
                    double effectiveCornerR = (cornerR + currentOffset) - toolRad;
                    if (effectiveCornerR < 0.1) effectiveCornerR = 0.1;

                    // Köşe Merkezleri
                    double cL = pathMinX + effectiveCornerR;
                    double cR = pathMaxX - effectiveCornerR;
                    double cB = pathMinY + effectiveCornerR;
                    double cT = pathMaxY - effectiveCornerR;

                    // Başlangıç (Sol-Üst Yayın Başı)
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

                    // CW Turu
                    _gcode.KesimYap(x: cR + fX, f: _ayarlar.IlerlemeHizi); // Üst
                    RadiusuG1IleDon(cR, cT, effectiveCornerR, 90, 0, fX, fY, true); // Sağ-Üst
                    _gcode.KesimYap(y: cB + fY); // Sağ
                    RadiusuG1IleDon(cR, cB, effectiveCornerR, 360, 270, fX, fY, true); // Sağ-Alt
                    _gcode.KesimYap(x: cL + fX); // Alt
                    RadiusuG1IleDon(cL, cB, effectiveCornerR, 270, 180, fX, fY, true); // Sol-Alt
                    _gcode.KesimYap(y: cT + fY); // Sol
                    RadiusuG1IleDon(cL, cT, effectiveCornerR, 180, 90, fX, fY, true); // Sol-Üst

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
            int step = 5;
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