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
        public static OfsetSonucu OfsetleriHesapla(MakineAyarlari ayar, double mevcutTasKalinligi)
        {
            OfsetSonucu sonuc = new OfsetSonucu();

            // Her iki eksen (X ve Z) için MEVCUT testere yarıçapını kullan.
            // Operatör her testere değişiminde Z sıfırlaması (40mm prosedürü) yapıyor.
            // Sıfırlama yeni testerenin ucunu referans alarak koordinat sistemini yeniden kurar.
            // Bu nedenle X ve Z için ayrı "kalibrasyon bıçağı" konsepti gereksizdir.
            double testereYaricap = ayar.TestereCapi / 2.0;
            double toplamKolUzunlugu = ayar.PivotMesafesi + testereYaricap;

            if (toplamKolUzunlugu <= 0) return sonuc;

            double aciDerece = ayar.KesimAcisi > 0 ? ayar.KesimAcisi : 45.0;
            double aciRadyan = aciDerece * (Math.PI / 180.0);
            double tanAci = Math.Tan(aciRadyan);

            // Teorik uç kaymaları (X ve Z için artık aynı L kullanılıyor)
            double tipXKaymasi = toplamKolUzunlugu * Math.Sin(aciRadyan);
            double tipZKaymasi = toplamKolUzunlugu * (1.0 - Math.Cos(aciRadyan));

            // Taş kalınlığı X kompanzasyonu (KalibrasyonTasKalinligi korunuyor)
            double kalibrasyonRef = ayar.KalibrasyonTasKalinligi > 0 ? ayar.KalibrasyonTasKalinligi : 0;
            double kalinlikFarki = mevcutTasKalinligi - kalibrasyonRef;
            double telafiX = kalinlikFarki * tanAci;

            sonuc.X_Kaymasi = tipXKaymasi - telafiX;
            sonuc.Z_Kaymasi = tipZKaymasi;

            return sonuc;
        }

        /// <summary>
        /// PİSAGOR TEOREMİ İLE İÇ OFSET HESABI
        /// Testere yuvarlak olduğu için, taşın altına indiğinde merkez noktası
        /// taşın üst yüzeyindeki kesim bitiş noktasından daha geride kalır.
        /// Bu fonksiyon o mesafeyi hesaplar.
        /// </summary>
        public static double EvyeIcOfsetHesapla(double testereCapi, double tasKalinligi, double dalmaMiktari)
        {
            double yaricap = testereCapi / 2.0;

            // Dikey eksende testere merkezinin taşın üst yüzeyine olan uzaklığı:
            // h = | Yarıçap - (Taş Kalınlığı + Dalma Miktarı) |
            double dikeyMesafe = Math.Abs(yaricap - (tasKalinligi + dalmaMiktari));

            // Güvenlik: Eğer dikey mesafe yarıçaptan büyükse kesmez (Taş çok kalın)
            if (dikeyMesafe >= yaricap) return yaricap;

            // Dik Üçgen Pisagor: Yatay Ofset = Karekök( R^2 - D^2 )
            double ofset = Math.Sqrt(Math.Pow(yaricap, 2) - Math.Pow(dikeyMesafe, 2));

            return ofset;
        }
    }
}