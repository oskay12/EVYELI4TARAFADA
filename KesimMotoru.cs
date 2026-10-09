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
            MotorMerkezKompanzasyonuUygula(cAcisi);
            if (_ayarlar.MotorluAciEkseni)
            {
                _gcode.HizliGit(c: cAcisi, a: -hedefAci); // C+A eşzamanlı
            }
            else
            {
                _gcode.HizliGit(c: cAcisi);
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Yatir_Tetik)) _gcode.KodEkle(_ayarlar.Pnomatik.Kod_Yatir_Tetik);
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Yatir_Islem)) _gcode.KodEkle($"{_ayarlar.Pnomatik.Kod_Yatir_Islem} ");
                if (_ayarlar.Pnomatik.BeklemeSuresi > 0) _gcode.KodEkle($"G4 P{_ayarlar.Pnomatik.BeklemeSuresi}");
            }
        }

        private void KafayiKaldir(double cAcisi)
        {
            if (_ayarlar.MotorluAciEkseni)
            {
                _gcode.HizliGit(a: 0, c: cAcisi); // A+C eşzamanlı
            }
            else
            {
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Kaldir_Tetik)) _gcode.KodEkle(_ayarlar.Pnomatik.Kod_Kaldir_Tetik);
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Kaldir_Islem)) _gcode.KodEkle($"{_ayarlar.Pnomatik.Kod_Kaldir_Islem}");
                if (_ayarlar.Pnomatik.BeklemeSuresi > 0) _gcode.KodEkle($"G4 P{_ayarlar.Pnomatik.BeklemeSuresi}");
                _gcode.HizliGit(c: cAcisi);
            }
            MotorMerkezKompanzasyonuUygula(cAcisi);
        }

        /// <summary>
        /// Kafayı yatırır VE XY konumlandırmasını tek G0 satırında yapar.
        /// Z GÜVENLİ MESAFEDE OLMALI! Bu fonksiyon Z kontrol etmez.
        /// Motorlu: G0 C... A... X... Y... (hepsi eşzamanlı)
        /// Pnömatik: G0 C... → pnömatik tilt → G4 bekleme → G0 X... Y...
        /// </summary>
        private void KafayiYatirVeKonumlan(double cAcisi, double hedefAci, double x, double y)
        {
            MotorMerkezKompanzasyonuUygula(cAcisi);
            if (_ayarlar.MotorluAciEkseni)
            {
                _gcode.HizliGit(c: cAcisi, a: -hedefAci, x: x, y: y); // C+A+XY eşzamanlı
            }
            else
            {
                // C+XY eşzamanlı pozisyona git (C servo, pnömatik değil)
                // Varışta pnömatik yatır (Z güvenli mesafede)
                _gcode.HizliGit(c: cAcisi, x: x, y: y);
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Yatir_Tetik)) _gcode.KodEkle(_ayarlar.Pnomatik.Kod_Yatir_Tetik);
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Yatir_Islem)) _gcode.KodEkle($"{_ayarlar.Pnomatik.Kod_Yatir_Islem} ");
                if (_ayarlar.Pnomatik.BeklemeSuresi > 0) _gcode.KodEkle($"G4 P{_ayarlar.Pnomatik.BeklemeSuresi}");
            }
        }

        /// <summary>
        /// Kafayı kaldırır VE XY konumlandırmasını birleştirir.
        /// Z GÜVENLİ MESAFEDE OLMALI!
        /// Motorlu: G0 A0 C... X... Y... (hepsi eşzamanlı)
        /// Pnömatik: pnömatik lift → G4 bekleme → G0 C... X... Y...
        /// </summary>
        private void KafayiKaldirVeKonumlan(double cAcisi, double x, double y)
        {
            if (_ayarlar.MotorluAciEkseni)
            {
                _gcode.HizliGit(a: 0, c: cAcisi, x: x, y: y); // A+C+XY eşzamanlı
            }
            else
            {
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Kaldir_Tetik)) _gcode.KodEkle(_ayarlar.Pnomatik.Kod_Kaldir_Tetik);
                if (!string.IsNullOrEmpty(_ayarlar.Pnomatik.Kod_Kaldir_Islem)) _gcode.KodEkle($"{_ayarlar.Pnomatik.Kod_Kaldir_Islem}");
                if (_ayarlar.Pnomatik.BeklemeSuresi > 0) _gcode.KodEkle($"G4 P{_ayarlar.Pnomatik.BeklemeSuresi}");
                _gcode.HizliGit(c: cAcisi, x: x, y: y); // Pnömatik sonra C+XY eşzamanlı
            }
            MotorMerkezKompanzasyonuUygula(cAcisi);
        }

        /// <summary>
        /// C ekseni açısına göre motor merkez kayıklığı kompanzasyonunu uygular.
        /// Motor tam merkeze oturmadığında, kafa döndükçe kesim çizgisi kayar.
        /// C=0°  : Referans — kompanzasyon yok
        /// C=-90°: Referans gibi davranır — kompanzasyon yok
        /// C=+90°: X ekseninde öteleme (+değer=sağa, -değer=sola)
        /// C=+180°: Y ekseninde öteleme (+değer=yukarı, -değer=aşağı)
        /// </summary>
        private void MotorMerkezKompanzasyonuUygula(double cAcisi)
        {
            if (_ayarlar.MotorMerkez == null)
            {
                _gcode.MotorMerkezOfsetiAyarla(0, 0);
                return;
            }

            double xOfset = 0, yOfset = 0;

            // C=+180°: Y ekseninde kompanzasyon
            if (Math.Abs(cAcisi - 180) < 0.1 || Math.Abs(cAcisi + 180) < 0.1)
            {
                yOfset = _ayarlar.MotorMerkez.Ofset_180;
            }
            // C=+90°: X ekseninde kompanzasyon
            else if (Math.Abs(cAcisi - 90) < 0.1)
            {
                xOfset = _ayarlar.MotorMerkez.Ofset_90;
            }
            // C=0°, C=-90° veya diğer: kompanzasyon yok (referans)

            _gcode.MotorMerkezOfsetiAyarla(xOfset, yOfset);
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
            _gcode.OfsetAyarla(tas.OfsetX, tas.OfsetY); // Plaka yerleştirme ofseti
            _gcode.DondurmeAyarla(tas.DondurmeAcisi, tas.DondurmeMerkeziX, tas.DondurmeMerkeziY); // Plaka döndürme
            OfsetSonucu teorikOfset = KinematikHesaplayici.OfsetleriHesapla(_ayarlar, tas.GercekKalinlik);
            _gcode.KodEkle("EBAT(" + tas.En.ToString() + "x" + tas.Boy.ToString() + ")");

            bool solAlt = _ayarlar.ReferansNoktasi == ReferansNoktasi.SolAlt;
            double yArka = solAlt ? tas.Boy : 0;
            double yOn   = solAlt ? 0 : -tas.Boy;
            double xSol = 0; double xSag = tas.En;
            double onDuzTP = tas.TesterePayi;
            double arkaDuzTP = 0;
            double duzKesimZ = tahtaYuzeyiZ - tas.DalmaMiktari;
            double yatikKesimZ = tahtaYuzeyiZ - _ayarlar.YatikDalmaMiktari; // 45° kesimler için ayrı dalma
            double kesimAcisi = _ayarlar.KesimAcisi > 0 ? _ayarlar.KesimAcisi : 45.0;
            double aciRadyan = kesimAcisi * (Math.PI / 180.0);
            double tanAci = Math.Tan(aciRadyan);

            double GIRIS_PAYI = _ayarlar.GirisOfseti;
            double CIKIS_PAYI = _ayarlar.CikisOfseti;

            // =============================================================================
            // DİNAMİK KESİM SIRASI VE İPTAL EDİLEBİLİR YAPI
            // =============================================================================
            var islemler = new List<(int Sira, Action Islem)>();
            double CITA_ARA_BOSLUK = _ayarlar.TezgahCitaBoslugu > 0 ? _ayarlar.TezgahCitaBoslugu : 0;
            bool sonPozisyonYukarida = true;

            // -------------------------------------------------------------
            // 1. SOL KENAR İŞLEMLERİ (Çıta + Ana Kesim)
            // -------------------------------------------------------------
            if (plan.Sol_Kesilecek)
            {
                islemler.Add((plan.Sol_Sira, () => {
                    if (tas.CitaGenisligi > 0 && plan.Kenar1_Cita)
                    {
                        _gcode.KodEkle("(--- SOL ÇITA KESİMİ BAŞLANGICI ---)");
                        double kesimNoktasi = xSol - (tas.TesterePayi / 2.0) - CITA_ARA_BOSLUK;
                        // A) DÜZ KESİM
                        double xDuzleme = kesimNoktasi - tas.CitaGenisligi + (tas.TesterePayi / 2.0);
                        if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiKaldirVeKonumlan(-90, xDuzleme, yArka + GIRIS_PAYI);
                        _gcode.HizliGit(z: duzGuvenliZ);
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ);
                        // B) 45 KESİM
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;
                        double xHedef = kesimNoktasi + xyOfset + (tas.TesterePayi / 2.0);
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : (yatikKesimZ + zOfset);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                        double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                        double xBaslangic = xHedef + (zFarkiKisa * tanAci);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiYatirVeKonumlan(90, kesimAcisi, xBaslangic, yOn - GIRIS_PAYI);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yArka + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                        _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2); _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        _gcode.KodEkle("(--- SOL ÇITA KESİMİ BİTİŞİ ---)");
                        sonPozisyonYukarida = true;
                    }

                    // === SOL KENAR ANA KESİM (Bölme Destekli) ===
                    double solBolme = plan.Sol_BolmeNoktasi;
                    bool solBolmeVar = solBolme > 0 && solBolme < tas.Boy;

                    if (solBolmeVar)
                    {
                        double yBolme = yArka - solBolme;
                        bool ilkAcili = plan.Sol_IlkBolumAcili;

                        if (ilkAcili)
                        {
                            if (!plan.Sol_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Sol Bölme: Açılı bölüm başlangıcı ---)");
                                if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double xHedef = xSol - xyOfset - (tas.TesterePayi / 2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double xBaslangic = xHedef - (zFarkiKisa * tanAci);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiYatirVeKonumlan(-90, kesimAcisi, xBaslangic, yArka + GIRIS_PAYI);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                sonPozisyonYukarida = true;
                                _gcode.KodEkle("(--- Sol Bölme: Açılı bölüm bitişi ---)");
                            }

                            if (!plan.Sol_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Sol Bölme: Düz bölüm başlangıcı ---)");
                                if (sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(-90, xSol, yBolme);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                sonPozisyonYukarida = false;
                                _gcode.KodEkle("(--- Sol Bölme: Düz bölüm bitişi ---)");
                            }
                        }
                        else
                        {
                            if (!plan.Sol_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Sol Bölme: Düz bölüm başlangıcı ---)");
                                if (sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(-90, xSol, yArka + GIRIS_PAYI);
                                if (sonPozisyonYukarida) _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                sonPozisyonYukarida = true;
                                _gcode.KodEkle("(--- Sol Bölme: Düz bölüm bitişi ---)");
                            }

                            if (!plan.Sol_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Sol Bölme: Açılı bölüm başlangıcı ---)");
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double xHedef = xSol - xyOfset - (tas.TesterePayi / 2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double xBaslangic = xHedef - (zFarkiKisa * tanAci);
                                KafayiYatirVeKonumlan(-90, kesimAcisi, xBaslangic, yBolme);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                sonPozisyonYukarida = true;
                                _gcode.KodEkle("(--- Sol Bölme: Açılı bölüm bitişi ---)");
                            }
                        }
                    }
                    else if (plan.Kenar1_45Derece)
                    {
                        _gcode.KodEkle("(--- Tezgah Sol 45 kesim başlangıcı---)");
                        if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;
                        
                        double teorikZ = yatikKesimZ + zOfset;
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                        double xHedef = xSol - xyOfset - (tas.TesterePayi/2); 
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi; double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef); double xBaslangic = xHedef - (zFarkiKisa * tanAci);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiYatirVeKonumlan(-90, kesimAcisi, xBaslangic, yArka + GIRIS_PAYI);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ); sonPozisyonYukarida = true;
                        _gcode.KodEkle("(--- Tezgah Sol 45 kesim bitişi---)");
                    }
                    else
                    {
                        _gcode.KodEkle("(--- Tezgah Sol Düz kesim başlangıcı---)");
                        if (sonPozisyonYukarida) { _gcode.HizliGit(z: kafaYatmaGuvenlikZ); }
                        KafayiKaldirVeKonumlan(-90, xSol, yArka + GIRIS_PAYI);
                        if (sonPozisyonYukarida) { _gcode.HizliGit(z: duzGuvenliZ); }
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ); sonPozisyonYukarida = false;
                        _gcode.KodEkle("(--- Tezgah Sol Düz kesim bitişi---)");
                    }
                }));
            }

            // -------------------------------------------------------------
            // 2. ÖN KENAR İŞLEMLERİ
            // -------------------------------------------------------------
            if (plan.On_Kesilecek)
            {
                islemler.Add((plan.On_Sira, () => {
                    if (tas.CitaGenisligi > 0 && plan.Kenar2_Cita)
                    {
                        _gcode.KodEkle("(--- ÖN ÇITA KESİMİ BAŞLANGICI ---)");
                        double kesimNoktasi = yOn - (tas.TesterePayi / 2.0) - CITA_ARA_BOSLUK;
                        // A) DÜZ KESİM
                        double yDuzleme = kesimNoktasi - tas.CitaGenisligi - (tas.TesterePayi / 2.0);
                        if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiKaldirVeKonumlan(0, xSol - GIRIS_PAYI, yDuzleme);
                        _gcode.HizliGit(z: duzGuvenliZ);
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ);
                        // B) 45 KESİM
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;
                        double yHedef = kesimNoktasi + xyOfset + (tas.TesterePayi / 2.0);
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : (yatikKesimZ + zOfset);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                        double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                        double yBaslangic = yHedef + (zFarkiKisa * tanAci);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiYatirVeKonumlan(180, kesimAcisi, xSag + GIRIS_PAYI, yBaslangic);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSol - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                        _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2); _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        _gcode.KodEkle("(--- ÖN ÇITA KESİMİ BİTİŞİ ---)");
                        sonPozisyonYukarida = true;
                    }

                    // === ÖN KENAR ANA KESİM (Bölme Destekli) ===
                    double onBolme = plan.On_BolmeNoktasi;
                    bool onBolmeVar = onBolme > 0 && onBolme < tas.En;

                    if (onBolmeVar)
                    {
                        double xBolme = xSol + onBolme;
                        bool ilkAcili = plan.On_IlkBolumAcili;

                        if (ilkAcili)
                        {
                            if (!plan.On_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Ön Bölme: Açılı bölüm başlangıcı ---)");
                                if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double yHedef = yOn - xyOfset - (tas.TesterePayi / 2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double yBaslangic = yHedef - (zFarkiKisa * tanAci);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiYatirVeKonumlan(0, kesimAcisi, xSol - GIRIS_PAYI, yBaslangic);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                sonPozisyonYukarida = true;
                                _gcode.KodEkle("(--- Ön Bölme: Açılı bölüm bitişi ---)");
                            }

                            if (!plan.On_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Ön Bölme: Düz bölüm başlangıcı ---)");
                                KafayiKaldirVeKonumlan(0, xBolme, yOn - onDuzTP);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                sonPozisyonYukarida = false;
                                _gcode.KodEkle("(--- Ön Bölme: Düz bölüm bitişi ---)");
                            }
                        }
                        else
                        {
                            if (!plan.On_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Ön Bölme: Düz bölüm başlangıcı ---)");
                                if (sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(0, xSol - GIRIS_PAYI, yOn - onDuzTP);
                                if (sonPozisyonYukarida) _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                sonPozisyonYukarida = true;
                                _gcode.KodEkle("(--- Ön Bölme: Düz bölüm bitişi ---)");
                            }

                            if (!plan.On_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Ön Bölme: Açılı bölüm başlangıcı ---)");
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double yHedef = yOn - xyOfset - (tas.TesterePayi / 2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double yBaslangic = yHedef - (zFarkiKisa * tanAci);
                                KafayiYatirVeKonumlan(0, kesimAcisi, xBolme, yBaslangic);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                sonPozisyonYukarida = true;
                                _gcode.KodEkle("(--- Ön Bölme: Açılı bölüm bitişi ---)");
                            }
                        }
                    }
                    else if (plan.Kenar2_45Derece)
                    {
                        _gcode.KodEkle("(--- Tezgah Ön 45 kesim başlangıcı---)");
                        if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki;
                        
                        double teorikZ = yatikKesimZ + zOfset;
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                        double yHedef = yOn - xyOfset - (tas.TesterePayi/2);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi; double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef); double yBaslangic = yHedef - (zFarkiKisa * tanAci);
                        KafayiYatirVeKonumlan(0, kesimAcisi, xSol - GIRIS_PAYI, yBaslangic);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ); sonPozisyonYukarida = true;
                        _gcode.KodEkle("(--- Tezgah Ön 45 kesim bitişi---)");
                    }
                    else
                    {
                        _gcode.KodEkle("(--- Tezgah Ön Düz kesim başlangıcı---)");
                        if (sonPozisyonYukarida) { _gcode.HizliGit(z: kafaYatmaGuvenlikZ); }
                        KafayiKaldirVeKonumlan(0, xSol - GIRIS_PAYI, yOn - onDuzTP);
                        if (sonPozisyonYukarida) { _gcode.HizliGit(z: duzGuvenliZ); }
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ); sonPozisyonYukarida = false;
                        _gcode.KodEkle("(--- Tezgah Ön Düz kesim bitişi---)");
                    }
                }));
            }

            // -------------------------------------------------------------
            // 3. SAĞ KENAR İŞLEMLERİ
            // -------------------------------------------------------------
            if (plan.Sag_Kesilecek)
            {
                islemler.Add((plan.Sag_Sira, () => {
                    if (tas.CitaGenisligi > 0 && plan.Kenar3_Cita)
                    {
                        _gcode.KodEkle("(--- SAĞ ÇITA KESİMİ BAŞLANGICI ---)");
                        double kesimNoktasi = xSag + (tas.TesterePayi / 2.0) + CITA_ARA_BOSLUK;
                        // A) DÜZ KESİM
                        double xDuzleme = kesimNoktasi  + tas.CitaGenisligi + (tas.TesterePayi / 2.0);
                        if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiKaldirVeKonumlan(-90, xDuzleme, yArka + GIRIS_PAYI);
                        _gcode.HizliGit(z: duzGuvenliZ);
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ);
                        // B) 45 KESİM
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;
                        double xHedef = kesimNoktasi - xyOfset - (tas.TesterePayi / 2.0);
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : (yatikKesimZ + zOfset);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                        double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                        double xBaslangic = xHedef - (zFarkiKisa * tanAci);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiYatirVeKonumlan(-90, kesimAcisi, xBaslangic, yArka + GIRIS_PAYI);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                        _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2); _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        _gcode.KodEkle("(--- SAĞ ÇITA KESİMİ BİTİŞİ ---)");
                        sonPozisyonYukarida = true;
                    }

                    double sagBolme = plan.Sag_BolmeNoktasi;
                    bool sagBolmeVar = sagBolme > 0 && sagBolme < tas.Boy;

                    if (sagBolmeVar)
                    {
                        double yBolme = yOn + sagBolme;
                        bool ilkAcili = plan.Sag_IlkBolumAcili;

                        if (ilkAcili)
                        {
                            if (!plan.Sag_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Sağ Bölme: Açılı bölüm başlangıcı ---)");
                                if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double xHedef = xSag + xyOfset + (tas.TesterePayi/2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double xBaslangic = xHedef + (zFarkiKisa * tanAci);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiYatirVeKonumlan(90, kesimAcisi, xBaslangic, yOn - GIRIS_PAYI);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                sonPozisyonYukarida = true;
                                _gcode.KodEkle("(--- Sağ Bölme: Açılı bölüm bitişi ---)");
                            }

                            if (!plan.Sag_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Sağ Bölme: Düz bölüm başlangıcı ---)");
                                if (sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(-90, xSag + tas.TesterePayi, yArka + GIRIS_PAYI);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                sonPozisyonYukarida = false;
                                _gcode.KodEkle("(--- Sağ Bölme: Düz bölüm bitişi ---)");
                            }
                        }
                        else
                        {
                            if (!plan.Sag_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Sağ Bölme: Düz bölüm başlangıcı ---)");
                                if (sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(-90, xSag + tas.TesterePayi, yBolme);
                                if (sonPozisyonYukarida) _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                sonPozisyonYukarida = true;
                                _gcode.KodEkle("(--- Sağ Bölme: Düz bölüm bitişi ---)");
                            }

                            if (!plan.Sag_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Sağ Bölme: Açılı bölüm başlangıcı ---)");
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double xHedef = xSag + xyOfset + (tas.TesterePayi/2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double xBaslangic = xHedef + (zFarkiKisa * tanAci);
                                KafayiYatirVeKonumlan(90, kesimAcisi, xBaslangic, yBolme);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yArka + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                sonPozisyonYukarida = true;
                                _gcode.KodEkle("(--- Sağ Bölme: Açılı bölüm bitişi ---)");
                            }
                        }
                    }
                    else if (plan.Kenar3_45Derece)
                    {
                        _gcode.KodEkle("(--- Tezgah Sağ 45 kesim başlangıcı---)");
                        if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;

                        double teorikZ = yatikKesimZ + zOfset;
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                        double xHedef = xSag + xyOfset + (tas.TesterePayi/2);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi; double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef); double xBaslangic = xHedef + (zFarkiKisa * tanAci);
                        KafayiYatirVeKonumlan(90, kesimAcisi, xBaslangic, yOn - GIRIS_PAYI);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yArka + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ); sonPozisyonYukarida = true;
                        _gcode.KodEkle("(--- Tezgah Sağ 45 kesim bitişi---)");
                    }
                    else
                    {
                        _gcode.KodEkle("(--- Tezgah Sağ Düz kesim başlangıcı---)");
                        if (sonPozisyonYukarida) { _gcode.HizliGit(z: kafaYatmaGuvenlikZ); }
                        KafayiKaldirVeKonumlan(-90, xSag + tas.TesterePayi, yArka + GIRIS_PAYI);
                        if (sonPozisyonYukarida) { _gcode.HizliGit(z: duzGuvenliZ); }
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ); sonPozisyonYukarida = false;
                        _gcode.KodEkle("(--- Tezgah Sağ Düz kesim bitişi---)");
                    }
                }));
            }

            // -------------------------------------------------------------
            // 4. ARKA KENAR İŞLEMLERİ
            // -------------------------------------------------------------
            if (plan.Arka_Kesilecek)
            {
                islemler.Add((plan.Arka_Sira, () => {
                    if (tas.CitaGenisligi > 0 && plan.Kenar4_Cita)
                    {
                        _gcode.KodEkle("(--- ARKA ÇITA KESİMİ BAŞLANGICI ---)");
                        double kesimNoktasi = yArka + (tas.TesterePayi / 2.0) + CITA_ARA_BOSLUK;
                        // A) DÜZ KESİM
                        double yDuzleme = kesimNoktasi + tas.CitaGenisligi + (tas.TesterePayi / 2.0);
                        if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiKaldirVeKonumlan(0, xSol - GIRIS_PAYI, yDuzleme);
                        _gcode.HizliGit(z: duzGuvenliZ);
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ);
                        // B) 45 KESİM
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki;
                        double yHedef = kesimNoktasi - xyOfset ;
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : (yatikKesimZ + zOfset);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                        double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                        double yBaslangic = yHedef - (zFarkiKisa * tanAci);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiYatirVeKonumlan(0, kesimAcisi, xSol - GIRIS_PAYI, yBaslangic);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                        _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2); _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        _gcode.KodEkle("(--- ARKA ÇITA KESİMİ BİTİŞİ ---)");
                        sonPozisyonYukarida = true;
                    }

                    double arkaBolme = plan.Arka_BolmeNoktasi;
                    bool arkaBolmeVar = arkaBolme > 0 && arkaBolme < tas.En;

                    if (arkaBolmeVar)
                    {
                        double xBolme = xSag - arkaBolme;
                        bool ilkAcili = plan.Arka_IlkBolumAcili;

                        if (ilkAcili)
                        {
                            if (!plan.Arka_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Arka Bölme: Açılı bölüm başlangıcı ---)");
                                if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double yHedef = yArka + xyOfset + (tas.TesterePayi/2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double yBaslangic = yHedef + (zFarkiKisa * tanAci);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiYatirVeKonumlan(180, kesimAcisi, xSag + GIRIS_PAYI, yBaslangic);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                sonPozisyonYukarida = true;
                                _gcode.KodEkle("(--- Arka Bölme: Açılı bölüm bitişi ---)");
                            }

                            if (!plan.Arka_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Arka Bölme: Düz bölüm başlangıcı ---)");
                                if (sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(0, xSol - GIRIS_PAYI, yArka + arkaDuzTP);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                sonPozisyonYukarida = false;
                                _gcode.KodEkle("(--- Arka Bölme: Düz bölüm bitişi ---)");
                            }
                        }
                        else
                        {
                            if (!plan.Arka_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Arka Bölme: Düz bölüm başlangıcı ---)");
                                if (sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(0, xBolme, yArka + arkaDuzTP);
                                if (sonPozisyonYukarida) _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                sonPozisyonYukarida = true;
                                _gcode.KodEkle("(--- Arka Bölme: Düz bölüm bitişi ---)");
                            }

                            if (!plan.Arka_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Arka Bölme: Açılı bölüm başlangıcı ---)");
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double yHedef = yArka + xyOfset + (tas.TesterePayi/2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double yBaslangic = yHedef + (zFarkiKisa * tanAci);
                                KafayiYatirVeKonumlan(180, kesimAcisi, xBolme, yBaslangic);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xSol - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                sonPozisyonYukarida = true;
                                _gcode.KodEkle("(--- Arka Bölme: Açılı bölüm bitişi ---)");
                            }
                        }
                    }
                    else if (plan.Kenar4_45Derece)
                    {
                        _gcode.KodEkle("(--- Tezgah Arka 45 kesim başlangıcı---)");
                        if (!sonPozisyonYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;
                        
                        double teorikZ = yatikKesimZ + zOfset;
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                        double yHedef = yArka + xyOfset + (tas.TesterePayi/2); 
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi; double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef); double yBaslangic = yHedef + (zFarkiKisa * tanAci);
                        KafayiYatirVeKonumlan(180, kesimAcisi, xSag + GIRIS_PAYI, yBaslangic);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSol - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ); sonPozisyonYukarida = true;
                        _gcode.KodEkle("(--- Tezgah Arka 45 kesim bitişi---)");
                    }
                    else
                    {
                        _gcode.KodEkle("(--- Tezgah Arka Düz kesim başlangıcı---)");
                        if (sonPozisyonYukarida) { _gcode.HizliGit(z: kafaYatmaGuvenlikZ); }
                        KafayiKaldirVeKonumlan(0, xSol - GIRIS_PAYI, yArka + arkaDuzTP);
                        if (sonPozisyonYukarida) { _gcode.HizliGit(z: duzGuvenliZ); }
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ); sonPozisyonYukarida = false;
                        _gcode.KodEkle("(--- Tezgah Arka Düz kesim bitişi---)");
                    }
                }));
            }

            // -------------------------------------------------------------
            // 5. EVYE KESİMLERİ
            // -------------------------------------------------------------
            if (plan.Evye_Kesilecek && tas.Evyeler != null && tas.Evyeler.Count > 0)
            {
                islemler.Add((plan.Evye_Sira, () => {
                   EvyeKesimleriniYap(tas, tahtaYuzeyiZ, kafaYatmaGuvenlikZ, duzGuvenliZ, teorikOfset, duzKesimZ, yOn, yArka, xSol, xSag, kesimAcisi, tanAci, tasUstuZ);
                }));
            }

            // =====================================================================
            // İŞLEMLERİ SIRAYA KOY VE UYGULA
            // =====================================================================
            var siraliIslemler = islemler.OrderBy(x => x.Sira).ToList();
            foreach (var islem in siraliIslemler)
            {
                islem.Islem();
            }

            _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
            KafayiKaldir(0);
            _gcode.Bitir();
            _gcode.DosyayaKaydet(dosyaYolu);
        }

        // --- ÇOKLU TEZGAH G-CODE ÜRETİMİ ---
        /// <summary>
        /// Birden fazla tezgah parçası için tek bir G-Code dosyası üretir.
        /// Her parça GlobalSira'ya göre sıralanır. Araya güvenlik yüksekliği ve ayırıcı yorum eklenir.
        /// </summary>
        public void CokluGCodeOlustur(CokluKesimListesi liste, string dosyaYolu)
        {
            if (liste == null || liste.Gruplar == null || liste.Gruplar.Count == 0)
                throw new Exception("Kesim listesinde hiç tezgah yok.");

            var siraliGruplar = liste.Gruplar.OrderBy(g => g.GlobalSira).ToList();

            // İlk grubun verilerini al (başlangıç kodları için)
            var ilkGrup = siraliGruplar[0];
            double kafaYatmaGuvenlikZ = _ayarlar.GuvenlikMesafesi;

            // Başlangıç kodları (bir kez)
            _gcode.BaslangicKodlari(_ayarlar.DevirHizi, _ayarlar.IlerlemeHizi, kafaYatmaGuvenlikZ);

            _gcode.KodEkle($"(=== ÇOKLU KESİM BAŞLANGICI: {siraliGruplar.Count} ADET TEZGAH ===)");

            for (int i = 0; i < siraliGruplar.Count; i++)
            {
                var grup = siraliGruplar[i];
                var tas = grup.Tas;
                var plan = grup.Plan;

                _gcode.KodEkle($"(========================================)");
                _gcode.KodEkle($"(=== TEZGAH {i + 1}/{siraliGruplar.Count}: {grup.Ad} ===)");
                _gcode.KodEkle($"(=== EBAT: {tas.En}x{tas.Boy} mm ===)");
                _gcode.KodEkle($"(========================================)");

                // Her tezgah öncesi güvenlik yüksekliğine çık
                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                KafayiKaldir(0);

                // Ofset ve döndürme ayarla
                _gcode.OfsetAyarla(tas.OfsetX, tas.OfsetY);
                _gcode.DondurmeAyarla(tas.DondurmeAcisi, tas.DondurmeMerkeziX, tas.DondurmeMerkeziY);

                // Kesim hesaplamaları
                double tahtaYuzeyiZ = -tas.TablaReferansMesafesi;
                double tasUstuZ = tahtaYuzeyiZ + tas.GercekKalinlik;
                double duzGuvenliZ = tasUstuZ + _ayarlar.DuzKesimGuvenlikMesafesi;
                if (duzGuvenliZ > kafaYatmaGuvenlikZ) duzGuvenliZ = kafaYatmaGuvenlikZ;
                OfsetSonucu teorikOfset = KinematikHesaplayici.OfsetleriHesapla(_ayarlar, tas.GercekKalinlik);
                _gcode.KodEkle("EBAT(" + tas.En.ToString() + "x" + tas.Boy.ToString() + ")");

                bool solAlt = _ayarlar.ReferansNoktasi == ReferansNoktasi.SolAlt;
                double yArka = solAlt ? tas.Boy : 0;
                double yOn   = solAlt ? 0 : -tas.Boy;
                double xSol = 0; double xSag = tas.En;
                double duzKesimZ = tahtaYuzeyiZ - tas.DalmaMiktari;
                double kesimAcisi = _ayarlar.KesimAcisi > 0 ? _ayarlar.KesimAcisi : 45.0;
                double aciRadyan = kesimAcisi * (Math.PI / 180.0);
                double tanAci = Math.Tan(aciRadyan);

                double GIRIS_PAYI = _ayarlar.GirisOfseti > 0 ? _ayarlar.GirisOfseti : 10.0;
                double CIKIS_PAYI = _ayarlar.CikisOfseti > 0 ? _ayarlar.CikisOfseti : 10.0;

                // İşlem listesini oluştur (mevcut mantıkla aynı)
                var islemler = new List<(int Sira, Action Islem)>();
                double CITA_ARA_BOSLUK = _ayarlar.TezgahCitaBoslugu > 0 ? _ayarlar.TezgahCitaBoslugu : 0;
                bool sonPozisyonYukarida = true;

                // SOL, ÖN, SAĞ, ARKA, EVYE kenar işlemlerini ekle
                // (Bu kısım GCodeDosyasiOlustur ile aynı mantığı kullanır)
                TekTezgahIslemleriOlustur(islemler, tas, plan, teorikOfset,
                    kafaYatmaGuvenlikZ, duzGuvenliZ, duzKesimZ, tasUstuZ,
                    yArka, yOn, xSol, xSag, kesimAcisi, tanAci, aciRadyan,
                    GIRIS_PAYI, CIKIS_PAYI, CITA_ARA_BOSLUK,
                    tahtaYuzeyiZ, ref sonPozisyonYukarida);

                // İşlemleri sırala ve uygula
                var siraliIslemler = islemler.OrderBy(x => x.Sira).ToList();
                foreach (var islem in siraliIslemler)
                {
                    islem.Islem();
                }

                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                KafayiKaldir(0);

                _gcode.KodEkle($"(=== TEZGAH {i + 1} BİTTİ ===)");
            }

            _gcode.KodEkle("(=== ÇOKLU KESİM BİTİŞİ ===)");
            _gcode.Bitir();
            _gcode.DosyayaKaydet(dosyaYolu);
        }

        /// <summary>
        /// Tek bir tezgah için kenar ve evye kesim işlemlerini hazırlar.
        /// Hem GCodeDosyasiOlustur hem CokluGCodeOlustur tarafından kullanılır.
        /// </summary>
        private void TekTezgahIslemleriOlustur(
            List<(int Sira, Action Islem)> islemler,
            TasBilgisi tas, KesimPlani plan, OfsetSonucu teorikOfset,
            double kafaYatmaGuvenlikZ, double duzGuvenliZ, double duzKesimZ, double tasUstuZ,
            double yArka, double yOn, double xSol, double xSag,
            double kesimAcisi, double tanAci, double aciRadyan,
            double GIRIS_PAYI, double CIKIS_PAYI, double CITA_ARA_BOSLUK,
            double tahtaYuzeyiZ, ref bool sonPozisyonYukarida)
        {
            // Bu metot, mevcut GCodeDosyasiOlustur'daki kenar işlemlerinin aynısını
            // islemler listesine ekler. ref sonPozisyonYukarida kullanılamayacağı için
            // bool değişkeni lambda dışında capture edilir.
            bool _spYukarida = sonPozisyonYukarida;
            bool solAlt = _ayarlar.ReferansNoktasi == ReferansNoktasi.SolAlt;
            double onDuzTP = tas.TesterePayi;
            double arkaDuzTP = 0;
            double yatikKesimZ = tahtaYuzeyiZ - _ayarlar.YatikDalmaMiktari;

            if (plan.Sol_Kesilecek)
            {
                islemler.Add((plan.Sol_Sira, () => {
                    if (tas.CitaGenisligi > 0 && plan.Kenar1_Cita)
                    {
                        _gcode.KodEkle("(--- SOL ÇITA KESİMİ BAŞLANGICI ---)");
                        double kesimNoktasi = xSol - (tas.TesterePayi / 2.0) - CITA_ARA_BOSLUK;
                        double xDuzleme = kesimNoktasi - tas.CitaGenisligi + (tas.TesterePayi / 2.0);
                        if (!_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiKaldirVeKonumlan(-90, xDuzleme, yArka + GIRIS_PAYI);
                        _gcode.HizliGit(z: duzGuvenliZ);
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ);
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;
                        double xHedef = kesimNoktasi + xyOfset + (tas.TesterePayi / 2.0);
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : (yatikKesimZ + zOfset);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                        double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                        double xBaslangic = xHedef + (zFarkiKisa * tanAci);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiYatirVeKonumlan(90, kesimAcisi, xBaslangic, yOn - GIRIS_PAYI);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yArka + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                        _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2); _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        _gcode.KodEkle("(--- SOL ÇITA KESİMİ BİTİŞİ ---)");
                        _spYukarida = true;
                    }

                    double solBolme = plan.Sol_BolmeNoktasi;
                    bool solBolmeVar = solBolme > 0 && solBolme < tas.Boy;

                    if (solBolmeVar)
                    {
                        double yBolme = yArka - solBolme;
                        bool ilkAcili = plan.Sol_IlkBolumAcili;

                        if (ilkAcili)
                        {
                            if (!plan.Sol_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Sol Bölme: Açılı bölüm başlangıcı ---)");
                                if (!_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double xHedef = xSol - xyOfset - (tas.TesterePayi / 2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double xBaslangic = xHedef - (zFarkiKisa * tanAci);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiYatirVeKonumlan(-90, kesimAcisi, xBaslangic, yArka + GIRIS_PAYI);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                _spYukarida = true;
                                _gcode.KodEkle("(--- Sol Bölme: Açılı bölüm bitişi ---)");
                            }

                            if (!plan.Sol_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Sol Bölme: Düz bölüm başlangıcı ---)");
                                if (_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(-90, xSol, yBolme);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                _spYukarida = false;
                                _gcode.KodEkle("(--- Sol Bölme: Düz bölüm bitişi ---)");
                            }
                        }
                        else
                        {
                            if (!plan.Sol_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Sol Bölme: Düz bölüm başlangıcı ---)");
                                if (_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(-90, xSol, yArka + GIRIS_PAYI);
                                if (_spYukarida) _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                _spYukarida = true;
                                _gcode.KodEkle("(--- Sol Bölme: Düz bölüm bitişi ---)");
                            }

                            if (!plan.Sol_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Sol Bölme: Açılı bölüm başlangıcı ---)");
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double xHedef = xSol - xyOfset - (tas.TesterePayi / 2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double xBaslangic = xHedef - (zFarkiKisa * tanAci);
                                KafayiYatirVeKonumlan(-90, kesimAcisi, xBaslangic, yBolme);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                _spYukarida = true;
                                _gcode.KodEkle("(--- Sol Bölme: Açılı bölüm bitişi ---)");
                            }
                        }
                    }
                    else if (plan.Kenar1_45Derece)
                    {
                        _gcode.KodEkle("(--- Tezgah Sol 45 kesim başlangıcı---)");
                        if (!_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;
                        double teorikZ = yatikKesimZ + zOfset;
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                        double xHedef = xSol - xyOfset - (tas.TesterePayi/2);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi; double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef); double xBaslangic = xHedef - (zFarkiKisa * tanAci);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiYatirVeKonumlan(-90, kesimAcisi, xBaslangic, yArka + GIRIS_PAYI);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ); _spYukarida = true;
                        _gcode.KodEkle("(--- Tezgah Sol 45 kesim bitişi---)");
                    }
                    else
                    {
                        _gcode.KodEkle("(--- Tezgah Sol Düz kesim başlangıcı---)");
                        if (_spYukarida) { _gcode.HizliGit(z: kafaYatmaGuvenlikZ); }
                        KafayiKaldirVeKonumlan(-90, xSol, yArka + GIRIS_PAYI);
                        if (_spYukarida) { _gcode.HizliGit(z: duzGuvenliZ); }
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ); _spYukarida = false;
                        _gcode.KodEkle("(--- Tezgah Sol Düz kesim bitişi---)");
                    }
                }));
            }

            if (plan.On_Kesilecek)
            {
                islemler.Add((plan.On_Sira, () => {
                    if (tas.CitaGenisligi > 0 && plan.Kenar2_Cita)
                    {
                        _gcode.KodEkle("(--- ÖN ÇITA KESİMİ BAŞLANGICI ---)");
                        double kesimNoktasi = yOn - (tas.TesterePayi / 2.0) - CITA_ARA_BOSLUK;
                        double yDuzleme = kesimNoktasi - tas.CitaGenisligi - (tas.TesterePayi / 2.0);
                        if (!_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiKaldirVeKonumlan(0, xSol - GIRIS_PAYI, yDuzleme);
                        _gcode.HizliGit(z: duzGuvenliZ);
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ);
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;
                        double yHedef = kesimNoktasi + xyOfset + (tas.TesterePayi / 2.0);
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : (yatikKesimZ + zOfset);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                        double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                        double yBaslangic = yHedef + (zFarkiKisa * tanAci);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiYatirVeKonumlan(180, kesimAcisi, xSag + GIRIS_PAYI, yBaslangic);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSol - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                        _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2); _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        _gcode.KodEkle("(--- ÖN ÇITA KESİMİ BİTİŞİ ---)");
                        _spYukarida = true;
                    }

                    double onBolme = plan.On_BolmeNoktasi;
                    bool onBolmeVar = onBolme > 0 && onBolme < tas.En;

                    if (onBolmeVar)
                    {
                        double xBolme = xSol + onBolme;
                        bool ilkAcili = plan.On_IlkBolumAcili;

                        if (ilkAcili)
                        {
                            if (!plan.On_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Ön Bölme: Açılı bölüm başlangıcı ---)");
                                if (!_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double yHedef = yOn - xyOfset - (tas.TesterePayi / 2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double yBaslangic = yHedef - (zFarkiKisa * tanAci);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiYatirVeKonumlan(0, kesimAcisi, xSol - GIRIS_PAYI, yBaslangic);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                _spYukarida = true;
                                _gcode.KodEkle("(--- Ön Bölme: Açılı bölüm bitişi ---)");
                            }

                            if (!plan.On_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Ön Bölme: Düz bölüm başlangıcı ---)");
                                KafayiKaldirVeKonumlan(0, xBolme, yOn - onDuzTP);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                _spYukarida = false;
                                _gcode.KodEkle("(--- Ön Bölme: Düz bölüm bitişi ---)");
                            }
                        }
                        else
                        {
                            if (!plan.On_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Ön Bölme: Düz bölüm başlangıcı ---)");
                                if (_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(0, xSol - GIRIS_PAYI, yOn - onDuzTP);
                                if (_spYukarida) _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                _spYukarida = true;
                                _gcode.KodEkle("(--- Ön Bölme: Düz bölüm bitişi ---)");
                            }

                            if (!plan.On_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Ön Bölme: Açılı bölüm başlangıcı ---)");
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double yHedef = yOn - xyOfset - (tas.TesterePayi / 2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double yBaslangic = yHedef - (zFarkiKisa * tanAci);
                                KafayiYatirVeKonumlan(0, kesimAcisi, xBolme, yBaslangic);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                _spYukarida = true;
                                _gcode.KodEkle("(--- Ön Bölme: Açılı bölüm bitişi ---)");
                            }
                        }
                    }
                    else if (plan.Kenar2_45Derece)
                    {
                        _gcode.KodEkle("(--- Tezgah Ön 45 kesim başlangıcı---)");
                        if (!_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki;
                        double teorikZ = yatikKesimZ + zOfset;
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                        double yHedef = yOn - xyOfset - (tas.TesterePayi/2);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi; double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef); double yBaslangic = yHedef - (zFarkiKisa * tanAci);
                        KafayiYatirVeKonumlan(0, kesimAcisi, xSol - GIRIS_PAYI, yBaslangic);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ); _spYukarida = true;
                        _gcode.KodEkle("(--- Tezgah Ön 45 kesim bitişi---)");
                    }
                    else
                    {
                        _gcode.KodEkle("(--- Tezgah Ön Düz kesim başlangıcı---)");
                        if (_spYukarida) { _gcode.HizliGit(z: kafaYatmaGuvenlikZ); }
                        KafayiKaldirVeKonumlan(0, xSol - GIRIS_PAYI, yOn - onDuzTP);
                        if (_spYukarida) { _gcode.HizliGit(z: duzGuvenliZ); }
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ); _spYukarida = false;
                        _gcode.KodEkle("(--- Tezgah Ön Düz kesim bitişi---)");
                    }
                }));
            }

            if (plan.Sag_Kesilecek)
            {
                islemler.Add((plan.Sag_Sira, () => {
                    if (tas.CitaGenisligi > 0 && plan.Kenar3_Cita)
                    {
                        _gcode.KodEkle("(--- SAĞ ÇITA KESİMİ BAŞLANGICI ---)");
                        double kesimNoktasi = xSag + (tas.TesterePayi / 2.0) + CITA_ARA_BOSLUK;
                        double xDuzleme = kesimNoktasi + tas.CitaGenisligi + (tas.TesterePayi / 2.0);
                        if (!_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiKaldirVeKonumlan(-90, xDuzleme, yArka + GIRIS_PAYI);
                        _gcode.HizliGit(z: duzGuvenliZ);
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ);
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;
                        double xHedef = kesimNoktasi - xyOfset - (tas.TesterePayi / 2.0);
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : (yatikKesimZ + zOfset);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                        double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                        double xBaslangic = xHedef - (zFarkiKisa * tanAci);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiYatirVeKonumlan(-90, kesimAcisi, xBaslangic, yArka + GIRIS_PAYI);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                        _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2); _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        _gcode.KodEkle("(--- SAĞ ÇITA KESİMİ BİTİŞİ ---)");
                        _spYukarida = true;
                    }

                    double sagBolme = plan.Sag_BolmeNoktasi;
                    bool sagBolmeVar = sagBolme > 0 && sagBolme < tas.Boy;

                    if (sagBolmeVar)
                    {
                        double yBolme = yOn + sagBolme;
                        bool ilkAcili = plan.Sag_IlkBolumAcili;

                        if (ilkAcili)
                        {
                            if (!plan.Sag_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Sağ Bölme: Açılı bölüm başlangıcı ---)");
                                if (!_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double xHedef = xSag + xyOfset + (tas.TesterePayi/2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double xBaslangic = xHedef + (zFarkiKisa * tanAci);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiYatirVeKonumlan(90, kesimAcisi, xBaslangic, yOn - GIRIS_PAYI);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                _spYukarida = true;
                                _gcode.KodEkle("(--- Sağ Bölme: Açılı bölüm bitişi ---)");
                            }

                            if (!plan.Sag_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Sağ Bölme: Düz bölüm başlangıcı ---)");
                                if (_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(-90, xSag + tas.TesterePayi, yArka + GIRIS_PAYI);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                _spYukarida = false;
                                _gcode.KodEkle("(--- Sağ Bölme: Düz bölüm bitişi ---)");
                            }
                        }
                        else
                        {
                            if (!plan.Sag_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Sağ Bölme: Düz bölüm başlangıcı ---)");
                                if (_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(-90, xSag + tas.TesterePayi, yBolme);
                                if (_spYukarida) _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                _spYukarida = true;
                                _gcode.KodEkle("(--- Sağ Bölme: Düz bölüm bitişi ---)");
                            }

                            if (!plan.Sag_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Sağ Bölme: Açılı bölüm başlangıcı ---)");
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double xHedef = xSag + xyOfset + (tas.TesterePayi/2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double xBaslangic = xHedef + (zFarkiKisa * tanAci);
                                KafayiYatirVeKonumlan(90, kesimAcisi, xBaslangic, yBolme);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(y: yArka + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                _spYukarida = true;
                                _gcode.KodEkle("(--- Sağ Bölme: Açılı bölüm bitişi ---)");
                            }
                        }
                    }
                    else if (plan.Kenar3_45Derece)
                    {
                        _gcode.KodEkle("(--- Tezgah Sağ 45 kesim başlangıcı---)");
                        if (!_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;
                        double teorikZ = yatikKesimZ + zOfset;
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                        double xHedef = xSag + xyOfset + (tas.TesterePayi/2);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi; double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef); double xBaslangic = xHedef + (zFarkiKisa * tanAci);
                        KafayiYatirVeKonumlan(90, kesimAcisi, xBaslangic, yOn - GIRIS_PAYI);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yArka + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ); _spYukarida = true;
                        _gcode.KodEkle("(--- Tezgah Sağ 45 kesim bitişi---)");
                    }
                    else
                    {
                        _gcode.KodEkle("(--- Tezgah Sağ Düz kesim başlangıcı---)");
                        if (_spYukarida) { _gcode.HizliGit(z: kafaYatmaGuvenlikZ); }
                        KafayiKaldirVeKonumlan(-90, xSag + tas.TesterePayi, yArka + GIRIS_PAYI);
                        if (_spYukarida) { _gcode.HizliGit(z: duzGuvenliZ); }
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(y: yOn - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ); _spYukarida = false;
                        _gcode.KodEkle("(--- Tezgah Sağ Düz kesim bitişi---)");
                    }
                }));
            }

            if (plan.Arka_Kesilecek)
            {
                islemler.Add((plan.Arka_Sira, () => {
                    if (tas.CitaGenisligi > 0 && plan.Kenar4_Cita)
                    {
                        _gcode.KodEkle("(--- ARKA ÇITA KESİMİ BAŞLANGICI ---)");
                        double kesimNoktasi = yArka + (tas.TesterePayi / 2.0) + CITA_ARA_BOSLUK;
                        double yDuzleme = kesimNoktasi + tas.CitaGenisligi + (tas.TesterePayi / 2.0);
                        if (!_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiKaldirVeKonumlan(0, xSol - GIRIS_PAYI, yDuzleme);
                        _gcode.HizliGit(z: duzGuvenliZ);
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ);
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;
                        double yHedef = kesimNoktasi - xyOfset;
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : (yatikKesimZ + zOfset);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                        double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                        double yBaslangic = yHedef - (zFarkiKisa * tanAci);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiYatirVeKonumlan(0, kesimAcisi, xSol - GIRIS_PAYI, yBaslangic);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                        _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2); _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        _gcode.KodEkle("(--- ARKA ÇITA KESİMİ BİTİŞİ ---)");
                        _spYukarida = true;
                    }

                    double arkaBolme = plan.Arka_BolmeNoktasi;
                    bool arkaBolmeVar = arkaBolme > 0 && arkaBolme < tas.En;

                    if (arkaBolmeVar)
                    {
                        double xBolme = xSag - arkaBolme;
                        bool ilkAcili = plan.Arka_IlkBolumAcili;

                        if (ilkAcili)
                        {
                            if (!plan.Arka_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Arka Bölme: Açılı bölüm başlangıcı ---)");
                                if (!_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double yHedef = yArka + xyOfset + (tas.TesterePayi/2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double yBaslangic = yHedef + (zFarkiKisa * tanAci);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiYatirVeKonumlan(180, kesimAcisi, xSag + GIRIS_PAYI, yBaslangic);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                _spYukarida = true;
                                _gcode.KodEkle("(--- Arka Bölme: Açılı bölüm bitişi ---)");
                            }

                            if (!plan.Arka_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Arka Bölme: Düz bölüm başlangıcı ---)");
                                if (_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(0, xSol - GIRIS_PAYI, yArka + arkaDuzTP);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xBolme, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: duzGuvenliZ);
                                _spYukarida = false;
                                _gcode.KodEkle("(--- Arka Bölme: Düz bölüm bitişi ---)");
                            }
                        }
                        else
                        {
                            if (!plan.Arka_DuzIptal)
                            {
                                _gcode.KodEkle("(--- Arka Bölme: Düz bölüm başlangıcı ---)");
                                if (_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                KafayiKaldirVeKonumlan(0, xBolme, yArka + arkaDuzTP);
                                if (_spYukarida) _gcode.HizliGit(z: duzGuvenliZ);
                                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                _spYukarida = true;
                                _gcode.KodEkle("(--- Arka Bölme: Düz bölüm bitişi ---)");
                            }

                            if (!plan.Arka_AciliIptal)
                            {
                                _gcode.KodEkle("(--- Arka Bölme: Açılı bölüm başlangıcı ---)");
                                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;
                                double teorikZ = yatikKesimZ + zOfset;
                                double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                                double yHedef = yArka + xyOfset + (tas.TesterePayi/2);
                                double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi;
                                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                                double yBaslangic = yHedef + (zFarkiKisa * tanAci);
                                KafayiYatirVeKonumlan(180, kesimAcisi, xBolme, yBaslangic);
                                _gcode.HizliGit(z: yaklasmaZ);
                                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                                _gcode.KesimYap(x: xSol - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi);
                                _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                                _spYukarida = true;
                                _gcode.KodEkle("(--- Arka Bölme: Açılı bölüm bitişi ---)");
                            }
                        }
                    }
                    else if (plan.Kenar4_45Derece)
                    {
                        _gcode.KodEkle("(--- Tezgah Arka 45 kesim başlangıcı---)");
                        if (!_spYukarida) _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                        double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;
                        double teorikZ = yatikKesimZ + zOfset;
                        double zHedef = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - _ayarlar.YatikDalmaMiktari + zOfset - teorikOfset.Z_Kaymasi) : teorikZ;
                        double yHedef = yArka + xyOfset + (tas.TesterePayi/2);
                        double yaklasmaZ = tasUstuZ + zOfset + _ayarlar.YatayKesimYaklasmaMesafesi; double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef); double yBaslangic = yHedef + (zFarkiKisa * tanAci);
                        KafayiYatirVeKonumlan(180, kesimAcisi, xSag + GIRIS_PAYI, yBaslangic);
                        _gcode.HizliGit(z: yaklasmaZ);
                        _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSol - CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ); _spYukarida = true;
                        _gcode.KodEkle("(--- Tezgah Arka 45 kesim bitişi---)");
                    }
                    else
                    {
                        _gcode.KodEkle("(--- Tezgah Arka Düz kesim başlangıcı---)");
                        if (_spYukarida) { _gcode.HizliGit(z: kafaYatmaGuvenlikZ); }
                        KafayiKaldirVeKonumlan(0, xSol - GIRIS_PAYI, yArka + arkaDuzTP);
                        if (_spYukarida) { _gcode.HizliGit(z: duzGuvenliZ); }
                        _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi); _gcode.KesimYap(x: xSag + CIKIS_PAYI, f: _ayarlar.IlerlemeHizi); _gcode.HizliGit(z: duzGuvenliZ); _spYukarida = false;
                        _gcode.KodEkle("(--- Tezgah Arka Düz kesim bitişi---)");
                    }
                }));
            }

            // EVYE KESİMLERİ
            if (plan.Evye_Kesilecek && tas.Evyeler != null && tas.Evyeler.Count > 0)
            {
                islemler.Add((plan.Evye_Sira, () => {
                    EvyeKesimleriniYap(tas, tahtaYuzeyiZ, kafaYatmaGuvenlikZ, duzGuvenliZ, teorikOfset, duzKesimZ, yOn, yArka, xSol, xSag, kesimAcisi, tanAci, tasUstuZ);
                }));
            }

            sonPozisyonYukarida = _spYukarida;
        }
        private void EvyeKesimleriniYap(TasBilgisi tas, double tahtaZ, double kafaYatmaGuvenlikZ, double duzGuvenliZ, OfsetSonucu teorikOfset, double duzKesimZ, double yReferansOn, double yReferansArka, double xSol, double xSag, double aci, double tanAci, double tasUstuZ)
        {
            if (tas.Evyeler == null || tas.Evyeler.Count == 0) return;

            bool solAlt = _ayarlar.ReferansNoktasi == ReferansNoktasi.SolAlt;
            double num5_xy_ofset = teorikOfset.X_Kaymasi;
            double num6_z_ofset = teorikOfset.Z_Kaymasi; 
            double icOfset = _ayarlar.EvyeIcOfset;
            foreach (var evye in tas.Evyeler)
            {
                _gcode.HizliGit(z: kafaYatmaGuvenlikZ);

                double evyeAbsY = (yReferansArka + evye.BaslangicY+(tas.TesterePayi));
                double evyeAbsX = xSol + evye.BaslangicX+(tas.TesterePayi);

                // Evye Y koordinatını hesapla: SolAlt modunda yRef-evyeAbsY, SolUst modunda -evyeAbsY
                // yRef = yReferansArka (SolAlt'ta Boy, SolUst'ta 0)

                // 45 DERECELİK EVYE KESİMLERİ (Testere Payı Yönleri: X+ , Y-)
                if (evye.Tip == EvyeTipi.Kose45)
                {
                    // Evyede de Manuel Z Override kullanıyoruz
                    double teorikZ = duzKesimZ + num6_z_ofset;
                    double zHedef45 = (_ayarlar.ManuelYatikZ > 0)
                    ? _ayarlar.ManuelYatikZ
                    : teorikZ;

                    // ManuelZ sadece Z'yi etkiliyor. X kompanzasyonu yok.

                    double yaklasmaZ = tasUstuZ + num6_z_ofset + _ayarlar.YatayKesimYaklasmaMesafesi;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef45);
                    double yatayFark = zFarkiKisa * tanAci;

                    // --- EVYE 45 DÜZELTMESİ YAPILDI ---
                    // Testere Payı hesaptan çıkarıldı. Saf kinematik kullanılıyor.

                    // 1. ÜST (Arka)
                    double yUst = evyeAbsY;
                    double yKonumUst = yUst + num5_xy_ofset + _ayarlar.Kalibrasyon.On_Kaciklik_Farki;
                    double yUstG1 = solAlt ? (yReferansArka - yKonumUst) : (-yKonumUst);
                    _gcode.KodEkle("(--- Evye 45 ARKA Kesimi Başlangıcı ---)");
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatirVeKonumlan(0, aci, evyeAbsX+icOfset, yUstG1 - yatayFark);
                    _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(y: yUstG1, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: (evyeAbsX + evye.En)-icOfset, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yUstG1 - yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    _gcode.KodEkle("(--- Evye 45 ARKA Kesimi Bitişi ---)");

                    // 2. ALT (Ön)
                    _gcode.KodEkle("(--- Evye 45 ÖN Kesimi Başlangıcı ---)");
                    double yAlt = solAlt ? (yReferansArka - evyeAbsY - evye.Boy) : (-evyeAbsY - evye.Boy); 
                    double yKonumAlt = yAlt + (solAlt ? -num5_xy_ofset : num5_xy_ofset) + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki;

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatirVeKonumlan(180, aci, (evyeAbsX + evye.En)-icOfset, yKonumAlt + yatayFark);
                    _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(y: yKonumAlt, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: evyeAbsX+icOfset, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yKonumAlt + yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    _gcode.KodEkle("(--- Evye 45 ÖN Kesimi Bitişi ---)");

                    // 3. SOL
                    _gcode.KodEkle("(--- Evye 45 SOL Kesimi Başlangıcı ---)");
                    double xSolEvye = evyeAbsX;
                    double xKonumSol = xSolEvye + num5_xy_ofset + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki;
                    double ySolOnG = solAlt ? (yReferansArka - evyeAbsY - evye.Boy) : (-(evyeAbsY+evye.Boy));
                    double ySolArkaG = solAlt ? (yReferansArka - evyeAbsY) : (-evyeAbsY);

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatirVeKonumlan(90, aci, xKonumSol + yatayFark, ySolOnG+icOfset);
                    _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(x: xKonumSol, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: ySolArkaG-icOfset, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xKonumSol + yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    _gcode.KodEkle("(--- Evye 45 SOL Kesimi Bitişi ---)");
                    // 4. SAĞ
                    _gcode.KodEkle("(--- Evye 45 SAĞ Kesimi Başlangıcı ---)");
                    double xSagEvye = evyeAbsX + evye.En;
                    double xKonumSag = xSagEvye - num5_xy_ofset - _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki;
                    double ySagArkaG = solAlt ? (yReferansArka - evyeAbsY) : (-evyeAbsY);
                    double ySagOnG = solAlt ? (yReferansArka - evyeAbsY - evye.Boy) : (-(evyeAbsY+evye.Boy));

                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiYatirVeKonumlan(-90, aci, xKonumSag - yatayFark, ySagArkaG -icOfset);
                    _gcode.HizliGit(z: yaklasmaZ);
                    _gcode.KesimYap(x: xKonumSag, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: ySagOnG+icOfset, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xKonumSag - yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    _gcode.KodEkle("(--- Evye 45 SAĞ Kesimi Bitişi ---)");
                }
                else if (evye.Tip == EvyeTipi.BataryaTapasi || evye.Tip == EvyeTipi.DaireselEvye)
                {
                    // Batarya tapası / Dairesel evye: düz dikdörtgen kesim yok
                    // Aşağıda kendi özel bloklarında işlenecek
                }
                else
                {
                    _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                    KafayiKaldir(0); // Düz Kesimler

                   
                    double minX = evyeAbsX;
                    double maxX = evyeAbsX + evye.En;
                    double minY = evyeAbsY;
                    double maxY = evyeAbsY + evye.Boy;
                    
                    double tp2 = tas.TesterePayi / 2.0;

                    double radiusPayi = (evye.Tip == EvyeTipi.Radiuslu) ? evye.KoseRadiusu : 0;
                    double frezeUzatmaPayi = (evye.Tip == EvyeTipi.Radiuslu && _ayarlar.FrezeModuAktif) ? _ayarlar.Freze.UzatmaMesafesi : 0;

                    double guvenlikPayiX = icOfset + radiusPayi + frezeUzatmaPayi;
                    if (guvenlikPayiX * 2.0 >= evye.En) guvenlikPayiX = (evye.En / 2.0) - 1.0;
                    if (guvenlikPayiX < 0) guvenlikPayiX = 0;

                    double guvenlikPayiY = icOfset + radiusPayi + frezeUzatmaPayi;
                    if (guvenlikPayiY * 2.0 >= evye.Boy) guvenlikPayiY = (evye.Boy / 2.0) - 1.0;
                    if (guvenlikPayiY < 0) guvenlikPayiY = 0;
                    // Evye düz Y koordinatları
                    double dMinY = solAlt ? (yReferansArka - minY) : (-minY);
                    double dMaxY = solAlt ? (yReferansArka - maxY) : (-maxY);

                    // 1. SOL (Düz) -> X + tp2 (Firenin içine, sağa kayar)
                    _gcode.KodEkle("(--- Evye Düz SOL Kesimi Başlangıcı ---)");
                    _gcode.HizliGit(c: -90, x: minX + tp2, y: dMinY - guvenlikPayiY);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: dMaxY + guvenlikPayiY, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KodEkle("(--- Evye Düz SOL Kesimi Bitişi ---)");
                    // 2. ALT (Düz) -> Y -(minY + tp2) (Firenin içine, aşağıya kayar)
                    _gcode.KodEkle("(--- Evye Düz ALT Kesimi Başlangıcı ---)");
                    double dMinYtp = solAlt ? (yReferansArka - (minY + tp2)) : (-(minY + tp2));
                    _gcode.HizliGit(c: 0, x: minX + guvenlikPayiX, y: dMinYtp);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: maxX - guvenlikPayiX, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KodEkle("(--- Evye Düz ALT Kesimi Bitişi ---)");
                    // 3. SAĞ (Düz) -> X - tp2 (Firenin içine, sola kayar)
                    _gcode.KodEkle("(--- Evye Düz SAĞ Kesimi Başlangıcı ---)");
                    _gcode.HizliGit(c: -90, x: maxX - tp2, y: dMinY - guvenlikPayiY);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: dMaxY + guvenlikPayiY, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KodEkle("(--- Evye Düz SAĞ Kesimi Bitişi ---)");
                    // 4. ÜST (Düz) -> Y -(maxY - tp2) (Firenin içine, yukarıya kayar)
                    _gcode.KodEkle("(--- Evye Düz ÜST Kesimi Başlangıcı ---)");
                    double dMaxYtp = solAlt ? (yReferansArka - (maxY - tp2)) : (-(maxY - tp2));
                    _gcode.HizliGit(c: 0, x: minX + guvenlikPayiX, y: dMaxYtp);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: maxX - guvenlikPayiX, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KodEkle("(--- Evye Düz ÜST Kesimi Bitişi ---)");
                    // --- FREZE İŞLEMİ ---
                    if (evye.Tip == EvyeTipi.Radiuslu && _ayarlar.FrezeModuAktif)
                    {
                        double fX = _ayarlar.Freze.X_Ofseti;
                        double fY = _ayarlar.Freze.Y_Ofseti;
                        double fZ = _ayarlar.Freze.Z_Ofseti;
                        double frezeGuvenlikZ = _ayarlar.Freze.GuvenlikMesafesi > 0 ? _ayarlar.Freze.GuvenlikMesafesi : kafaYatmaGuvenlikZ;
                        double frezeGuvenliZ = duzGuvenliZ + fZ;
                        if (frezeGuvenliZ > frezeGuvenlikZ) frezeGuvenliZ = frezeGuvenlikZ;
                        double frezeDalmaZ = duzKesimZ + fZ;
                        double R = evye.KoseRadiusu;
                        double takimYaricap = _ayarlar.Freze.Cap / 2.0;
                        double netRadius = R - takimYaricap;
                        if (netRadius < 0.1) netRadius = 0.1;
                        _gcode.HizliGit(z: frezeGuvenlikZ);
                        _gcode.KodEkle("M5");
                        if (_ayarlar.Freze.SpindleDurmaSuresi > 0)
                            _gcode.KodEkle($"G4 P{_ayarlar.Freze.SpindleDurmaSuresi.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
                        _gcode.HizliGit(c: 0);
                        if (_ayarlar.Freze.SistemTipi == FrezeSistemi.TestereMilinde && _ayarlar.MotorluAciEkseni)
                            _gcode.HizliGit(a: -90);
                        _gcode.HizliGit(z: frezeGuvenliZ);
                        _gcode.KodEkle(_ayarlar.Freze.AktifEtmeKodu);
                        
                        // YENİ: Frezeye özel spindel devri
                        if (_ayarlar.Freze.DevirHizi > 0)
                        {
                            _gcode.KodEkle($"S{_ayarlar.Freze.DevirHizi:0}");
                        }

                        _gcode.KodEkle("G4 X1");

                        // ADIM KALİTESİ: step = 1 olarak güncellendi
                        _gcode.KodEkle("(--- FREZE KÖŞE PATLATMA İŞLEMİ BAŞLANGICI ---)");
                        
                        double frezeUzatma = _ayarlar.Freze.UzatmaMesafesi; // Düz kesime doğru uzatma miktarı (mm)
                        double fDalma = _ayarlar.Freze.DalmaHizi;
                        double fIlerleme = _ayarlar.Freze.IlerlemeHizi;

                        List<PointD> ptsSagAlt = GetArcPoints(maxX - R, minY + R, netRadius, 270, 360, 1);
                        ptsSagAlt.Insert(0, new PointD(maxX - R - frezeUzatma, minY + R - netRadius));
                        ptsSagAlt.Add(new PointD(maxX - R + netRadius, minY + R + frezeUzatma));
                        ZigzagKesimYap(ptsSagAlt, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ, fDalma, fIlerleme, solAlt, yReferansArka);

                        List<PointD> ptsSagUst = GetArcPoints(maxX - R, maxY - R, netRadius, 0, 90, 1);
                        ptsSagUst.Insert(0, new PointD(maxX - R + netRadius, maxY - R - frezeUzatma));
                        ptsSagUst.Add(new PointD(maxX - R - frezeUzatma, maxY - R + netRadius));
                        ZigzagKesimYap(ptsSagUst, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ, fDalma, fIlerleme, solAlt, yReferansArka);

                        List<PointD> ptsSolUst = GetArcPoints(minX + R, maxY - R, netRadius, 90, 180, 1);
                        ptsSolUst.Insert(0, new PointD(minX + R + frezeUzatma, maxY - R + netRadius));
                        ptsSolUst.Add(new PointD(minX + R - netRadius, maxY - R - frezeUzatma));
                        ZigzagKesimYap(ptsSolUst, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ, fDalma, fIlerleme, solAlt, yReferansArka);

                        List<PointD> ptsSolAlt = GetArcPoints(minX + R, minY + R, netRadius, 180, 270, 1);
                        ptsSolAlt.Insert(0, new PointD(minX + R - netRadius, minY + R + frezeUzatma));
                        ptsSolAlt.Add(new PointD(minX + R + frezeUzatma, minY + R - netRadius));
                        ZigzagKesimYap(ptsSolAlt, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ, fDalma, fIlerleme, solAlt, yReferansArka);
                        _gcode.KodEkle("(--- FREZE KÖŞE PATLATMA İŞLEMİ BİTİŞİ ---)");
                        if (evye.CokertmeGenisligi > 0 && evye.CokertmeDerinligi > 0)
                        {
                            _gcode.KodEkle("(--- COKERTME BASLIYOR ---)");
                            CokertmeYazdir(minX, minY, maxX, maxY, evye.KoseRadiusu, evye.CokertmeGenisligi, evye.CokertmeDerinligi, _ayarlar.Freze.Cap, fX, fY, fZ, tahtaZ, tas.GercekKalinlik, frezeGuvenliZ, fDalma, fIlerleme, solAlt, yReferansArka);
                            _gcode.KodEkle("(--- COKERTME BITTI ---)");
                        }

                        _gcode.HizliGit(z: frezeGuvenliZ);
                        _gcode.KodEkle(_ayarlar.Freze.PasifEtmeKodu);
                        _gcode.HizliGit(z: frezeGuvenlikZ);
                        if (_ayarlar.Freze.SistemTipi == FrezeSistemi.TestereMilinde && _ayarlar.MotorluAciEkseni)
                            _gcode.HizliGit(a: 0);
                    }
                }

                // === BATARYA TAPASI (Dairesel Freze Kesim) ===
                if (evye.Tip == EvyeTipi.BataryaTapasi && _ayarlar.FrezeModuAktif)
                {
                    double frezeGuvenlikZ = _ayarlar.Freze.GuvenlikMesafesi > 0 ? _ayarlar.Freze.GuvenlikMesafesi : kafaYatmaGuvenlikZ;
                    _gcode.KodEkle("(--- BATARYA TAPASI BAŞLANGICI ---)");
                    _gcode.HizliGit(z: frezeGuvenlikZ);
                    KafayiKaldir(0);

                    double fX = _ayarlar.Freze.X_Ofseti;
                    double fY = _ayarlar.Freze.Y_Ofseti;
                    double fZ = _ayarlar.Freze.Z_Ofseti;
                    double frezeGuvenliZ = duzGuvenliZ + fZ;
                    if (frezeGuvenliZ > frezeGuvenlikZ) frezeGuvenliZ = frezeGuvenlikZ;
                    double frezeDalmaZ = duzKesimZ + fZ;
                    double fDalma = _ayarlar.Freze.DalmaHizi;
                    double fIlerleme = _ayarlar.Freze.IlerlemeHizi;

                    double tapaCapi = evye.En;
                    double tapaYaricap = tapaCapi / 2.0;
                    double takimYaricap = _ayarlar.Freze.Cap / 2.0;
                    double netRadius = tapaYaricap - takimYaricap;
                    if (netRadius < 0.1) netRadius = 0.1;

                    double merkezX = evyeAbsX + tapaYaricap;
                    double merkezY = solAlt ? (yReferansArka - evyeAbsY - tapaYaricap) : (evyeAbsY + tapaYaricap);

                    _gcode.HizliGit(z: frezeGuvenlikZ);
                    _gcode.KodEkle("M5");
                    if (_ayarlar.Freze.SpindleDurmaSuresi > 0)
                        _gcode.KodEkle($"G4 P{_ayarlar.Freze.SpindleDurmaSuresi.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
                    _gcode.HizliGit(c: 0);
                    if (_ayarlar.Freze.SistemTipi == FrezeSistemi.TestereMilinde && _ayarlar.MotorluAciEkseni)
                        _gcode.HizliGit(a: -90);
                    _gcode.HizliGit(z: frezeGuvenliZ);
                    _gcode.KodEkle(_ayarlar.Freze.AktifEtmeKodu);
                    if (_ayarlar.Freze.DevirHizi > 0)
                        _gcode.KodEkle($"S{_ayarlar.Freze.DevirHizi:0}");
                    _gcode.KodEkle("G4 X1");

                    _gcode.KodEkle($"(BATARYA TAPASI ÇAP={tapaCapi:F1} MM, MERKEZ X={merkezX:F1} Y={merkezY:F1})");

                    List<PointD> daireNoktalar = GetArcPoints(merkezX, merkezY, netRadius, 0, 360, 2);
                    ZigzagKesimYap(daireNoktalar, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ, fDalma, fIlerleme, solAlt ? false : false, 0);

                    _gcode.HizliGit(z: frezeGuvenliZ);
                    _gcode.KodEkle(_ayarlar.Freze.PasifEtmeKodu);
                    _gcode.HizliGit(z: frezeGuvenlikZ);
                    if (_ayarlar.Freze.SistemTipi == FrezeSistemi.TestereMilinde && _ayarlar.MotorluAciEkseni)
                        _gcode.HizliGit(a: 0);
                    _gcode.KodEkle("(--- BATARYA TAPASI BİTİŞİ ---)");
                }

                // === DAİRESEL EVYE KESİMİ ===
                if (evye.Tip == EvyeTipi.DaireselEvye)
                {
                    // Hız azaltma oranı uygula
                    double hizOrani = 1.0 - (_ayarlar.DaireKesimHizAzaltmaOrani / 100.0);
                    if (hizOrani < 0.1) hizOrani = 0.1;
                    if (hizOrani > 1.0) hizOrani = 1.0;

                    if (evye.DaireKesimYontemi == DaireselKesimYontemi.Freze && _ayarlar.FrezeModuAktif)
                    {
                        double frezeGuvenlikZ = _ayarlar.Freze.GuvenlikMesafesi > 0 ? _ayarlar.Freze.GuvenlikMesafesi : kafaYatmaGuvenlikZ;
                        _gcode.KodEkle("(--- DAİRESEL EVYE FREZE KESİMİ BAŞLANGICI ---)");
                        _gcode.HizliGit(z: frezeGuvenlikZ);
                        KafayiKaldir(0);

                        double fX = _ayarlar.Freze.X_Ofseti;
                        double fY = _ayarlar.Freze.Y_Ofseti;
                        double fZ = _ayarlar.Freze.Z_Ofseti;
                        double frezeGuvenliZ = duzGuvenliZ + fZ;
                        if (frezeGuvenliZ > frezeGuvenlikZ) frezeGuvenliZ = frezeGuvenlikZ;
                        double frezeDalmaZ = duzKesimZ + fZ;
                        double fDalma = _ayarlar.Freze.DalmaHizi * hizOrani;
                        double fIlerleme = _ayarlar.Freze.IlerlemeHizi * hizOrani;

                        double tapaCapi = evye.En;
                        double tapaYaricap = tapaCapi / 2.0;
                        double takimYaricap = _ayarlar.Freze.Cap / 2.0;
                        double netRadius = tapaYaricap - takimYaricap;
                        if (netRadius < 0.1) netRadius = 0.1;

                        double merkezX = evyeAbsX + tapaYaricap;
                        double merkezY = solAlt ? (yReferansArka - evyeAbsY - tapaYaricap) : (evyeAbsY + tapaYaricap);

                        _gcode.HizliGit(z: frezeGuvenlikZ);
                        _gcode.KodEkle("M5");
                        if (_ayarlar.Freze.SpindleDurmaSuresi > 0)
                            _gcode.KodEkle($"G4 P{_ayarlar.Freze.SpindleDurmaSuresi.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
                        _gcode.HizliGit(c: 0);
                        if (_ayarlar.Freze.SistemTipi == FrezeSistemi.TestereMilinde && _ayarlar.MotorluAciEkseni)
                            _gcode.HizliGit(a: -90);
                        _gcode.HizliGit(z: frezeGuvenliZ);
                        _gcode.KodEkle(_ayarlar.Freze.AktifEtmeKodu);
                        if (_ayarlar.Freze.DevirHizi > 0)
                            _gcode.KodEkle($"S{_ayarlar.Freze.DevirHizi:0}");
                        _gcode.KodEkle("G4 X1");

                        _gcode.KodEkle($"(DAİRESEL EVYE FREZE ÇAP={tapaCapi:F1} MM, MERKEZ X={merkezX:F1} Y={merkezY:F1})");

                        List<PointD> daireNoktalar = GetArcPoints(merkezX, merkezY, netRadius, 0, 360, 2);
                        ZigzagKesimYap(daireNoktalar, fX, fY, frezeDalmaZ, tas.GercekKalinlik, frezeGuvenliZ, fDalma, fIlerleme, false, 0);

                        _gcode.HizliGit(z: frezeGuvenliZ);
                        _gcode.KodEkle(_ayarlar.Freze.PasifEtmeKodu);
                        _gcode.HizliGit(z: frezeGuvenlikZ);
                        if (_ayarlar.Freze.SistemTipi == FrezeSistemi.TestereMilinde && _ayarlar.MotorluAciEkseni)
                            _gcode.HizliGit(a: 0);
                        _gcode.KodEkle("(--- DAİRESEL EVYE FREZE KESİMİ BİTİŞİ ---)");
                    }
                    else
                    {
                        // Testere ile daire kesimi — Orijinal kanıtlanmış mantık
                        _gcode.KodEkle("(--- DAİRESEL EVYE TESTERE KESİMİ BAŞLANGICI ---)");
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        KafayiKaldir(0);

                        int adimSayisi = evye.DaireAdimSayisi > 0 ? evye.DaireAdimSayisi : 5;
                        double ilerlemeHizi = _ayarlar.IlerlemeHizi * hizOrani;
                        double dalmaHizi = _ayarlar.DalmaHizi * hizOrani;

                        // Yarıçap hesabı: testere payı DAHİL (testere genişliğini telafi et)
                        double yaricapen = (evye.En + tas.TesterePayi) / 2.0;
                        double yaricapboy = (evye.Boy + tas.TesterePayi) / 2.0;
                        double xden = evyeAbsX;
                        double yden = evyeAbsY;

                        // Z hesapları
                        double startZ = tahtaZ + tas.GercekKalinlik;  // Taşın üst yüzeyi
                        double rapidZ = startZ + 2.0;                  // Hızlı inilecek güvenli boşluk
                        double stepSize = tas.GercekKalinlik / adimSayisi; // Her turdaki dalma miktarı

                        _gcode.KodEkle($"(DAİRESEL EVYE ÇAP={evye.En:F1} MM, ADIM={adimSayisi}, STEP={stepSize:F2} MM)");

                        bool ilkNokta = true; // Şeklin başında true, tüm adımlar boyunca geçerli

                        for (int adim = 0; adim < adimSayisi; adim++)
                        {
                            // Mevcut turda inilecek Z hedefi
                            double hedefZ = startZ - ((adim + 1) * stepSize);
                            if (hedefZ < tahtaZ) hedefZ = tahtaZ; // Güvenlik

                            _gcode.KodEkle($"(--- ADIM {adim + 1}/{adimSayisi}: Z={hedefZ:F2} ---)");

                            for (int index = 0; index <= 360; index++)
                            {
                                double num25;
                                double cDegeri;
                                double px, py;

                                if (adim % 2 != 0)
                                {
                                    // Tek adımlar (1, 3, 5...): Ters yön
                                    num25 = (double)index * (Math.PI / 180.0);
                                    cDegeri = 360.0 - index;
                                    px = xden + yaricapen - yaricapen * Math.Sin(num25);
                                    py = yden + yaricapboy * Math.Cos(num25) + yaricapboy;

                                    // Tek adımlarda tüm noktalar G1
                                    double pyG1 = solAlt ? (yReferansArka - py) : (-py);
                                    _gcode.KesimYap(x: px, y: pyG1, c: cDegeri, f: ilerlemeHizi);
                                    if (index == 1) _gcode.KesimYap(z: hedefZ, f: dalmaHizi);
                                }
                                else
                                {
                                    // Çift adımlar (0, 2, 4...): İleri yön
                                    num25 = (double)(-index) * (Math.PI / 180.0);
                                    cDegeri = (double)index;
                                    px = xden + yaricapen - yaricapen * Math.Sin(num25);
                                    py = yden + yaricapboy * Math.Cos(num25) + yaricapboy;

                                    if (ilkNokta)
                                    {
                                        // İLK NOKTA: G0 ile hızlı konumlan + güvenli Z yaklaş
                                        double pyG0 = solAlt ? (yReferansArka - py) : (-py);
                                        _gcode.HizliGit(x: px, y: pyG0, c: cDegeri);
                                        _gcode.HizliGit(z: rapidZ);
                                        ilkNokta = false;
                                    }
                                    else
                                    {
                                        double pyG1b = solAlt ? (yReferansArka - py) : (-py);
                                        _gcode.KesimYap(x: px, y: pyG1b, c: cDegeri, f: ilerlemeHizi);
                                    }
                                    if (index == 1) _gcode.KesimYap(z: hedefZ, f: dalmaHizi);
                                }
                            }
                        }

                        // GÜVENLİ ÇIKIŞ: Önce Z yukarı, sonra güvenli yükseklik
                        _gcode.HizliGit(z: startZ + 5.0);
                        _gcode.HizliGit(z: kafaYatmaGuvenlikZ);
                        _gcode.HizliGit(c: 0);
                        _gcode.KodEkle("(--- DAİRESEL EVYE TESTERE KESİMİ BİTİŞİ ---)");
                    }
                }
            }
        }

        private void ZigzagKesimYap(List<PointD> noktalar, double fX, double fY, double hedefDipZ, double tasKalinligi, double guvenliZ, double dalmaHizi, double ilerlemeHizi, bool solAlt = false, double yRef = 0)
        {
            if (noktalar.Count < 2) return;
            double pasoMiktari = 2.0;
            double baslangicZ = hedefDipZ + tasKalinligi + 2.0;
            PointD startPt = noktalar[0];
            double startY = solAlt ? (startPt.Y - fY) : (-Math.Abs(startPt.Y) - fY);
            _gcode.HizliGit(x: startPt.X - fX, y: startY);
            _gcode.HizliGit(z: baslangicZ);
            double anlikZ = baslangicZ;
            bool ileriYon = true;
            bool ilkDalis = true;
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
                        double hiz = (ilkDalis && k == 0) ? dalmaHizi : ilerlemeHizi;
                        double zy = solAlt ? (noktalar[k].Y - fY) : (-Math.Abs(noktalar[k].Y) - fY);
                        _gcode.KesimYap(x: noktalar[k].X - fX, y: zy, z: tempZ, f: hiz);
                    }
                }
                else
                {
                    for (int k = noktalar.Count - 1; k >= 0; k--)
                    {
                        if (k < noktalar.Count - 1) tempZ -= noktaBasiDusum;
                        if (tempZ < hedefDipZ) tempZ = hedefDipZ;
                        double zy2 = solAlt ? (noktalar[k].Y - fY) : (-Math.Abs(noktalar[k].Y) - fY);
                        _gcode.KesimYap(x: noktalar[k].X - fX, y: zy2, z: tempZ, f: ilerlemeHizi);
                    }
                }
                ilkDalis = false;
                anlikZ = sonrakiZ;
                ileriYon = !ileriYon;
            }
            _gcode.KodEkle("(--- FINISH PASS ---)");
            if (ileriYon)
            {
                for (int k = 0; k < noktalar.Count; k++) { double fy1 = solAlt ? (noktalar[k].Y - fY) : (-Math.Abs(noktalar[k].Y) - fY); _gcode.KesimYap(x: noktalar[k].X - fX, y: fy1, z: hedefDipZ, f: ilerlemeHizi); }
            }
            else
            {
                for (int k = noktalar.Count - 1; k >= 0; k--) { double fy2 = solAlt ? (noktalar[k].Y - fY) : (-Math.Abs(noktalar[k].Y) - fY); _gcode.KesimYap(x: noktalar[k].X - fX, y: fy2, z: hedefDipZ, f: ilerlemeHizi); }
            }
            _gcode.HizliGit(z: guvenliZ);
        }

        private void CokertmeYazdir(double minX, double minY, double maxX, double maxY, double cornerR, double offsetWidth, double targetDepth, double toolDia, double fX, double fY, double fZ, double tablaZ, double tasKalinligi, double guvenliZ, double dalmaHizi, double ilerlemeHizi, bool solAlt = false, double yRef = 0)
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

                double currentOffset = Math.Min(stepOverXY, offsetWidth);
                bool isLastPass = (currentOffset >= offsetWidth);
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

                    double effectiveCornerR = cornerR - toolRad;
                    if (effectiveCornerR < 0.1) effectiveCornerR = 0.1;

                    double cL = pathMinX + effectiveCornerR;
                    double cR = pathMaxX - effectiveCornerR;
                    double cB = pathMinY + effectiveCornerR;
                    double cT = pathMaxY - effectiveCornerR;

                    double startX = cL;
                    double startY = pathMaxY;

                    if (isFirstXYPass)
                    {
                        _gcode.HizliGit(z: guvenliZ);
                        _gcode.HizliGit(x: startX - fX, y: solAlt ? (yRef - Math.Abs(startY) - fY) : (-Math.Abs(startY) - fY));
                        _gcode.KesimYap(z: machineZ, f: dalmaHizi);
                        isFirstXYPass = false;
                    }
                    else
                    {
                        _gcode.KesimYap(x: startX - fX, y: solAlt ? (yRef - Math.Abs(startY) - fY) : (-Math.Abs(startY) - fY), f: ilerlemeHizi);
                    }

                    _gcode.KesimYap(x: cR - fX, f: ilerlemeHizi);
                    RadiusuG1IleDon(cR, cT, effectiveCornerR, 90, 0, fX, fY, true, solAlt, yRef);
                    _gcode.KesimYap(y: solAlt ? (yRef - Math.Abs(cB) - fY) : (-Math.Abs(cB) - fY));
                    RadiusuG1IleDon(cR, cB, effectiveCornerR, 360, 270, fX, fY, true, solAlt, yRef);
                    _gcode.KesimYap(x: cL - fX);
                    RadiusuG1IleDon(cL, cB, effectiveCornerR, 270, 180, fX, fY, true, solAlt, yRef);
                    _gcode.KesimYap(y: solAlt ? (yRef - Math.Abs(cT) - fY) : (-Math.Abs(cT) - fY));
                    RadiusuG1IleDon(cL, cT, effectiveCornerR, 180, 90, fX, fY, true, solAlt, yRef);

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
        
        private void RadiusuG1IleDon(double merkezX, double merkezY, double radius, int baslangicAci, int bitisAci, double fX, double fY, bool saatYonu, bool solAlt = false, double yRef = 0)
        {
            int step = 1;
            if (saatYonu)
            {
                for (int aci = baslangicAci; aci >= bitisAci; aci -= step)
                {
                    PointD p = Hesapla(merkezX, merkezY, radius, aci);
                    _gcode.KesimYap(x: p.X - fX, y: solAlt ? (yRef - Math.Abs(p.Y) - fY) : (-Math.Abs(p.Y) - fY));
                }
                PointD end = Hesapla(merkezX, merkezY, radius, bitisAci);
                _gcode.KesimYap(x: end.X - fX, y: solAlt ? (yRef - Math.Abs(end.Y) - fY) : (-Math.Abs(end.Y) - fY));
            }
            else
            {
                for (int aci = baslangicAci; aci <= bitisAci; aci += step)
                {
                    PointD p = Hesapla(merkezX, merkezY, radius, aci);
                    _gcode.KesimYap(x: p.X - fX, y: solAlt ? (yRef - Math.Abs(p.Y) - fY) : (-Math.Abs(p.Y) - fY));
                }
                PointD end = Hesapla(merkezX, merkezY, radius, bitisAci);
                _gcode.KesimYap(x: end.X - fX, y: solAlt ? (yRef - Math.Abs(end.Y) - fY) : (-Math.Abs(end.Y) - fY));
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