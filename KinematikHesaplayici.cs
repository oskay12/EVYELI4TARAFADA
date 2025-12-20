using System;

namespace EVYELI4TARAFADA
{
    // Ofset sonuçlarını taşıyan paket
    public struct OfsetSonucu
    {
        public double X_Kaymasi;
        public double Z_Kaymasi;
    }

    public static class KinematikHesaplayici
    {
        // Makine 45 (veya başka açıya) yattığında oluşan fiziksel kaçıklığı hesaplar
        public static OfsetSonucu OfsetleriHesapla(MakineAyarlari ayar)
        {
            OfsetSonucu sonuc = new OfsetSonucu();

            // Pivot: Motorun döndüğü mil ile testere göbeği arasındaki mesafe
            // Yarıçap: Testerenin yarıçapı
            // Toplam Kol: Dönme merkezinden en uca (elmasa) olan mesafe
            double testereYaricap = ayar.TestereCapi / 2.0;
            double toplamKolUzunlugu = ayar.PivotMesafesi + testereYaricap;

            if (toplamKolUzunlugu <= 0) return sonuc;

            // Dinamik Açı Hesabı (Kullanıcı 47 girdiyse ona göre hesaplar)
            double aciDerece = ayar.KesimAcisi > 0 ? ayar.KesimAcisi : 45.0;
            double aciRadyan = aciDerece * (Math.PI / 180.0);

            // X Kaçıklığı (Sinüs bileşeni)
            sonuc.X_Kaymasi = toplamKolUzunlugu * Math.Sin(aciRadyan);

            // Z Kaybı (1 - Cosinus bileşeni)
            // Uç ne kadar havaya kalkıyor?
            sonuc.Z_Kaymasi = toplamKolUzunlugu * (1.0 - Math.Cos(aciRadyan));

            return sonuc;
        }

        /// <summary>
        /// PİSAGOR TEOREMİ İLE İÇ OFSET HESABI
        /// Testere yuvarlak olduğu için, taşın altına indiğinde merkez noktası
        /// taşın üst yüzeyindeki kesim bitiş noktasından daha geride kalır.
        /// Bu fonksiyon o mesafeyi hesaplar.
        /// </summary>
        public static double EvyeIcOfsetHesapla(double testereCapi, double tasKalinligi)
        {
            double yaricap = testereCapi / 2.0;

            // Güvenlik: Taş testereden kalınsa hesaplanamaz (Yarıçap kadar ofset ver)
            if (tasKalinligi >= yaricap) return yaricap;

            // Dik Üçgen Kuruyoruz:
            // Hipotenüs = Yarıçap (R)
            // Dik Kenar 1 (Dikey) = Yarıçap - Taş Kalınlığı (R - T)
            // Dik Kenar 2 (Yatay - Aradığımız Ofset) = X

            // X = Karekök( R^2 - (R-T)^2 )

            double dikeyMesafe = yaricap - tasKalinligi;
            double ofset = Math.Sqrt(Math.Pow(yaricap, 2) - Math.Pow(dikeyMesafe, 2));

            return ofset;
        }
    }
}