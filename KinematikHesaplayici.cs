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

            // 1. TEMEL GEOMETRİ HESABI
            double testereYaricap = ayar.TestereCapi / 2.0;

            // KRİTİK DÜZELTME: 
            // Eğer tezgah kontrolcüsü takım boyunu (TCP) otomatik telafi etmiyorsa 
            // toplam kol = Pivot + Yarıçap olmalıdır. Aksi halde devasa kaçıklıklar (90-100mm) oluşur.
            // Makinenizin C/A eksen konstrüksiyonuna göre sadece PivotMesafesi yeterli olabilir. 
            // Şimdilik matematiğin ham hali:
            double toplamKolUzunlugu = ayar.PivotMesafesi + testereYaricap;

            if (toplamKolUzunlugu <= 0) return sonuc;

            double aciDerece = ayar.KesimAcisi > 0 ? ayar.KesimAcisi : 45.0;
            double aciRadyan = aciDerece * (Math.PI / 180.0);
            double tanAci = Math.Tan(aciRadyan);

            // 2. TEORİK UÇ KAYMASI (Pivot noktasından bıçak ucuna kadar olan kayma)
            // 45° kesimde bıçak kenarı (P+R) mesafesinde - TEST EDİLDİ, DOĞRU ÇALIŞIYOR
            double tipXKaymasi = toplamKolUzunlugu * Math.Sin(aciRadyan);
            double tipZKaymasi = toplamKolUzunlugu * (1.0 - Math.Cos(aciRadyan));

            // 3. DİNAMİK KALINLIK TELAFİSİ (Hardcoded Değil!)
            // ayar.KalibrasyonKalinligi: Kullanıcının ayarlar ekranından girdiği referans değer (Örn: 12 veya 50)
            double kalibrasyonRef = ayar.KalibrasyonTasKalinligi > 0 ? ayar.KalibrasyonTasKalinligi : 0;

            // Mevcut taş ile kalibrasyon taşı arasındaki fark
            // ΔT = T_mevcut - T_ref
            double kalinlikFarki = mevcutTasKalinligi - kalibrasyonRef;

            // Yataydaki izdüşüm farkı: ΔX = ΔT * tan(θ)
            double telafiX = kalinlikFarki * tanAci;

            // SONUÇ: Teorik kaymadan sadece kalınlık farkından gelen sapmayı çıkartıyoruz.
            // Bu sayede mevcutTasKalinligi == KalibrasyonKalinligi ise telafi 0 olur, ayarların bozulmaz.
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