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
        // d_x (YatayMotorOfseti) dahil: Motor şaftı pivot ekseninden yatay uzaklıktaysa
        // X ve Z kaymaları basit L*sin/L*(1-cos) yerine tam rotasyon formülleriyle hesaplanır.
        public static OfsetSonucu OfsetleriHesapla(MakineAyarlari ayar, double mevcutTasKalinligi)
        {
            OfsetSonucu sonuc = new OfsetSonucu();

            // Her iki eksen (X ve Z) için MEVCUT testere yarıçapını kullan.
            // Operatör her testere değişiminde Z sıfırlaması (40mm prosedürü) yapıyor.
            // Sıfırlama yeni testerenin ucunu referans alarak koordinat sistemini yeniden kurar.
            double testereYaricap = ayar.TestereCapi / 2.0;
            double d_x = ayar.YatayMotorOfseti; // Yatay motor ofseti (pivot ekseninden yatay uzaklık)
            double L_dikey = ayar.PivotMesafesi + testereYaricap; // Dikey kol uzunluğu (gerçek pivot + R)

            if (L_dikey <= 0) return sonuc;

            double aciDerece = ayar.KesimAcisi > 0 ? ayar.KesimAcisi : 45.0;
            double aciRadyan = aciDerece * (Math.PI / 180.0);
            double sinA = Math.Sin(aciRadyan);
            double cosA = Math.Cos(aciRadyan);
            double birEksiCos = 1.0 - cosA;
            double tanAci = Math.Tan(aciRadyan);

            // Tam kinematik formüller (yatay motor ofseti dahil)
            // d_x=0 olduğunda eski formüllerle birebir aynı sonucu verir.
            double tipXKaymasi = -d_x * birEksiCos + L_dikey * sinA;
            double tipZKaymasi = d_x * sinA + L_dikey * birEksiCos;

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