using System;
using System.IO;
using Newtonsoft.Json; // NuGet'ten yüklediğimiz paket
using System.Windows.Forms; // MessageBox için

namespace EVYELI4TARAFADA
{
    public static class AyarYoneticisi
    {
        // Ayarların tutulacağı dosya adı
        private static string dosyaYolu = "makine_ayarlari.json";

        // Ayarları diske kaydeder
        public static void Kaydet(MakineAyarlari ayarlar)
        {
            try
            {
                // Nesneyi JSON string'e çevir (okunabilir olması için Formatting.Indented kullandık)
                string json = JsonConvert.SerializeObject(ayarlar, Formatting.Indented);
                File.WriteAllText(dosyaYolu, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ayarlar kaydedilirken hata oluştu: " + ex.Message);
            }
        }

        // Diskten ayarları okur, eğer dosya yoksa varsayılan ayar döner
        public static MakineAyarlari Yukle()
        {
            try
            {
                if (File.Exists(dosyaYolu))
                {
                    string json = File.ReadAllText(dosyaYolu);
                    return JsonConvert.DeserializeObject<MakineAyarlari>(json);
                }
                else
                {
                    // Dosya henüz yoksa (ilk çalıştırış), varsayılan boş bir ayar oluştur
                    return VarsayilanAyarlariGetir();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ayarlar yüklenirken hata oluştu: " + ex.Message);
                return VarsayilanAyarlariGetir();
            }
        }

        // Program ilk açıldığında veya dosya silindiyse standart değerler
        private static MakineAyarlari VarsayilanAyarlariGetir()
        {
            return new MakineAyarlari
            {
                TestereCapi = 350,
                IlerlemeHizi = 2000,
                DalmaHizi = 500,
                DevirHizi = 2800,
                PivotMesafesi = 0, // Bunu daha sonra ölçeceğiz
         
            };
        }
    }
}