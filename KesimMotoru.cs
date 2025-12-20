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
        private const double YAKLASMA_PAYI = 5.0;

        public KesimMotoru(MakineAyarlari ayarlar)
        {
            _ayarlar = ayarlar;
            _gcode = new GCodeUretici();
        }

        public void GCodeDosyasiOlustur(TasBilgisi tas, KesimPlani plan, string dosyaYolu)
        {
            _gcode.BaslangicKodlari(_ayarlar.DevirHizi, _ayarlar.IlerlemeHizi,_ayarlar.GuvenlikMesafesi);

            // 1. Teorik Ofsetleri Al
            OfsetSonucu teorikOfset = KinematikHesaplayici.OfsetleriHesapla(_ayarlar);

            // 2. KOORDİNAT SİSTEMİ
            double yArka = 0;
            double yOn = -tas.Boy;
            double xSol = 0;
            double xSag = tas.En;

            // Z Kotları
            double tahtaYuzeyiZ = -tas.TablaReferansMesafesi;
            double duzKesimZ = tahtaYuzeyiZ - tas.DalmaMiktari;
            double tasUstuZ = tahtaYuzeyiZ + tas.GercekKalinlik;

            double guvenliZ = tasUstuZ + _ayarlar.GuvenlikMesafesi;
            double duzGuvenliZ = tasUstuZ + _ayarlar.DuzKesimGuvenlikMesafesi;

            // --- DİNAMİK AÇI HESABI ---
            double kesimAcisi = _ayarlar.KesimAcisi > 0 ? _ayarlar.KesimAcisi : 45.0;
            double aciRadyan = kesimAcisi * (Math.PI / 180.0);
            double tanAci = Math.Tan(aciRadyan);

            // =============================================================================
            // A) ÇITA (DAMAR) KESİM OPERASYONU
            // =============================================================================
            double damarFarki = 0;
            if (tas.GercekKalinlik > 0) damarFarki = 20.0 - tas.GercekKalinlik;
            double CITA_ARA_BOSLUK = _ayarlar.TezgahCitaBoslugu > 0 ? _ayarlar.TezgahCitaBoslugu : 3.0;

            if (tas.CitaGenisligi > 0)
            {
                double citaMesafesi = tas.CitaGenisligi + tas.TesterePayi;

                // 1. SOL ÇITA (C90)
                if (plan.Kenar1_Cita)
                {
                    double xDuzleme = xSol - citaMesafesi - tas.CitaGenisligi - tas.TesterePayi;
                    _gcode.HizliGit(c: -90, a: 0);
                    _gcode.HizliGit(x: xDuzleme, y: yArka + 10);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: yOn - 10, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    double xCita45 = xSol - citaMesafesi;
                    double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                    double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki + damarFarki;

                    double xHedefMakine = xCita45 + xyOfset + tas.TesterePayi + CITA_ARA_BOSLUK;
                    double zHedef = duzKesimZ + zOfset;
                    double ofsetliGuvenliZ = guvenliZ + zOfset;

                    double yaklasmaZ = tasUstuZ + zOfset + YAKLASMA_PAYI;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                    double xBaslangic = xHedefMakine + (zFarkiKisa * tanAci);

                    _gcode.HizliGit(c: 90, a: -kesimAcisi);
                    _gcode.HizliGit(x: xBaslangic, y: yOn);
                    _gcode.HizliGit(z: ofsetliGuvenliZ);
                    _gcode.HizliGit(z: yaklasmaZ);

                    _gcode.KesimYap(x: xHedefMakine, z: zHedef, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: yArka, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                    _gcode.HizliGit(z: ofsetliGuvenliZ);
                }

                // 2. ÖN ÇITA (C180)
                if (plan.Kenar2_Cita)
                {
                    double yDuzleme = yOn - citaMesafesi - tas.CitaGenisligi - tas.TesterePayi;
                    _gcode.HizliGit(c: 0, a: 0);
                    _gcode.HizliGit(x: xSol - 10, y: yDuzleme);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: xSag + 10, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    double yCita45 = yOn - citaMesafesi;
                    double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                    double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki + damarFarki;

                    double yHedefMakine = yCita45 + xyOfset + tas.TesterePayi + CITA_ARA_BOSLUK;
                    double zHedef = duzKesimZ + zOfset;
                    double ofsetliGuvenliZ = guvenliZ + zOfset;

                    double yaklasmaZ = tasUstuZ + zOfset + YAKLASMA_PAYI;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                    double yBaslangic = yHedefMakine + (zFarkiKisa * tanAci);

                    _gcode.HizliGit(c: 180, a: -kesimAcisi);
                    _gcode.HizliGit(x: xSag, y: yBaslangic);
                    _gcode.HizliGit(z: ofsetliGuvenliZ);
                    _gcode.HizliGit(z: yaklasmaZ);

                    _gcode.KesimYap(y: yHedefMakine, z: zHedef, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: xSol, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                    _gcode.HizliGit(z: ofsetliGuvenliZ);
                }

                // 3. SAĞ ÇITA (C-90)
                if (plan.Kenar3_Cita)
                {
                    double xDuzleme = xSag + citaMesafesi + tas.CitaGenisligi + tas.TesterePayi;
                    _gcode.HizliGit(c: -90, a: 0);
                    _gcode.HizliGit(x: xDuzleme, y: yArka + 10);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: yOn - 10, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    double xCita45 = xSag + citaMesafesi;
                    double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                    double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki + damarFarki;

                    double xHedefMakine = xCita45 - xyOfset - tas.TesterePayi - CITA_ARA_BOSLUK;
                    double zHedef = duzKesimZ + zOfset;
                    double ofsetliGuvenliZ = guvenliZ + zOfset;

                    double yaklasmaZ = tasUstuZ + zOfset + YAKLASMA_PAYI;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                    double xBaslangic = xHedefMakine - (zFarkiKisa * tanAci);

                    _gcode.HizliGit(c: -90, a: -kesimAcisi);
                    _gcode.HizliGit(x: xBaslangic, y: yArka);
                    _gcode.HizliGit(z: ofsetliGuvenliZ);
                    _gcode.HizliGit(z: yaklasmaZ);

                    _gcode.KesimYap(x: xHedefMakine, z: zHedef, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: yOn, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                    _gcode.HizliGit(z: ofsetliGuvenliZ);
                }

                // 4. ARKA ÇITA (C0)
                if (plan.Kenar4_Cita)
                {
                    double yDuzleme = yArka + citaMesafesi + tas.CitaGenisligi + tas.TesterePayi;
                    _gcode.HizliGit(c: 0, a: 0);
                    _gcode.HizliGit(x: xSol - 10, y: yDuzleme);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: xSag + 10, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    double yCita45 = yArka + citaMesafesi;
                    double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                    double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki + damarFarki;

                    double yHedefMakine = yCita45 - xyOfset - tas.TesterePayi - CITA_ARA_BOSLUK;
                    double zHedef = duzKesimZ + zOfset;
                    double ofsetliGuvenliZ = guvenliZ + zOfset;

                    double yaklasmaZ = tasUstuZ + zOfset + YAKLASMA_PAYI;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                    double yBaslangic = yHedefMakine - (zFarkiKisa * tanAci);

                    _gcode.HizliGit(c: 0, a: -kesimAcisi);
                    _gcode.HizliGit(x: xSol, y: yBaslangic);
                    _gcode.HizliGit(z: ofsetliGuvenliZ);
                    _gcode.HizliGit(z: yaklasmaZ);

                    _gcode.KesimYap(y: yHedefMakine, z: zHedef, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: xSag, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                    _gcode.HizliGit(z: ofsetliGuvenliZ);
                }
            }

            // =========================================================
            // B) ANA KESİM DÖNGÜSÜ (DIŞ TEZGAH)
            // =========================================================

            double solDamarOfseti = plan.Kenar1_Cita ? damarFarki : 0;
            if (plan.Kenar1_45Derece)
            {
                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sol_Z_Farki;
                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sol_Kaciklik_Farki + solDamarOfseti;
                double xHedef = xSol - xyOfset - tas.TesterePayi; double zHedef = duzKesimZ + zOfset; double ofsetliGuvenliZ = guvenliZ + zOfset;
                double yaklasmaZ = tasUstuZ + zOfset + YAKLASMA_PAYI;
                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                double xBaslangic = xHedef - (zFarkiKisa * tanAci);

                _gcode.HizliGit(c: -90, a: -kesimAcisi);
                _gcode.HizliGit(x: xBaslangic, y: yArka);
                _gcode.HizliGit(z: ofsetliGuvenliZ);
                _gcode.HizliGit(z: yaklasmaZ);

                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(y: yOn, f: _ayarlar.IlerlemeHizi);
                _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                _gcode.HizliGit(z: ofsetliGuvenliZ);
            }
            else
            {
                _gcode.HizliGit(c: -90, a: 0);
                _gcode.HizliGit(x: xSol - tas.TesterePayi, y: yArka);
                _gcode.HizliGit(z: duzGuvenliZ);
                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(y: yOn, f: _ayarlar.IlerlemeHizi);
                _gcode.HizliGit(z: duzGuvenliZ);
            }

            double onDamarOfseti = plan.Kenar2_Cita ? damarFarki : 0;
            if (plan.Kenar2_45Derece)
            {
                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.On_Z_Farki;
                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.On_Kaciklik_Farki + onDamarOfseti;
                double yHedef = yOn - xyOfset - tas.TesterePayi; double zHedef = duzKesimZ + zOfset; double ofsetliGuvenliZ = guvenliZ + zOfset;
                double yaklasmaZ = tasUstuZ + zOfset + YAKLASMA_PAYI;
                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                double yBaslangic = yHedef - (zFarkiKisa * tanAci);

                _gcode.HizliGit(c: 0, a: -kesimAcisi);
                _gcode.HizliGit(x: xSol, y: yBaslangic);
                _gcode.HizliGit(z: ofsetliGuvenliZ);
                _gcode.HizliGit(z: yaklasmaZ);

                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(x: xSag, f: _ayarlar.IlerlemeHizi);
                _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                _gcode.HizliGit(z: ofsetliGuvenliZ);
            }
            else
            {
                _gcode.HizliGit(c: 0, a: 0);
                _gcode.HizliGit(x: xSol, y: yOn - tas.TesterePayi);
                _gcode.HizliGit(z: duzGuvenliZ);
                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(x: xSag, f: _ayarlar.IlerlemeHizi);
                _gcode.HizliGit(z: duzGuvenliZ);
            }

            double sagDamarOfseti = plan.Kenar3_Cita ? damarFarki : 0;
            if (plan.Kenar3_45Derece)
            {
                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Sag_Z_Farki;
                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Sag_Kaciklik_Farki + sagDamarOfseti;
                double xHedef = xSag + xyOfset + tas.TesterePayi; double zHedef = duzKesimZ + zOfset; double ofsetliGuvenliZ = guvenliZ + zOfset;
                double yaklasmaZ = tasUstuZ + zOfset + YAKLASMA_PAYI;
                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                double xBaslangic = xHedef + (zFarkiKisa * tanAci);

                _gcode.HizliGit(c: 90, a: -kesimAcisi);
                _gcode.HizliGit(x: xBaslangic, y: yOn);
                _gcode.HizliGit(z: ofsetliGuvenliZ);
                _gcode.HizliGit(z: yaklasmaZ);

                _gcode.KesimYap(x: xHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(y: yArka, f: _ayarlar.IlerlemeHizi);
                _gcode.KesimYap(x: xBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                _gcode.HizliGit(z: ofsetliGuvenliZ);
            }
            else
            {
                _gcode.HizliGit(c: 90, a: 0);
                _gcode.HizliGit(x: xSag + tas.TesterePayi, y: yOn);
                _gcode.HizliGit(z: duzGuvenliZ);
                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(y: yArka, f: _ayarlar.IlerlemeHizi);
                _gcode.HizliGit(z: duzGuvenliZ);
            }

            double arkaDamarOfseti = plan.Kenar4_Cita ? damarFarki : 0;
            if (plan.Kenar4_45Derece)
            {
                double zOfset = teorikOfset.Z_Kaymasi + _ayarlar.Kalibrasyon.Arka_Z_Farki;
                double xyOfset = teorikOfset.X_Kaymasi + _ayarlar.Kalibrasyon.Arka_Kaciklik_Farki + arkaDamarOfseti;
                double yHedef = yArka + xyOfset + tas.TesterePayi; double zHedef = duzKesimZ + zOfset; double ofsetliGuvenliZ = guvenliZ + zOfset;
                double yaklasmaZ = tasUstuZ + zOfset + YAKLASMA_PAYI;
                double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
                double yBaslangic = yHedef + (zFarkiKisa * tanAci);

                _gcode.HizliGit(c: 180, a: -kesimAcisi);
                _gcode.HizliGit(x: xSag, y: yBaslangic);
                _gcode.HizliGit(z: ofsetliGuvenliZ);
                _gcode.HizliGit(z: yaklasmaZ);

                _gcode.KesimYap(y: yHedef, z: zHedef, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(x: xSol, f: _ayarlar.IlerlemeHizi);
                _gcode.KesimYap(y: yBaslangic, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 2);
                _gcode.HizliGit(z: ofsetliGuvenliZ);
            }
            else
            {
                _gcode.HizliGit(c: 0, a: 0);
                _gcode.HizliGit(x: xSol, y: yArka + tas.TesterePayi);
                _gcode.HizliGit(z: duzGuvenliZ);
                _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                _gcode.KesimYap(x: xSag, f: _ayarlar.IlerlemeHizi);
                _gcode.HizliGit(z: duzGuvenliZ);
            }

            EvyeKesimleriniYap(tas, tahtaYuzeyiZ, guvenliZ, duzGuvenliZ, teorikOfset, duzKesimZ, yOn, yArka, xSol, xSag, kesimAcisi, tanAci, tasUstuZ);

            _gcode.HizliGit(z: duzGuvenliZ + 50);

            _gcode.Bitir();
            _gcode.DosyayaKaydet(dosyaYolu);
            MessageBox.Show("G-Code başarıyla oluşturuldu: " + dosyaYolu);
        }

        private void EvyeKesimleriniYap(TasBilgisi tas, double tahtaZ, double guvenliZ, double duzGuvenliZ, OfsetSonucu ofset, double duzKesimZ, double yReferansOn, double yReferansArka, double xSol, double xSag, double aci, double tanAci, double tasUstuZ)
        {
            if (tas.Evyeler == null || tas.Evyeler.Count == 0) return;

            double num5_xy_ofset = ofset.X_Kaymasi;
            double num6_z_ofset = ofset.Z_Kaymasi;
            double eskiHedefZ = tahtaZ;

            foreach (var evye in tas.Evyeler)
            {
                _gcode.HizliGit(z: duzGuvenliZ);

                double evyeAbsY = (yReferansArka - evye.BaslangicY) - evye.Boy;
                double evyeAbsX = xSol + evye.BaslangicX;

                if (evye.Tip == EvyeTipi.Kose45)
                {
                    double zHedef45 = eskiHedefZ + num6_z_ofset;
                    double guvenliZ45 = guvenliZ + num6_z_ofset;

                    double yaklasmaZ = tasUstuZ + num6_z_ofset + YAKLASMA_PAYI;
                    double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef45);
                    double yatayFark = zFarkiKisa * tanAci;

                    // 1. ÜST (C0)
                    double yUst = evyeAbsY + evye.Boy;
                    double yKonumUst = yUst + num5_xy_ofset - tas.TesterePayi;
                    _gcode.HizliGit(c: 0, a: -aci);
                    _gcode.HizliGit(x: evyeAbsX, y: yKonumUst - yatayFark);
                    _gcode.HizliGit(z: guvenliZ45);
                    _gcode.HizliGit(z: yaklasmaZ);

                    _gcode.KesimYap(y: yKonumUst, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: evyeAbsX + evye.En, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yKonumUst - yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: guvenliZ45);

                    // 2. ALT (C180)
                    double yAlt = evyeAbsY;
                    double yKonumAlt = yAlt - num5_xy_ofset + tas.TesterePayi;
                    _gcode.HizliGit(c: 180, a: -aci);
                    _gcode.HizliGit(x: evyeAbsX + evye.En, y: yKonumAlt + yatayFark);
                    _gcode.HizliGit(z: guvenliZ45);
                    _gcode.HizliGit(z: yaklasmaZ);

                    _gcode.KesimYap(y: yKonumAlt, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: evyeAbsX, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(y: yKonumAlt + yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: guvenliZ45);

                    // 3. SOL (C90)
                    double xSolEvye = evyeAbsX;
                    double xKonumSol = xSolEvye - num5_xy_ofset + tas.TesterePayi;
                    _gcode.HizliGit(c: 90, a: -aci);
                    _gcode.HizliGit(x: xKonumSol + yatayFark, y: evyeAbsY);
                    _gcode.HizliGit(z: guvenliZ45);
                    _gcode.HizliGit(z: yaklasmaZ);

                    _gcode.KesimYap(x: xKonumSol, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: evyeAbsY + evye.Boy, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xKonumSol + yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: guvenliZ45);

                    // 4. SAĞ (C-90)
                    double xSagEvye = evyeAbsX + evye.En;
                    double xKonumSag = xSagEvye + num5_xy_ofset - tas.TesterePayi;
                    _gcode.HizliGit(c: -90, a: -aci);
                    _gcode.HizliGit(x: xKonumSag - yatayFark, y: evyeAbsY + evye.Boy);
                    _gcode.HizliGit(z: guvenliZ45);
                    _gcode.HizliGit(z: yaklasmaZ);

                    _gcode.KesimYap(x: xKonumSag, z: zHedef45, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: evyeAbsY, f: _ayarlar.IlerlemeHizi);
                    _gcode.KesimYap(x: xKonumSag - yatayFark, z: yaklasmaZ, f: _ayarlar.IlerlemeHizi * 10);
                    _gcode.HizliGit(z: guvenliZ45);
                }

                else
                {
                    _gcode.HizliGit(c: 0, a: 0);
                    double icOfset = _ayarlar.EvyeIcOfset;
                    double guvenlikPayi = icOfset + evye.KoseRadiusu;
                    double minX = evyeAbsX; double maxX = evyeAbsX + evye.En;
                    double minY = evyeAbsY; double maxY = evyeAbsY + evye.Boy;

                    // 1. SOL (C-90)
                    _gcode.HizliGit(c: -90);
                    _gcode.HizliGit(x: minX - tas.TesterePayi, y: maxY - guvenlikPayi);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KodEkle("G0Z 0");
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: minY + guvenlikPayi, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    // 2. ALT (C0)
                    _gcode.HizliGit(c: 0);
                    _gcode.HizliGit(x: minX + guvenlikPayi, y: minY - tas.TesterePayi);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KodEkle("G0Z 0");
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: maxX - guvenlikPayi, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    // 3. SAĞ (C-90)
                    _gcode.HizliGit(c: -90);
                    _gcode.HizliGit(x: maxX + tas.TesterePayi, y: maxY - guvenlikPayi);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KodEkle("G0Z 0");
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(y: minY + guvenlikPayi, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    // 4. ÜST (C0)
                    _gcode.HizliGit(c: 0);
                    _gcode.HizliGit(x: minX + guvenlikPayi, y: maxY + tas.TesterePayi);
                    _gcode.HizliGit(z: duzGuvenliZ);
                    _gcode.KodEkle("G0Z 0");
                    _gcode.KesimYap(z: duzKesimZ, f: _ayarlar.DalmaHizi);
                    _gcode.KesimYap(x: maxX - guvenlikPayi, f: _ayarlar.IlerlemeHizi);
                    _gcode.HizliGit(z: duzGuvenliZ);

                    // --- FREZE İŞLEMİ ---
                    if (evye.Tip == EvyeTipi.Radiuslu && _ayarlar.FrezeModuAktif)
                    {
                        double fX = _ayarlar.Freze.X_Ofseti; double fY = _ayarlar.Freze.Y_Ofseti; double fZ = _ayarlar.Freze.Z_Ofseti;
                        double takimYaricap = _ayarlar.Freze.Cap / 2.0;

                        // GÜNCELLEME: Freze Güvenli Z = (DüzGüvenli + Ofset) -> Artık Taş Kalınlığını eklemiyoruz (Ayarlardaki çifte hesabı düzelttik)
                        // GüvenliZ zaten (tasUstu + pay). Buna fZ eklersek yeterli.
                        double frezeGuvenliZ = duzGuvenliZ + fZ;

                        // Dalma Hedefi: (Tabla - 2) + fZ.
                        double frezeDalmaZ = duzKesimZ + fZ;

                        double R = evye.KoseRadiusu;
                        double netRadius = R - takimYaricap; if (netRadius < 0.1) netRadius = 0.1;

                        _gcode.HizliGit(c: 0, a: 0);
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
                            CokertmeYazdir(minX, minY, maxX, maxY, evye.KoseRadiusu,
                                           evye.CokertmeGenisligi, evye.CokertmeDerinligi,
                                           _ayarlar.Freze.Cap, fX, fY, fZ,
                                           tahtaZ, tas.GercekKalinlik, frezeGuvenliZ);
                        }

                        _gcode.HizliGit(z: frezeGuvenliZ);
                        _gcode.KodEkle(_ayarlar.Freze.PasifEtmeKodu);
                        _gcode.HizliGit(z: _ayarlar.PivotMesafesi + 200);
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
                        if (k > 0) tempZ -= noktaBasiDusum; if (tempZ < hedefDipZ) tempZ = hedefDipZ;
                        _gcode.KesimYap(x: noktalar[k].X + fX, y: noktalar[k].Y + fY, z: tempZ, f: _ayarlar.DalmaHizi);
                    }
                }
                else
                {
                    for (int k = noktalar.Count - 1; k >= 0; k--)
                    {
                        if (k < noktalar.Count - 1) tempZ -= noktaBasiDusum; if (tempZ < hedefDipZ) tempZ = hedefDipZ;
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

        private void CokertmeYazdir(double minX, double minY, double maxX, double maxY, double cornerR,
                                    double offsetWidth, double targetDepth, double toolDia,
                                    double fX, double fY, double fZ,
                                    double tablaZ, double tasKalinligi, double guvenliZ)
        {
            double toolRad = toolDia / 2.0;
            double stepDownZ = 3.0;
            double stepOverXY = toolDia * 0.6;

            // DÜZELTME: Taşın üstü = (Tabla Z + Kalınlık) + fZ
            // İkinci kez kalınlık eklemiyoruz.
            double tasUstuZ = (tablaZ + tasKalinligi) + fZ;
            double currentDepth = 0;

            while (currentDepth < targetDepth)
            {
                currentDepth += stepDownZ;
                if (currentDepth > targetDepth) currentDepth = targetDepth;
                double machineZ = tasUstuZ - currentDepth;
                _gcode.KodEkle($"(Z Seviyesi: -{currentDepth}mm)");
                double startOffset = 0;
                double endOffset = offsetWidth;
                int passes = (int)Math.Ceiling((endOffset - startOffset) / stepOverXY) + 1;

                for (int p = 0; p < passes; p++)
                {
                    double currentOffset;
                    if (p == 0) currentOffset = startOffset;
                    else if (p == passes - 1) currentOffset = endOffset;
                    else currentOffset = startOffset + (p * stepOverXY);

                    double radiusForPath = (cornerR + currentOffset) + toolRad;
                    double cornerCenterX_SolAlt = minX + cornerR;
                    double cornerCenterY_SolAlt = minY + cornerR;
                    double cornerCenterX_SagAlt = maxX - cornerR;
                    double cornerCenterY_SagAlt = minY + cornerR;
                    double cornerCenterX_SagUst = maxX - cornerR;
                    double cornerCenterY_SagUst = maxY - cornerR;
                    double cornerCenterX_SolUst = minX + cornerR;
                    double cornerCenterY_SolUst = maxY - cornerR;
                    double solX = cornerCenterX_SolUst - radiusForPath;

                    if (p == 0)
                    {
                        _gcode.HizliGit(z: guvenliZ);
                        _gcode.HizliGit(x: solX + fX, y: cornerCenterY_SolAlt + fY);
                        _gcode.KesimYap(z: machineZ, f: _ayarlar.DalmaHizi);
                    }
                    else
                    {
                        _gcode.KesimYap(x: solX + fX, y: cornerCenterY_SolAlt + fY);
                    }
                    _gcode.KesimYap(y: cornerCenterY_SolUst + fY, f: _ayarlar.IlerlemeHizi);
                    RadiusuG1IleDon(cornerCenterX_SolUst, cornerCenterY_SolUst, radiusForPath, 180, 90, -fX, -fY, true);
                    _gcode.KesimYap(x: cornerCenterX_SagUst + fX);
                    RadiusuG1IleDon(cornerCenterX_SagUst, cornerCenterY_SagUst, radiusForPath, 90, 0, -fX, -fY, true);
                    _gcode.KesimYap(y: cornerCenterY_SagAlt + fY);
                    RadiusuG1IleDon(cornerCenterX_SagAlt, cornerCenterY_SagAlt, radiusForPath, 360, 270, -fX, -fY, true);
                    _gcode.KesimYap(x: cornerCenterX_SolAlt + fX);
                    RadiusuG1IleDon(cornerCenterX_SolAlt, cornerCenterY_SolAlt, radiusForPath, 270, 180, -fX, -fY, true);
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