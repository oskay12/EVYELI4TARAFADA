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

            double testereYaricap = ayar.TestereCapi / 2.0;
            double d_x = ayar.YatayMotorOfseti;
            double refCap = (ayar.KalibrasyonTestereCapi > 0) ? ayar.KalibrasyonTestereCapi : ayar.TestereCapi;
            double R_ref = refCap / 2.0;
            double L_X = ayar.PivotMesafesi + testereYaricap;
            double L_Z = ayar.PivotMesafesi + R_ref - (testereYaricap - R_ref);

            if (L_X <= 0) return sonuc;

            double aciDerece = ayar.KesimAcisi > 0 ? ayar.KesimAcisi : 45.0;
            double aciRadyan = aciDerece * (Math.PI / 180.0);
            double sinA = Math.Sin(aciRadyan);
            double cosA = Math.Cos(aciRadyan);
            double birEksiCos = 1.0 - cosA;
            double tanAci = Math.Tan(aciRadyan);

            double tipXKaymasi = -d_x * birEksiCos + L_X * sinA;
            double tipZKaymasi = d_x * sinA + L_Z * birEksiCos;

            double telafiX = (mevcutTasKalinligi + ayar.YatikDalmaMiktari) * tanAci;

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

        public static double EvyeIcOfset45Hesapla(double testereCapi, double tasKalinligi, double yatikDalmaMiktari, double kesimAcisiDerece)
        {
            double yaricap = testereCapi / 2.0;
            double aciDerece = kesimAcisiDerece > 0 ? kesimAcisiDerece : 45.0;
            double cosA = Math.Cos(aciDerece * (Math.PI / 180.0));
            if (cosA <= 0.01) cosA = Math.Cos(45.0 * (Math.PI / 180.0));
            double egikDerinlik = (tasKalinligi + yatikDalmaMiktari) / cosA;
            double dikeyMesafe = Math.Abs(yaricap - egikDerinlik);
            if (dikeyMesafe >= yaricap) return yaricap;
            return Math.Sqrt(Math.Pow(yaricap, 2) - Math.Pow(dikeyMesafe, 2));
        }
    }
}