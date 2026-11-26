using System;
using System.Collections.Generic;

namespace EVYELI4TARAFADA
{
    public enum EvyeTipi
    {
        Radiuslu,
        Kose45,
        Duz,
        BataryaTapasi,   // Dairesel freze kesim (batarya tapası deliği)
        DaireselEvye     // Yuvarlak evye (testere veya freze ile)
    }

    /// <summary>
    /// Dairesel evye kesim yöntemi
    /// </summary>
    public enum DaireselKesimYontemi
    {
        Testere,   // Testere ile kademeli dalarak C ekseni ile dairesel kesim
        Freze      // Freze ucu ile batarya tapası mantığında kesim
    }

    /// <summary>
    /// Evye ölçüsünün alındığı nokta: kenarına mı yoksa merkezine mi?
    /// </summary>
    public enum OlcuNoktasi
    {
        Kenar,   // Ölçü evyenin en yakın kenarına
        Merkez   // Ölçü evyenin merkezine
    }

    /// <summary>
    /// X ekseninde ölçünün hangi taş kenarından alındığı
    /// </summary>
    public enum YatayYon
    {
        Soldan,
        Sagdan
    }

    /// <summary>
    /// Y ekseninde ölçünün hangi taş kenarından alındığı
    /// </summary>
    public enum DikeyYon
    {
        Arkadan,  // Üstten (arka kenardan)
        Onden     // Alttan (ön kenardan)
    }

    /// <summary>
    /// Batarya tapasının konumlandırma modu
    /// </summary>
    public enum BataryaXKonum
    {
        EvyeMerkezi,   // Evyenin tam ortasında
        EvyeSolundan,  // Evyenin sol kenarından mesafe
        EvyeSagindan,  // Evyenin sağ kenarından mesafe
        Bagimsiz       // Evyeden bağımsız — doğrudan taş üzerinde X/Y koordinatı
    }

    /// <summary>
    /// Koordinat sistemi referans noktası.
    /// SolUst: Mevcut sistem (Y- aşağı, referans arka-sol köşe)
    /// SolAlt: Yeni sistem (Y+ yukarı, referans ön-sol köşe, 1. çeyrek)
    /// </summary>
    public enum ReferansNoktasi
    {
        SolUst,
        SolAlt
    }

    public enum FrezeSistemi
    {
        Pnomatik,
        TestereMilinde
    }

    public class TasBilgisi
    {
        public double En { get; set; }
        public double Boy { get; set; }
        public double OfsetX { get; set; } = 0;  // Plaka yerleştirme X ofseti (mm)
        public double OfsetY { get; set; } = 0;  // Plaka yerleştirme Y ofseti (mm)
        public double DondurmeAcisi { get; set; } = 0;      // Döndürme açısı (-360 ↔ +360 derece)
        public double DondurmeMerkeziX { get; set; } = 0;   // Döndürme merkezi X (mm)
        public double DondurmeMerkeziY { get; set; } = 0;   // Döndürme merkezi Y (mm)
        public double GercekKalinlik { get; set; }
        public double GuvenlikMesafesi { get; set; }
        public double TesterePayi { get; set; }
        public double TablaReferansMesafesi { get; set; }
        public double DalmaMiktari { get; set; }
        public double CitaGenisligi { get; set; }

        public List<EvyeBilgisi> Evyeler { get; set; } = new List<EvyeBilgisi>();
    }

    public class EvyeBilgisi
    {
        public EvyeTipi Tip { get; set; }
        public double BaslangicX { get; set; }
        public double BaslangicY { get; set; }
        public double En { get; set; }
        public double Boy { get; set; }
        public double KoseRadiusu { get; set; }
        public double FrezeCapi { get; set; }
        public double CokertmeGenisligi { get; set; }
        public double CokertmeDerinligi { get; set; }

        // Batarya tapası konumlandırma
        public int BagliEvyeIndex { get; set; } = -1;         // -1 = bağımsız, 0+ = bağlı evye indeksi
        public BataryaXKonum BataryaXModu { get; set; } = BataryaXKonum.EvyeMerkezi;
        public double BataryaEvyedenX { get; set; } = 0;      // X ofset (Soldan/Sağdan modunda)
        public double BataryaEvyedenY { get; set; } = 50;     // Evyenin arka kenarından mesafe

        // Bağımsız batarya tapası doğrudan taş koordinatları
        public double BagimsizX { get; set; } = 0;            // Taş kenarından X (mm)
        public double BagimsizY { get; set; } = 0;            // Taş kenarından Y (mm)

        // Dairesel evye parametreleri
        public DaireselKesimYontemi DaireKesimYontemi { get; set; } = DaireselKesimYontemi.Freze;
        public int DaireAdimSayisi { get; set; } = 5;         // Testere ile step sayısı
    }

    public class MakineAyarlari
    {
        public double TestereCapi { get; set; }
        public double KalibrasyonTestereCapi { get; set; } = 345.0;
        public double IlerlemeHizi { get; set; }
        public double DalmaHizi { get; set; }
        public double DevirHizi { get; set; }
        public double PivotMesafesi { get; set; }
        /// <summary>
        /// Motor şaftı ile dönme ekseni (pivot) arasındaki yatay ofset (mm).
        /// Pivot kalibrasyonunda Z ve X ölçümlerinden otomatik hesaplanır.
        /// Bu değer 0 olmadığında X kinematik formülü düzeltilir.
        /// </summary>
        public double YatayMotorOfseti { get; set; } = 0;

        public double KesimAcisi { get; set; } = 45.0;
         
        public double ManuelYatikZ { get; set; } = 0; // Sahada elle girilen Z
        public double GirisOfseti { get; set; } = 50.0; // Taşa girmeden önceki güvenli mesafe
        public double CikisOfseti { get; set; } = 20.0; // Taştan çıktıktan sonraki mesafe
        // ---------------------------------------

        public bool MotorluAciEkseni { get; set; } = false;
        public PnomatikAyarlari Pnomatik { get; set; } = new PnomatikAyarlari();

        public double GuvenlikMesafesi { get; set; } = 50.0;
        public double DuzKesimGuvenlikMesafesi { get; set; } = 20.0;

        public double EvyeIcOfset { get; set; } = 0;
        public bool FrezeModuAktif { get; set; } = true;
        public double TezgahCitaBoslugu { get; set; } = 3.0;
        public double YatayKesimYaklasmaMesafesi { get; set; } = 10.0;

        // Daire kesim hız azaltma oranı (%, 0-100 arası)
        // Daire kesimde ilerleme ve dalma hızı bu oranda düşürülür
        public double DaireKesimHizAzaltmaOrani { get; set; } = 30.0;  // %30 azaltma varsayılan
        public double DalmaMiktari { get; set; } = 2.0;
        /// <summary>
        /// 45° yatık kesimde tahtaya dalma miktarı (mm).
        /// Düz kesim dalmasından bağımsız, yatık bıçağın pürüzsüz kesim için tahtaya girmesi gereken miktar.
        /// </summary>
        public double YatikDalmaMiktari { get; set; } = 3.0;

        public Toleranslar Kalibrasyon { get; set; } = new Toleranslar();
        public FrezeAyarlari Freze { get; set; } = new FrezeAyarlari();
        public MotorMerkezOfseti MotorMerkez { get; set; } = new MotorMerkezOfseti();

        /// <summary>Seçili dil kodu: tr, en, sq, mk</summary>
        public string Dil { get; set; } = "tr";

        /// <summary>
        /// Koordinat sistemi referans noktası.
        /// SolUst = mevcut davranış, SolAlt = yeni (X+Y+ 1. çeyrek)
        /// </summary>
        public ReferansNoktasi ReferansNoktasi { get; set; } = ReferansNoktasi.SolUst;

        /// <summary>Ayarlardan seçilen kamera cihazının moniker string'i</summary>
        public string SecilenKameraAdi { get; set; } = "";

        /// <summary>Kamera modülü aktif mi? Ctrl+Shift+K ile toggle edilir.</summary>
        public bool KameraModuAktif { get; set; } = false;

        /// <summary>Tabla genişliği (mm)</summary>
        public double TablaEn { get; set; } = 3200;

        /// <summary>Tabla uzunluğu (mm)</summary>
        public double TablaBoy { get; set; } = 2100;
    }

    public class PnomatikAyarlari
    {
        public double BeklemeSuresi { get; set; } = 2.0;
        public string Kod_Yatir_Tetik { get; set; } = "M61";
        public string Kod_Yatir_Islem { get; set; } = "M60";
        public string Kod_Kaldir_Tetik { get; set; } = "M62";
        public string Kod_Kaldir_Islem { get; set; } = "M63";
    }

    public class FrezeAyarlari
    {
        public FrezeSistemi SistemTipi { get; set; } = FrezeSistemi.TestereMilinde;
        public string AktifEtmeKodu { get; set; } = "M50";
        public string PasifEtmeKodu { get; set; } = "M51";
        public double X_Ofseti { get; set; }
        public double Y_Ofseti { get; set; }
        public double Z_Ofseti { get; set; }
        public double Cap { get; set; }
        public double UzatmaMesafesi { get; set; } = 10.0;
        public double SpindleDurmaSuresi { get; set; } = 5.0;
        public double IlerlemeHizi { get; set; } = 1000.0;
        public double DalmaHizi { get; set; } = 300.0;
        public double DevirHizi { get; set; } = 8000.0;
        public double GuvenlikMesafesi { get; set; } = 50.0;
    }

    /// <summary>
    /// Motor merkez kompanzasyonu: Kafa döndüğünde motorun tam merkeze oturmamasından
    /// kaynaklanan kayıklığı düzeltmek için kullanılır.
    /// </summary>
    public class MotorMerkezOfseti
    {
        /// <summary>
        /// C ekseni +180° döndüğündeki Y-ekseni kayıklık kompanzasyonu (mm).
        /// + değer = yukarı öteleme (Y+), - değer = aşağı öteleme (Y-)
        /// </summary>
        public double Ofset_180 { get; set; } = 0;

        /// <summary>
        /// C ekseni +90° döndüğündeki X-ekseni kayıklık kompanzasyonu (mm).
        /// + değer = sağa öteleme (X+), - değer = sola öteleme (X-)
        /// </summary>
        public double Ofset_90 { get; set; } = 0;
    }

    public class Toleranslar
    {
        public double On_Z_Farki { get; set; } = 0;
        public double On_Kaciklik_Farki { get; set; } = 0;
        public double On_Acili_C_Tolerans { get; set; } = 0;
        public double On_Duz_C_Tolerans { get; set; } = 0;
        public double Sag_Z_Farki { get; set; } = 0;
        public double Sag_Kaciklik_Farki { get; set; } = 0;
        public double Sag_Acili_C_Tolerans { get; set; } = 0;
        public double Sag_Duz_C_Tolerans { get; set; } = 0;
        public double Arka_Z_Farki { get; set; } = 0;
        public double Arka_Kaciklik_Farki { get; set; } = 0;
        public double Arka_Acili_C_Tolerans { get; set; } = 0;
        public double Arka_Duz_C_Tolerans { get; set; } = 0;
        public double Sol_Z_Farki { get; set; } = 0;
        public double Sol_Kaciklik_Farki { get; set; } = 0;
        public double Sol_Acili_C_Tolerans { get; set; } = 0;
        public double Sol_Duz_C_Tolerans { get; set; } = 0;
    }

    public class KesimPlani
    {
        public bool Kenar1_45Derece { get; set; }
        public bool Kenar2_45Derece { get; set; }
        public bool Kenar3_45Derece { get; set; }
        public bool Kenar4_45Derece { get; set; }
        public bool Kenar1_Cita { get; set; }
        public bool Kenar2_Cita { get; set; }
        public bool Kenar3_Cita { get; set; }
        public bool Kenar4_Cita { get; set; }

        public bool Sol_Kesilecek { get; set; } = true;
        public int Sol_Sira { get; set; } = 1;

        public bool On_Kesilecek { get; set; } = true;
        public int On_Sira { get; set; } = 2;

        public bool Sag_Kesilecek { get; set; } = true;
        public int Sag_Sira { get; set; } = 3;

        public bool Arka_Kesilecek { get; set; } = true;
        public int Arka_Sira { get; set; } = 4;

        public bool Evye_Kesilecek { get; set; } = true;
        public int Evye_Sira { get; set; } = 5;

        // ═══════════════════════════════════════
        // KENAR BÖLME: Bir kenarın bir kısmını düz, diğerini açılı kes
        // BolmeNoktasi = 0: Bölme yok (tamamı tek tip, mevcut davranış)
        // BolmeNoktasi > 0: Kenarın başından itibaren mm cinsinden bölme noktası
        // IlkBolumAcili = true: 0→BölmeNoktası açılı, sonrası düz
        // IlkBolumAcili = false: 0→BölmeNoktası düz, sonrası açılı
        // ═══════════════════════════════════════
        public double Sol_BolmeNoktasi { get; set; } = 0;
        public bool Sol_IlkBolumAcili { get; set; } = true;
        public bool Sol_AciliIptal { get; set; } = false;
        public bool Sol_DuzIptal { get; set; } = false;

        public double On_BolmeNoktasi { get; set; } = 0;
        public bool On_IlkBolumAcili { get; set; } = true;
        public bool On_AciliIptal { get; set; } = false;
        public bool On_DuzIptal { get; set; } = false;

        public double Sag_BolmeNoktasi { get; set; } = 0;
        public bool Sag_IlkBolumAcili { get; set; } = true;
        public bool Sag_AciliIptal { get; set; } = false;
        public bool Sag_DuzIptal { get; set; } = false;

        public double Arka_BolmeNoktasi { get; set; } = 0;
        public bool Arka_IlkBolumAcili { get; set; } = true;
        public bool Arka_AciliIptal { get; set; } = false;
        public bool Arka_DuzIptal { get; set; } = false;
    }

    /// <summary>
    /// Tek bir tezgah parçasının tüm bilgilerini tutan konteyner
    /// </summary>
    public class TezgahKesimGrubu
    {
        public string Ad { get; set; } = "Tezgah 1";
        public int GlobalSira { get; set; } = 1;
        public TasBilgisi Tas { get; set; } = new TasBilgisi();
        public KesimPlani Plan { get; set; } = new KesimPlani();

        // Yerleştirme durumu
        public bool Yerlestirildi { get; set; } = false;
        public bool SiraSecildi { get; set; } = false;
    }

    /// <summary>
    /// Çoklu kesim listesinin tamamı
    /// </summary>
    public class CokluKesimListesi
    {
        public List<TezgahKesimGrubu> Gruplar { get; set; } = new List<TezgahKesimGrubu>();
    }
}