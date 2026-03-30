using System;
using System.Text;
using System.IO;
using System.Globalization; // Nokta/Virgül ayrımı için kritik

namespace EVYELI4TARAFADA
{
    public class GCodeUretici
    {
        private StringBuilder _kodlar; // Tüm satırları hafızada tutan yapı
        private double _globalOfsetX = 0; // Plaka yerleştirme X ofseti (mm)
        private double _globalOfsetY = 0; // Plaka yerleştirme Y ofseti (mm)

        public GCodeUretici()
        {
            _kodlar = new StringBuilder();
        }

        /// <summary>
        /// Plaka yerleştirme ofseti ayarlar. Tüm G0/G1 X ve Y koordinatlarına uygulanır.
        /// +X = sağa, -X = sola, +Y = arkaya, -Y = öne öteleme.
        /// </summary>
        public void OfsetAyarla(double xOfset, double yOfset)
        {
            _globalOfsetX = xOfset;
            _globalOfsetY = yOfset;
        }

        // Programın başına standart güvenlik ve başlangıç kodlarını ekler
        public void BaslangicKodlari(double devir, double ilerlemeHizi,double enTepe)
        {
            _kodlar.Clear();
            _kodlar.AppendLine("%"); // Dosya başı (bazı makineler ister)
            _kodlar.AppendLine("G90"); // Mutlak koordinat sistemi (Absolute)
            _kodlar.AppendLine("M3 S" + DegerFormatla(devir)); // Spindle Başlat
            _kodlar.AppendLine("F" + DegerFormatla(ilerlemeHizi)); // Hız ata
            _kodlar.AppendLine("G0 Z"+ DegerFormatla(enTepe));
        }

        // Hızlı Hareket (Boşta gezinme) - G0
        // Nullable (double?) kullanıyoruz, böylece sadece X'i veya sadece Z'yi hareket ettirebiliriz.
        public void HizliGit(double? x = null, double? y = null, double? z = null, double? c = null, double? a = null)
        {
            StringBuilder satir = new StringBuilder("G0");

            if (x.HasValue) satir.Append(" X" + DegerFormatla(x.Value + _globalOfsetX));
            if (y.HasValue) satir.Append(" Y" + DegerFormatla(y.Value + _globalOfsetY));
            if (z.HasValue) satir.Append(" Z" + DegerFormatla(z.Value));
            if (c.HasValue) satir.Append(" C" + DegerFormatla(c.Value));
            if (a.HasValue) satir.Append(" A" + DegerFormatla(a.Value));

            _kodlar.AppendLine(satir.ToString());
        }

        // Kesim Hareketi - G1
        public void KesimYap(double? x = null, double? y = null, double? z = null, double? f = null)
        {
            StringBuilder satir = new StringBuilder("G1");

            if (x.HasValue) satir.Append(" X" + DegerFormatla(x.Value + _globalOfsetX));
            if (y.HasValue) satir.Append(" Y" + DegerFormatla(y.Value + _globalOfsetY));
            if (z.HasValue) satir.Append(" Z" + DegerFormatla(z.Value));
            if (f.HasValue) satir.Append(" F" + DegerFormatla(f.Value)); // Hız değişecekse ekle

            _kodlar.AppendLine(satir.ToString());
        }

        // Dairesel Kesim (G2: Saat Yönü, G3: Saat Tersi)
        // I ve J (Merkez ofseti) veya R (Yarıçap) kullanılabilir. R daha pratiktir.
        public void DaireYap(bool saatYonu, double xBitis, double yBitis, double yaricap)
        {
            string komut = saatYonu ? "G2" : "G3";
            _kodlar.AppendLine($"{komut} X{DegerFormatla(xBitis)} Y{DegerFormatla(yBitis)} R{DegerFormatla(yaricap)}");
        }
        public void KodEkle(string kod)
        {
            if (!string.IsNullOrWhiteSpace(kod))
                _kodlar.AppendLine(kod);
        }

        // Programı bitir
        public void Bitir()
        {
            _kodlar.AppendLine("G0X0Y0C0A0");
            _kodlar.AppendLine("M5");  // Motor durdur
            _kodlar.AppendLine("M30"); // Program sonu ve başa dön
        }

        // Oluşan kodları dosyaya kaydeder
        public void DosyayaKaydet(string dosyaYolu)
        {
            File.WriteAllText(dosyaYolu, _kodlar.ToString());
        }

        // Yardımcı Fonksiyon: Sayıları her zaman nokta (.) ile formatlar (Örn: 12.500)
        private string DegerFormatla(double deger)
        {
            // F3: Virgülden sonra 3 basamak (0.001mm hassasiyet)
            return deger.ToString("F3", CultureInfo.InvariantCulture);
        }
    }
}