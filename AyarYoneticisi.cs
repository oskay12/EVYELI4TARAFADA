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

        // Varsayılan dosya yoluna kaydeder
        public static void Kaydet(MakineAyarlari ayarlar)
        {
            Kaydet(ayarlar, dosyaYolu);
        }

        // Belirtilen dosya yoluna kaydeder (Export için)
        public static void Kaydet(MakineAyarlari ayarlar, string hedefYol)
        {
            try
            {
                string json = JsonConvert.SerializeObject(ayarlar, Formatting.Indented);
                File.WriteAllText(hedefYol, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ayarlar kaydedilirken hata oluştu: " + ex.Message);
            }
        }

        // Varsayılan dosyadan ayarları okur
        public static MakineAyarlari Yukle()
        {
            return Yukle(dosyaYolu);
        }

        // Belirtilen dosyadan ayarları okur (Import için)
        public static MakineAyarlari Yukle(string kaynakYol)
        {
            try
            {
                if (File.Exists(kaynakYol))
                {
                    string json = File.ReadAllText(kaynakYol);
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