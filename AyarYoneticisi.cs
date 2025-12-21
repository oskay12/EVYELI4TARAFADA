using System;
using System.IO;
using Newtonsoft.Json;
using System.Windows.Forms;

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
                // Nesneyi JSON string'e çevir
                string json = JsonConvert.SerializeObject(ayarlar, Formatting.Indented);
                File.WriteAllText(dosyaYolu, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ayarlar kaydedilirken hata oluştu: " + ex.Message);
            }
        }

        // Diskten ayarları okur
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
                    return VarsayilanAyarlariGetir();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ayarlar yüklenirken hata oluştu: " + ex.Message);
                return VarsayilanAyarlariGetir();
            }
        }

        // Varsayılan Fabrika Ayarları
        private static MakineAyarlari VarsayilanAyarlariGetir()
        {
            return new MakineAyarlari
            {
                TestereCapi = 350,
                IlerlemeHizi = 2000,
                DalmaHizi = 500,
                DevirHizi = 2800,
                PivotMesafesi = 0,

                // Varsayılan olarak Pnömatik sistem ve M61-M60 sıralaması
                MotorluAciEkseni = false,
                Pnomatik = new PnomatikAyarlari
                {
                    BeklemeSuresi = 2.0,
                    Kod_Yatir_Tetik = "M61",
                    Kod_Yatir_Islem = "M60",
                    Kod_Kaldir_Tetik = "M62",
                    Kod_Kaldir_Islem = "M63"
                }
            };
        }
    }
}