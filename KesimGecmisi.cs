using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace EVYELI4TARAFADA
{
    /// <summary>
    /// Kesim parametrelerini saklayan veri modeli
    /// </summary>
    public class KesimKaydi
    {
        public DateTime Tarih { get; set; }
        public string DosyaAdi { get; set; }
        public double TasEn { get; set; }
        public double TasBoy { get; set; }
        public double TasKalinligi { get; set; }
        public double CitaGenisligi { get; set; }
        public double TesterePayi { get; set; }
        public double ZMesafesi { get; set; }
        
        // Kesim Plan (Hangi kenarlar 45 derece)
        public bool Sol45 { get; set; }
        public bool On45 { get; set; }
        public bool Sag45 { get; set; }
        public bool Arka45 { get; set; }
        
        // Çıta Bilgileri
        public bool SolCita { get; set; }
        public bool OnCita { get; set; }
        public bool SagCita { get; set; }
        public bool ArkaCita { get; set; }
        
        // Evye Bilgileri
        public List<EvyeBilgisi> Evyeler { get; set; } = new List<EvyeBilgisi>();

        // Dosyanın tam yolu
        public string TamYol { get; set; }

        /// <summary>
        /// Görüntülenecek dosya adı (ölçülerle birlikte)
        /// </summary>
        public string GoruntulenenAd => Path.GetFileNameWithoutExtension(DosyaAdi);
    }

    /// <summary>
    /// Kesim geçmişini yöneten statik sınıf
    /// Son 5 kesimi takip eder ve dosyalara kaydeder
    /// </summary>
    public static class KesimGecmisiYonetici
    {
        private const int MAX_KAYIT = 10;
        private static readonly string GecmisKlasoru;
        private static readonly string GecmisJsonDosyasi;
        private static List<KesimKaydi> _kayitlar;

        static KesimGecmisiYonetici()
        {
            // Uygulama klasörü altında "KesimGecmisi" klasörü oluştur
            string uygulamaKlasoru = AppDomain.CurrentDomain.BaseDirectory;
            GecmisKlasoru = Path.Combine(uygulamaKlasoru, "KesimGecmisi");
            GecmisJsonDosyasi = Path.Combine(GecmisKlasoru, "gecmis.json");

            // Klasörü oluştur
            if (!Directory.Exists(GecmisKlasoru))
            {
                Directory.CreateDirectory(GecmisKlasoru);
            }

            // Mevcut kayıtları yükle
            YukleKayitlar();
        }

        /// <summary>
        /// Tüm kesim kayıtlarını döndürür (tarih sırasına göre - en yeni ilk)
        /// </summary>
        public static List<KesimKaydi> TumKayitlar => _kayitlar.OrderByDescending(k => k.Tarih).ToList();

        /// <summary>
        /// Yeni bir kesim kaydı ekler ve G-Code dosyasını geçmiş klasörüne kopyalar
        /// </summary>
        public static void KesimKaydet(TasBilgisi tas, KesimPlani plan, string kaynakDosyaYolu)
        {
            DateTime simdi = DateTime.Now;
            
            // Dosya adını ölçülerle birlikte oluştur
            // Format: En_Boy_Kalinlik_Tarih.txt
            string dosyaAdi = $"{tas.En:F0}x{tas.Boy:F0}_K{tas.GercekKalinlik:F0}_{simdi:yyyyMMdd_HHmmss}.txt";
            string hedefYol = Path.Combine(GecmisKlasoru, dosyaAdi);

            // Kaynak dosyayı kopyala
            if (File.Exists(kaynakDosyaYolu))
            {
                File.Copy(kaynakDosyaYolu, hedefYol, overwrite: true);
            }

            // Yeni kayıt oluştur
            var yeniKayit = new KesimKaydi
            {
                Tarih = simdi,
                DosyaAdi = dosyaAdi,
                TasEn = tas.En,
                TasBoy = tas.Boy,
                TasKalinligi = tas.GercekKalinlik,
                CitaGenisligi = tas.CitaGenisligi,
                TesterePayi = tas.TesterePayi,
                ZMesafesi = tas.TablaReferansMesafesi,
                Sol45 = plan.Kenar1_45Derece,
                On45 = plan.Kenar2_45Derece,
                Sag45 = plan.Kenar3_45Derece,
                Arka45 = plan.Kenar4_45Derece,
                SolCita = plan.Kenar1_Cita,
                OnCita = plan.Kenar2_Cita,
                SagCita = plan.Kenar3_Cita,
                ArkaCita = plan.Kenar4_Cita,
                
                // Evyeleri kopyala
                Evyeler = tas.Evyeler != null ? new List<EvyeBilgisi>(tas.Evyeler) : new List<EvyeBilgisi>(),
                
                TamYol = hedefYol
            };

            // Listeye ekle
            _kayitlar.Add(yeniKayit);

            // 5'ten fazlaysa en eskilerini sil
            while (_kayitlar.Count > MAX_KAYIT)
            {
                var enEski = _kayitlar.OrderBy(k => k.Tarih).First();
                
                // Dosyayı sil
                if (File.Exists(enEski.TamYol))
                {
                    try { File.Delete(enEski.TamYol); }
                    catch { /* Silme hatası sessizce geç */ }
                }

                _kayitlar.Remove(enEski);
            }

            // JSON dosyasını güncelle
            KayitlariKaydet();
        }

        /// <summary>
        /// Belirtilen kaydı yükler ve parametreleri döndürür
        /// </summary>
        public static KesimKaydi KayitGetir(string dosyaAdi)
        {
            return _kayitlar.FirstOrDefault(k => k.DosyaAdi == dosyaAdi);
        }

        /// <summary>
        /// JSON dosyasından kayıtları yükler
        /// </summary>
        private static void YukleKayitlar()
        {
            _kayitlar = new List<KesimKaydi>();

            if (File.Exists(GecmisJsonDosyasi))
            {
                try
                {
                    string json = File.ReadAllText(GecmisJsonDosyasi);
                    _kayitlar = JsonSerializer.Deserialize<List<KesimKaydi>>(json) ?? new List<KesimKaydi>();

                    // Var olmayan dosyaları listeden çıkar
                    _kayitlar = _kayitlar.Where(k => File.Exists(k.TamYol)).ToList();
                }
                catch
                {
                    _kayitlar = new List<KesimKaydi>();
                }
            }
        }

        /// <summary>
        /// Kayıtları JSON dosyasına yazar
        /// </summary>
        private static void KayitlariKaydet()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_kayitlar, options);
                File.WriteAllText(GecmisJsonDosyasi, json);
            }
            catch
            {
                // Kayıt hatası sessizce geç
            }
        }
    }
}
