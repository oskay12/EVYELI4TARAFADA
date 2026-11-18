using System;
using System.Text;
using System.IO;
using System.Globalization; // Nokta/Virgül ayrımı için kritik

namespace EVYELI4TARAFADA
{
    public class GCodeUretici
    {
        private StringBuilder _kodlar; // Tüm satırları hafızada tutan yapı

        // --- PLAKA YERLEŞTİRME: ÖTELEME ---
        private double _globalOfsetX = 0;
        private double _globalOfsetY = 0;

        // --- PLAKA YERLEŞTİRME: DÖNDÜRME ---
        private double _dondurmeAcisi = 0;          // Derece (-360 ↔ +360)
        private double _dondurmeMerkeziX = 0;       // mm (makine koord.)
        private double _dondurmeMerkeziY = 0;       // mm (makine koord.)
        private double _cosTheta = 1, _sinTheta = 0; // Önceden hesaplanmış sin/cos

        // --- POZİSYON TAKİBİ (Döndürmede tek eksenli hareketi çözmek için) ---
        private double _sonX = 0, _sonY = 0; // Son bilinen X,Y (dönüşüm ÖNCESİ koordinatlar)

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

        /// <summary>
        /// Plaka döndürme parametrelerini ayarlar. Tüm G0/G1 X,Y ve C koordinatlarına uygulanır.
        /// Negatif açı (-) = saat yönü (CW), Pozitif açı (+) = saat tersi (CCW).
        /// Aralık: -360 ↔ +360 derece.
        /// </summary>
        public void DondurmeAyarla(double aciDerece, double merkezX, double merkezY)
        {
            _dondurmeAcisi = aciDerece;
            _dondurmeMerkeziX = merkezX;
            _dondurmeMerkeziY = merkezY;
            double rad = aciDerece * (Math.PI / 180.0);
            _cosTheta = Math.Cos(rad);
            _sinTheta = Math.Sin(rad);
        }

        // --- MOTOR MERKEZ KOMPANZASYONU ---
        private double _motorOfsetX = 0;
        private double _motorOfsetY = 0;

        /// <summary>
        /// Motor merkez kayıklığı için ek ofset ayarlar.
        /// C ekseni döndüğünde motorun tam merkeze oturmamasından kaynaklanan farkı düzeltir.
        /// Slab placement ofsetinden bağımsız çalışır.
        /// </summary>
        public void MotorMerkezOfsetiAyarla(double xOfset, double yOfset)
        {
            _motorOfsetX = xOfset;
            _motorOfsetY = yOfset;
        }

        /// <summary>
        /// Koordinat dönüşüm zinciri: 1. Döndürme (merkez etrafında) → 2. Öteleme → 3. Motor Merkez Kompanzasyonu
        /// </summary>
        private void DonusumUygula(ref double x, ref double y)
        {
            // 1. DÖNDÜRME (merkez etrafında)
            if (_dondurmeAcisi != 0)
            {
                double dx = x - _dondurmeMerkeziX;
                double dy = y - _dondurmeMerkeziY;
                x = _cosTheta * dx - _sinTheta * dy + _dondurmeMerkeziX;
                y = _sinTheta * dx + _cosTheta * dy + _dondurmeMerkeziY;
            }

            // 2. ÖTELEME (plaka yerleştirme)
            x += _globalOfsetX;
            y += _globalOfsetY;

            // 3. MOTOR MERKEZ KOMPANZASYONU
            x += _motorOfsetX;
            y += _motorOfsetY;
        }

        public void BaslangicKodlari(double devir, double ilerlemeHizi, double enTepe)
        {
            _kodlar.Clear();
            _sonX = 0; _sonY = 0;
            _kodlar.AppendLine("G21");
            _kodlar.AppendLine("G90");
            _kodlar.AppendLine("M3 S" + DegerFormatla(devir));
            _kodlar.AppendLine("F" + DegerFormatla(ilerlemeHizi));
            _kodlar.AppendLine("G0 Z" + DegerFormatla(enTepe));
        }

        // Hızlı Hareket (Boşta gezinme) - G0
        public void HizliGit(double? x = null, double? y = null, double? z = null, double? c = null, double? a = null)
        {
            StringBuilder satir = new StringBuilder("G0");

            // X,Y dönüşümü (döndürme + öteleme)
            XYDonusumluYaz(satir, x, y);

            if (z.HasValue) satir.Append(" Z" + DegerFormatla(z.Value));

            // C ekseni: döndürme açısı eklenir
            if (c.HasValue) satir.Append(" C" + DegerFormatla(c.Value + _dondurmeAcisi));

            if (a.HasValue) satir.Append(" A" + DegerFormatla(a.Value));

            _kodlar.AppendLine(satir.ToString());
        }

        // Kesim Hareketi - G1
        public void KesimYap(double? x = null, double? y = null, double? z = null, double? f = null, double? c = null)
        {
            StringBuilder satir = new StringBuilder("G1");

            // X,Y dönüşümü (döndürme + öteleme)
            XYDonusumluYaz(satir, x, y);

            if (z.HasValue) satir.Append(" Z" + DegerFormatla(z.Value));

            // C ekseni: döndürme açısı eklenir (dairesel kesimler için)
            if (c.HasValue) satir.Append(" C" + DegerFormatla(c.Value + _dondurmeAcisi));

            if (f.HasValue) satir.Append(" F" + DegerFormatla(f.Value));

            _kodlar.AppendLine(satir.ToString());
        }

        /// <summary>
        /// X,Y koordinatlarını dönüştürüp satıra yazar.
        /// Döndürme aktifse: tek eksenli hareket bile çift eksenli yazılır (son pozisyon kullanılır).
        /// Döndürme yoksa: standart davranış (sadece verilen eksen yazılır).
        /// </summary>
        private void XYDonusumluYaz(StringBuilder satir, double? x, double? y)
        {
            bool dondurmeAktif = (_dondurmeAcisi != 0);

            if (!x.HasValue && !y.HasValue)
                return; // İkisi de yoksa hiçbir şey yapma

            // Dönüşüm için koordinatları hazırla
            double nx = x.HasValue ? x.Value : _sonX;
            double ny = y.HasValue ? y.Value : _sonY;

            // Pozisyon takibini güncelle (dönüşüm ÖNCESİ değerler)
            if (x.HasValue) _sonX = x.Value;
            if (y.HasValue) _sonY = y.Value;

            // Dönüşüm uygula (döndürme + öteleme)
            DonusumUygula(ref nx, ref ny);

            if (dondurmeAktif)
            {
                // Döndürme aktif: her zaman X ve Y birlikte yazılır
                satir.Append(" X" + DegerFormatla(nx));
                satir.Append(" Y" + DegerFormatla(ny));
            }
            else
            {
                // Döndürme yok: sadece verilen eksenleri yaz (eski davranış)
                if (x.HasValue) satir.Append(" X" + DegerFormatla(nx));
                if (y.HasValue) satir.Append(" Y" + DegerFormatla(ny));
            }
        }

        // Dairesel Kesim (G2: Saat Yönü, G3: Saat Tersi)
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

        public void Bitir()
        {
            _kodlar.AppendLine("G0 X0 Y0 C0 A0");
            _kodlar.AppendLine("M5");
            _kodlar.AppendLine("M30");
        }

        public void DosyayaKaydet(string dosyaYolu)
        {
            string icerik = AsciiTemizle(_kodlar.ToString());
            string txtYolu = Path.ChangeExtension(dosyaYolu, ".txt");
            string ncYolu = Path.ChangeExtension(dosyaYolu, ".nc");
            File.WriteAllText(txtYolu, icerik, Encoding.ASCII);
            File.WriteAllText(ncYolu, icerik, Encoding.ASCII);
        }

        private static string AsciiTemizle(string metin)
        {
            if (string.IsNullOrEmpty(metin)) return string.Empty;

            StringBuilder sb = new StringBuilder(metin.Length);
            foreach (char c in metin)
            {
                switch (c)
                {
                    case 'Ç': sb.Append('C'); break;
                    case 'ç': sb.Append('c'); break;
                    case 'Ğ': sb.Append('G'); break;
                    case 'ğ': sb.Append('g'); break;
                    case 'İ': sb.Append('I'); break;
                    case 'ı': sb.Append('i'); break;
                    case 'Ö': sb.Append('O'); break;
                    case 'ö': sb.Append('o'); break;
                    case 'Ş': sb.Append('S'); break;
                    case 'ş': sb.Append('s'); break;
                    case 'Ü': sb.Append('U'); break;
                    case 'ü': sb.Append('u'); break;
                    default:
                        if (c <= 127)
                            sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }

        // Yardımcı Fonksiyon: Sayıları her zaman nokta (.) ile formatlar (Örn: 12.500)
        private string DegerFormatla(double deger)
        {
            // F3: Virgülden sonra 3 basamak (0.001mm hassasiyet)
            return deger.ToString("F3", CultureInfo.InvariantCulture);
        }
    }
}