# Radiuslu Evye Kesim Sistemi - Tam Teknik Dokümantasyon

> **Amaç:** Bu doküman, mevcut projede "Radiuslu Evye Kesimi"nin nasıl çalıştığını, hangi veri modellerini kullandığını, G-Code üretim mantığını ve freze köşe patlatma algoritmasını başka bir projeye implement edebilecek detayda açıklar.

---

## 1. Genel Mimari Özeti

Sistem 4 katmanlı bir mimari kullanır:

```
┌──────────────────────────────────────────────────────┐
│  UI Katmanı (Form1, EvyeEkleForm, AyarlarForm)      │
├──────────────────────────────────────────────────────┤
│  Veri Modelleri (VeriModelleri.cs)                    │
│  EvyeBilgisi, MakineAyarlari, FrezeAyarlari          │
├──────────────────────────────────────────────────────┤
│  İş Mantığı (KesimMotoru.cs, KinematikHesaplayici.cs)│
│  EvyeKesimleriniYap(), ZigzagKesimYap(), Cokertme()  │
├──────────────────────────────────────────────────────┤
│  G-Code Üretici (GCodeUretici.cs)                    │
│  G0, G1, G2/G3 komut üretimi                         │
└──────────────────────────────────────────────────────┘
```

### Dosya → Sorumluluk Haritası

| Dosya | Sorumluluk |
|---|---|
| `VeriModelleri.cs` | `EvyeBilgisi`, `MakineAyarlari`, `FrezeAyarlari`, `EvyeTipi` enum |
| `KesimMotoru.cs` | Tüm evye kesim mantığı: düz kesimler, freze köşe patlatma, çökertme |
| `KinematikHesaplayici.cs` | 45° kinematik ofset hesabı, evye iç ofset (Pisagor) hesabı |
| `GCodeUretici.cs` | G0 (hızlı), G1 (kesim), G2/G3 (dairesel) komut üretimi |
| `AyarYoneticisi.cs` | Ayarların JSON dosyasına kayıt/okuma |
| `EvyeEkleForm.cs` | Evye parametrelerini kullanıcıdan alma UI formu |

---

## 2. Veri Modelleri (Birebir Kaynak Koddan)

### 2.1. `EvyeTipi` Enum

```csharp
public enum EvyeTipi
{
    Radiuslu,   // Köşeleri yuvarlatılmış evye (freze ile köşe patlatma yapılır)
    Kose45,     // 4 kenarı 45° açılı evye (testere yatırılarak kesilir)
    Duz         // Düz dikdörtgen evye (sadece düz testere kesimi)
}
```

> **KRİTİK:** Radiuslu evye seçilebilmesi için `MakineAyarlari.FrezeModuAktif == true` olmalıdır. Aksi halde EvyeEkleForm'da Radiuslu seçeneği listelenmez.

### 2.2. `EvyeBilgisi` Sınıfı

```csharp
public class EvyeBilgisi
{
    public EvyeTipi Tip { get; set; }          // Evye tipi (Radiuslu/Kose45/Duz)
    public double BaslangicX { get; set; }     // Evyenin sol kenarının X konumu (taş sol kenarından mesafe, mm)
    public double BaslangicY { get; set; }     // Evyenin arka kenarının Y konumu (taş arka kenarından mesafe, mm)
    public double En { get; set; }             // Evye genişliği (X yönünde, mm)
    public double Boy { get; set; }            // Evye uzunluğu (Y yönünde, mm)
    public double KoseRadiusu { get; set; }    // Köşe yuvarlatma yarıçapı (mm) - SADECE Radiuslu tipte kullanılır
    public double FrezeCapi { get; set; }      // Freze takım çapı (mm) - otomatik atanır
    public double CokertmeGenisligi { get; set; } // Çökertme (rebate) genişliği (mm) - opsiyonel
    public double CokertmeDerinligi { get; set; } // Çökertme derinliği (mm) - opsiyonel
}
```

### 2.3. `MakineAyarlari` Sınıfı (Radiuslu Evye İçin Kritik Alanlar)

```csharp
public class MakineAyarlari
{
    // --- KİNEMATİK ---
    public double TestereCapi { get; set; }              // Testere disk çapı (mm), varsayılan: 350
    public double PivotMesafesi { get; set; }             // Dönme merkezi mesafesi (mm)
    public double KesimAcisi { get; set; } = 45.0;        // Yatma açısı (derece)

    // --- HIZLAR ---
    public double IlerlemeHizi { get; set; }              // Ana ilerleme hızı (mm/dk), varsayılan: 2000
    public double DalmaHizi { get; set; }                 // Dalma hızı (mm/dk), varsayılan: 500
    public double DevirHizi { get; set; }                 // Spindle devri (RPM), varsayılan: 2800

    // --- GÜVENLİK ---
    public double GuvenlikMesafesi { get; set; } = 50.0;       // 45° kesim güvenlik Z yüksekliği (mm)
    public double DuzKesimGuvenlikMesafesi { get; set; } = 20.0; // Düz kesim güvenlik Z yüksekliği (mm)

    // --- EVYE ÖZEL ---
    public double EvyeIcOfset { get; set; } = 0;           // Testere yuvarlak olduğundan oluşan iç ofset (mm)
    public bool FrezeModuAktif { get; set; } = true;        // Freze mevcut mu?
    public FrezeAyarlari Freze { get; set; }                // Freze detay ayarları

    // --- Z POZİSYON ---
    public double ManuelYatikZ { get; set; } = 0;           // Manuel Z override (0 ise otomatik hesaplanır)
    public double YatayKesimYaklasmaMesafesi { get; set; } = 10.0; // Açılı kesimde taş üstü yaklaşma mesafesi
    public double DalmaMiktari { get; set; } = 2.0;         // Taş altına dalma miktarı (mm)

    // --- GİRİŞ/ÇIKIŞ ---
    public double GirisOfseti { get; set; } = 50.0;         // Taşa girmeden önceki güvenli mesafe
    public double CikisOfseti { get; set; } = 20.0;         // Taştan çıktıktan sonraki mesafe
}
```

### 2.4. `FrezeAyarlari` Sınıfı

```csharp
public class FrezeAyarlari
{
    public string AktifEtmeKodu { get; set; } = "M50";    // Frezeyi çalıştıran M kodu
    public string PasifEtmeKodu { get; set; } = "M51";    // Frezeyi durduran M kodu
    public double X_Ofseti { get; set; }                   // Freze ucunun testere merkezine X ofseti (mm)
    public double Y_Ofseti { get; set; }                   // Freze ucunun testere merkezine Y ofseti (mm)
    public double Z_Ofseti { get; set; }                   // Freze ucunun testere merkezine Z ofseti (mm)
    public double Cap { get; set; }                        // Freze uç çapı (mm)
    public double UzatmaMesafesi { get; set; } = 10.0;     // Düz kesime doğru uzatma miktarı (mm)

    // Frezeye Özel Hızlar
    public double IlerlemeHizi { get; set; } = 1000.0;     // Freze ilerleme hızı (mm/dk)
    public double DalmaHizi { get; set; } = 300.0;         // Freze dalma hızı (mm/dk)
    public double DevirHizi { get; set; } = 8000.0;        // Freze devri (RPM)
}
```

### 2.5. `TasBilgisi` Sınıfı (Evye Kesim İçin Kullanılan Alanlar)

```csharp
public class TasBilgisi
{
    public double En { get; set; }                   // Taş genişliği (mm)
    public double Boy { get; set; }                  // Taş boyu (mm)
    public double GercekKalinlik { get; set; }       // Taş kalınlığı (mm)
    public double TesterePayi { get; set; }          // Testere diş genişliği / kerf (mm)
    public double TablaReferansMesafesi { get; set; } // Tabla referans noktasından mesafe (mm)
    public double DalmaMiktari { get; set; }          // Taş altına dalma (mm)
    public List<EvyeBilgisi> Evyeler { get; set; }   // Evye listesi
}
```

---

## 3. Koordinat Sistemi

```
          yArka = 0 (Arka kenar)
          ┌──────────────────┐
          │                  │
          │    TAŞ YÜZEY     │
          │                  │
 xSol = 0 │   ┌────────┐    │ xSag = tas.En
          │   │  EVYE   │    │
          │   │         │    │
          │   └────────┘    │
          │                  │
          └──────────────────┘
          yOn = -tas.Boy (Ön kenar)
```

**Önemli Kurallar:**
- **X ekseni:** Sola doğru 0, sağa doğru pozitif (0 → `tas.En`)
- **Y ekseni:** Arkada 0, öne doğru negatif (0 → `-tas.Boy`)
- **Z ekseni:** Negatif değerler aşağıya (kesim derinliği). Tabla referansından hesaplanır.
- **Evye mutlak konumu:**
  ```csharp
  evyeAbsX = xSol + evye.BaslangicX + tas.TesterePayi;  // Sol kenardan mesafe
  evyeAbsY = yReferansArka + evye.BaslangicY + tas.TesterePayi;  // Arka kenardan mesafe
  ```

---

## 4. Z Seviye Hesaplamaları

```
kafaYatmaGuvenlikZ  ─────── En yüksek güvenlik Z (50mm varsayılan)
                             │
duzGuvenliZ         ─────── Düz kesim güvenlik Z (taş üstü + 20mm)
                             │
tasUstuZ            ─────── Taş üst yüzeyi
                             │
tahtaYuzeyiZ        ─────── Tabla yüzeyi (-TablaReferansMesafesi)
                             │
duzKesimZ           ─────── Düz kesim derinliği (tabla - dalma miktarı)
```

```csharp
double tahtaYuzeyiZ = -tas.TablaReferansMesafesi;
double tasUstuZ     = tahtaYuzeyiZ + tas.GercekKalinlik;
double duzKesimZ    = tahtaYuzeyiZ - tas.DalmaMiktari;
double duzGuvenliZ  = tasUstuZ + _ayarlar.DuzKesimGuvenlikMesafesi;
```

---

## 5. Radiuslu Evye Kesim Akışı (3 Aşamalı)

### GENEL BAKIŞ

```
                    Radiuslu Evye Kesimi
                           │
           ┌───────────────┼───────────────┐
           │               │               │
    AŞAMA 1:        AŞAMA 2:        AŞAMA 3:
  4x Düz Kesim    4x Köşe Freze   Çökertme (opsiyonel)
  (Testere ile)   (Freze ile)     (Freze ile)
```

---

### AŞAMA 1: 4 Kenarda Düz Kesim (Testere ile)

Evye dikdörtgen deliğinin 4 kenarı testere ile düz kesilir. **Köşelerde kasıtlı olarak boşluk bırakılır** (radiusPayi + frezeUzatmaPayi kadar kısa kesilir).

#### Güvenlik Payı (Guard Distance) Hesaplama

```csharp
double radiusPayi = evye.KoseRadiusu;                // Örn: 10mm
double frezeUzatmaPayi = _ayarlar.Freze.UzatmaMesafesi; // Örn: 10mm (freze kesiminin düz kesime binmesi)
double guvenlikPayiX = icOfset + radiusPayi + frezeUzatmaPayi;
double guvenlikPayiY = icOfset + radiusPayi + frezeUzatmaPayi;

// Taşma koruması: Güvenlik payı evye genişliğinin yarısını geçemez
if (guvenlikPayiX * 2.0 >= evye.En) guvenlikPayiX = (evye.En / 2.0) - 1.0;
if (guvenlikPayiY * 2.0 >= evye.Boy) guvenlikPayiY = (evye.Boy / 2.0) - 1.0;
```

#### 4 Düz Kesimin Detayları

```
Evye alanı (üstten bakış):

              guvenlikPayiY
                ┌─┐
    ┌───────────┤ ├───────────┐ ← ÜST (Düz)    : y = -(maxY - tp2)
    │           └─┘           │
    │  ┌─────────────────┐    │
    │  │                 │    │
    ├──┤  Kesilmemiş     ├────┤
    │  │  KÖŞELER        │    │
    │  │  (Freze          │    │
    │  │   yapacak)       │    │
    │  └─────────────────┘    │
    │           ┌─┐           │
    └───────────┤ ├───────────┘ ← ALT (Düz)    : y = -(minY + tp2)
                └─┘
   ↑                          ↑
 SOL (Düz)                 SAĞ (Düz)
 x=minX+tp2               x=maxX-tp2
```

**Not:** `tp2 = tas.TesterePayi / 2.0` testere payı yarısı, kesim çizgisinin merkezlenmesi için.

#### Düz Kesim Sırası ve Yönleri

| # | Kenar | C Açısı | Kesim Yönü | X Sabit | Y Hareketi | Kısa Bırakma |
|---|-------|---------|-----------|---------|-----------|--------------|
| 1 | SOL | C=-90° | Arka→Ön | `minX + tp2` | `-minY - güvenlikPayiY` → `-maxY + güvenlikPayiY` | Baştan/sondan `güvenlikPayiY` |
| 2 | ALT (Arka) | C=0° | Sol→Sağ | `minX + güvenlikPayiX` → `maxX - güvenlikPayiX` | `-(minY + tp2)` | Baştan/sondan `güvenlikPayiX` |
| 3 | SAĞ | C=-90° | Arka→Ön | `maxX - tp2` | `-minY - güvenlikPayiY` → `-maxY + güvenlikPayiY` | Baştan/sondan `güvenlikPayiY` |
| 4 | ÜST (Ön) | C=0° | Sol→Sağ | `minX + güvenlikPayiX` → `maxX - güvenlikPayiX` | `-(maxY - tp2)` | Baştan/sondan `güvenlikPayiX` |

#### Örnek G-Code Sırası (SOL kenar)

```gcode
(--- Evye Düz SOL Kesimi Başlangıcı ---)
G0 C-90.000                        ; C ekseni -90° (testere yönlendirme)
G0 X[minX+tp2] Y[-minY-gPayY]      ; Başlangıç noktasına git
G0 Z[duzGuvenliZ]                   ; Güvenli Z'ye in
G1 Z[duzKesimZ] F[dalmaHizi]        ; Kesim derinliğine dal
G1 Y[-maxY+gPayY] F[ilerlemeHizi]   ; Kenar boyunca kes (kısa bırakarak)
G0 Z[duzGuvenliZ]                   ; Güvenliğe çık
(--- Evye Düz SOL Kesimi Bitişi ---)
```

---

### AŞAMA 2: 4 Köşede Freze Patlatma (Radius Oluşturma)

Düz kesimlerin bıraktığı köşe bölgeleri freze ile yuvarlatılır. Bu, sistemin en karmaşık kısmıdır.

#### Net Radius Hesabı

```csharp
double takimYaricap = _ayarlar.Freze.Cap / 2.0;  // Freze ucunun yarıçapı
double netRadius = R - takimYaricap;               // Freze merkezinin izleyeceği yol yarıçapı
if (netRadius < 0.1) netRadius = 0.1;              // Minimum 0.1mm güvenlik
```

```
        ┌─── KoseRadiusu (R) ───┐
        │                        │
        │   ┌── netRadius ──┐   │
        │   │                │   │
        │   │  Freze merkez  │   │
        │   │  yolu           │   │
        │   │                │   │
        │   └────────────────┘   │
        │  Freze ucunun          │
        │  keseceği alan         │
        └────────────────────────┘
```

#### Yay Noktaları Hesaplama

Her köşe için `GetArcPoints()` fonksiyonu ile yay (arc) noktaları üretilir:

```csharp
private List<PointD> GetArcPoints(double cx, double cy, double r, double startAngle, double endAngle, double step)
{
    List<PointD> list = new List<PointD>();
    for (double a = startAngle; a <= endAngle; a += step) // step = 1 derece
    {
        double rad = a * (Math.PI / 180.0);
        list.Add(new PointD(cx + r * Math.Cos(rad), cy + r * Math.Sin(rad)));
    }
    // Bitiş noktası hassasiyetini garanti et
    double endRad = endAngle * (Math.PI / 180.0);
    list.Add(new PointD(cx + r * Math.Cos(endRad), cy + r * Math.Sin(endRad)));
    return list;
}
```

#### 4 Köşenin Merkez Noktaları ve Açı Aralıkları

```
Evye (üstten bakış):

     Sol-Üst köşe                Sağ-Üst köşe
     Merkez: (minX+R, maxY-R)    Merkez: (maxX-R, maxY-R)
     Açı: 90° → 180°            Açı: 0° → 90°
          ╭───────────────────╮
          │                   │
          │                   │
          │                   │
          │                   │
          ╰───────────────────╯
     Sol-Alt köşe                Sağ-Alt köşe
     Merkez: (minX+R, minY+R)    Merkez: (maxX-R, minY+R)
     Açı: 180° → 270°           Açı: 270° → 360°
```

#### Freze Uzatma Noktaları (Düz Kesimle Birleşme)

Her yay dizisinin **başına ve sonuna** `frezeUzatmaMesafesi` kadar uzatma noktası eklenir. Bu, freze yolunun düz kesim çizgisiyle tam hizalanmasını sağlar:

```csharp
// Sağ-Alt Köşe Örneği:
List<PointD> ptsSagAlt = GetArcPoints(maxX - R, minY + R, netRadius, 270, 360, 1);
// Yay öncesi: Düz çizgiyi takip eden uzatma noktası
ptsSagAlt.Insert(0, new PointD(maxX - R - frezeUzatma, minY + R - netRadius));
// Yay sonrası: Diğer tarafa uzatma noktası
ptsSagAlt.Add(new PointD(maxX - R + netRadius, minY + R + frezeUzatma));
```

**Tüm Köşeler İçin Uzatma Tablosu:**

| Köşe | Merkez | Açı | Önceki Uzatma | Sonraki Uzatma |
|------|--------|-----|---------------|----------------|
| Sağ-Alt | `(maxX-R, minY+R)` | 270°→360° | `(cx-uzatma, cy-netR)` | `(cx+netR, cy+uzatma)` |
| Sağ-Üst | `(maxX-R, maxY-R)` | 0°→90° | `(cx+netR, cy-uzatma)` | `(cx-uzatma, cy+netR)` |
| Sol-Üst | `(minX+R, maxY-R)` | 90°→180° | `(cx+uzatma, cy+netR)` | `(cx-netR, cy-uzatma)` |
| Sol-Alt | `(minX+R, minY+R)` | 180°→270° | `(cx-netR, cy+uzatma)` | `(cx+uzatma, cy-netR)` |

#### ZigzagKesimYap() - Çok Pasolu Derinlik İnme Algoritması

Freze köşe patlatma, taşın tüm kalınlığı boyunca **zigzag (ileri-geri) paso** ile yapılır:

```csharp
private void ZigzagKesimYap(List<PointD> noktalar, double fX, double fY,
    double hedefDipZ, double tasKalinligi, double guvenliZ, double dalmaHizi, double ilerlemeHizi)
{
    double pasoMiktari = 2.0;  // Her pasoda 2mm iner
    double baslangicZ = hedefDipZ + tasKalinligi + 2.0;  // Taş üstünden 2mm yukarıda başla

    // İlk noktaya git (freze ofsetleri uygulanır)
    PointD startPt = noktalar[0];
    _gcode.HizliGit(x: startPt.X - fX, y: -Math.Abs(startPt.Y) - fY);
    _gcode.HizliGit(z: baslangicZ);

    double anlikZ = baslangicZ;
    bool ileriYon = true;

    while (anlikZ > hedefDipZ)
    {
        double sonrakiZ = anlikZ - pasoMiktari;
        if (sonrakiZ < hedefDipZ) sonrakiZ = hedefDipZ;

        // Her turda eşit miktarda Z düşümü dağıt (rampa tarzı dalma)
        double turFarki = anlikZ - sonrakiZ;
        double noktaBasiDusum = turFarki / (noktalar.Count - 1);

        double tempZ = anlikZ;
        if (ileriYon)
        {
            for (int k = 0; k < noktalar.Count; k++)
            {
                if (k > 0) tempZ -= noktaBasiDusum;
                if (tempZ < hedefDipZ) tempZ = hedefDipZ;
                _gcode.KesimYap(x: noktalar[k].X - fX, y: -Math.Abs(noktalar[k].Y) - fY, z: tempZ, f: dalmaHizi);
            }
        }
        else  // Ters yön (geri dönüş)
        {
            for (int k = noktalar.Count - 1; k >= 0; k--)
            {
                if (k < noktalar.Count - 1) tempZ -= noktaBasiDusum;
                if (tempZ < hedefDipZ) tempZ = hedefDipZ;
                _gcode.KesimYap(x: noktalar[k].X - fX, y: -Math.Abs(noktalar[k].Y) - fY, z: tempZ, f: dalmaHizi);
            }
        }
        anlikZ = sonrakiZ;
        ileriYon = !ileriYon;  // Yönü ters çevir (zigzag)
    }

    // FINISH PASS: Son kez hedef derinlikte temiz geçiş
    // (Mevcut yöne göre ileri veya geri)
    for (each point in current direction)
        _gcode.KesimYap(x: ..., y: ..., z: hedefDipZ, f: ilerlemeHizi);

    _gcode.HizliGit(z: guvenliZ); // Güvenliğe çık
}
```

**Zigzag Algoritma Görselleştirmesi:**

```
Z (yükseklik)
│
│  Taş üstü ────── baslangicZ
│       ╲
│        ╲──── Paso 1 (ileri, dalmaHizi ile inerken keser)
│         ╱
│        ╱──── Paso 2 (geri, ters yönde keser)
│       ╲
│        ╲──── Paso 3 (ileri)
│         ╱
│        ╱──── ... (hedef derinliğe ulaşana kadar)
│  ──────────── hedefDipZ (taş altı + dalma)
│
│  ══════════ FINISH PASS (sabit Z'de temiz geçiş, ilerlemeHizi ile)
│
│  ▲ Güvenlik Yüksekliğine Çık
```

**Kritik Detaylar:**
- `pasoMiktari = 2.0 mm` (hardcoded)
- Her zigzag turunda Z, nokta sayısına göre **eşit olarak** dağıtılır (rampa dalma)
- Son `FINISH PASS` tam hedef Z'de bir kez daha geçer (yüzey kalitesi için)
- Freze ofseti (`fX`, `fY`) her noktaya uygulanır (freze ucunun testere merkezine göre konumunu telafi eder)

---

### AŞAMA 3: Çökertme (Opsiyonel)

Evyenin çevresinde kademe (rebate) oluşturur. Sadece `CokertmeGenisligi > 0` ve `CokertmeDerinligi > 0` ise çalışır.

#### Çökertme Algoritması (`CokertmeYazdir`)

```csharp
void CokertmeYazdir(
    double minX, double minY, double maxX, double maxY,  // Evye sınırları
    double cornerR,        // Köşe radiusu
    double offsetWidth,    // Çökertme genişliği (evye dışına doğru)
    double targetDepth,    // Çökertme derinliği (mm)
    double toolDia,        // Freze çapı
    double fX, fY, fZ,     // Freze ofsetleri
    double tablaZ,         // Tabla Z
    double tasKalinligi,   // Taş kalınlığı
    double guvenliZ,       // Güvenli Z
    double dalmaHizi, ilerlemeHizi  // Hızlar
)
```

**Çalışma Prensibi:**
1. **Z Pasolar:** `stepDownZ = 3.0 mm` ile kademeli olarak iner
2. **XY Pasolar:** `stepOverXY = toolDia * 0.6` (takım çapının %60'ı) ile dışa doğru genişler
3. **Her paso:** Evye sınırlarından başlayarak `offsetWidth` genişliğine kadar dikdörtgen + radius profili çizerek genişler
4. **Profil Sırası:** Üst düz → Sağ-üst radius → Sağ düz → Sağ-alt radius → Alt düz → Sol-alt radius → Sol düz → Sol-üst radius (saat yönü)

```csharp
// Çökertme Z kademesi
double stepDownZ = 3.0;        // Z'de 3mm'lik adımlarla iner
double stepOverXY = toolDia * 0.6;  // %60 overlap ile dışa genişler

// Efektif köşe radiusu (dışa genişledikçe büyür)
double effectiveCornerR = (cornerR + currentOffset) - toolRad;
```

**Çökertme Profili (üstten bakış):**

```
  Orijinal evye sınırı
  ┌──────────────────────┐
  │                      │
  │  ┌────────────────┐  │  ← İlk XY paso
  │  │                │  │
  │  │  ┌──────────┐  │  │  ← 2. XY paso
  │  │  │          │  │  │
  │  │  │   EVYE   │  │  │  ← Evye boşluğu
  │  │  │          │  │  │
  │  │  └──────────┘  │  │
  │  │                │  │
  │  └────────────────┘  │
  │                      │
  └──────────────────────┘  ← Son XY paso (offsetWidth'e ulaşana kadar)
```

#### `RadiusuG1IleDon()` - G1 ile Dairesel Hareket Simülasyonu

Çökertme sırasında radius köşeleri `G2/G3` yerine **G1 ile 1° adımlarla** taklit edilir:

```csharp
private void RadiusuG1IleDon(double merkezX, double merkezY, double radius,
    int baslangicAci, int bitisAci, double fX, double fY, bool saatYonu)
{
    int step = 1; // 1 derece hassasiyet
    if (saatYonu)
    {
        for (int aci = baslangicAci; aci >= bitisAci; aci -= step)
        {
            PointD p = Hesapla(merkezX, merkezY, radius, aci);
            _gcode.KesimYap(x: p.X - fX, y: -Math.Abs(p.Y) - fY);
        }
    }
    // ...
}

private PointD Hesapla(double cx, double cy, double r, double aciDerece)
{
    double rad = aciDerece * (Math.PI / 180.0);
    return new PointD(cx + r * Math.Cos(rad), cy + r * Math.Sin(rad));
}
```

---

## 6. Freze Aktivasyon ve Deaktivasyon Sırası

```gcode
G0 C0.000                          ; C eksenini 0'a getir (freze düz konumda)
G0 Z[frezeGuvenliZ]                ; Freze güvenli Z'ye git
[AktifEtmeKodu]                    ; Freze motoru çalıştır (varsayılan: M50)
S[Freze.DevirHizi]                 ; Freze devri ayarla (varsayılan: 8000 RPM)
G4 X1                              ; 1 saniye bekleme (freze devri stabilize olsun)

(--- KÖŞE PATLATMA İŞLEMLERİ ---)
... 4 köşe freze işlemi ...

(--- ÇÖKERTME İŞLEMLERİ (opsiyonel) ---)
... ...

G0 Z[frezeGuvenliZ]                ; Güvenliğe çık
[PasifEtmeKodu]                    ; Freze motoru durdur (varsayılan: M51)
G0 Z[kafaYatmaGuvenlikZ]           ; Ana güvenlik yüksekliğine çık
```

---

## 7. Kinematik Hesaplayıcı - Evye İç Ofset

Testere yuvarlak olduğundan, taşa daldığında kesim çizgisi taş yüzeyinde testere merkezinden kısa kalır. Bu ofseti `KinematikHesaplayici.EvyeIcOfsetHesapla()` hesaplar:

```csharp
public static double EvyeIcOfsetHesapla(double testereCapi, double tasKalinligi, double dalmaMiktari)
{
    double yaricap = testereCapi / 2.0;
    double dikeyMesafe = Math.Abs(yaricap - (tasKalinligi + dalmaMiktari));

    if (dikeyMesafe >= yaricap) return yaricap; // Taş çok kalın, kesmez

    // Pisagor: ofset = √(R² - D²)
    double ofset = Math.Sqrt(Math.Pow(yaricap, 2) - Math.Pow(dikeyMesafe, 2));
    return ofset;
}
```

```
         Testere Diski Kesiti:
              ╱ ╲
             ╱   ╲          ← Testere R = Cap/2
            ╱     ╲
    ───────╱───────╲──────── Taş üst yüzeyi
           │   │   │
           │   │D  │        ← D = dikeyMesafe = |R - (tasKalinlığı + dalma)|
           │   │   │
    ───────│───│───│──────── Taş alt yüzeyi (+ dalma derinliği)
           ╲   │   ╱
            ╲──│──╱         ← ofset = √(R² - D²)
               │
           ←ofset→
```

Bu ofset, evye düz kesimlerinde kesim yolunu kısaltmak için `guvenlikPayiX` ve `guvenlikPayiY` hesabına dahil edilir.

---

## 8. Freze Ofsetleri - Koordinat Dönüşümü

Freze ucu, testere merkezinden fiziksel olarak farklı bir noktadadır. Tüm freze hareketlerinde bu ofset çıkarılır:

```csharp
// Her freze nokta hareketi:
_gcode.KesimYap(
    x: noktaX - _ayarlar.Freze.X_Ofseti,       // X koordinatından freze X ofseti çıkar
    y: -Math.Abs(noktaY) - _ayarlar.Freze.Y_Ofseti,  // Y koordinatından freze Y ofseti çıkar
    z: hedefZ,
    f: hiz
);

// Freze Z ofseti:
double frezeGuvenliZ = duzGuvenliZ + _ayarlar.Freze.Z_Ofseti;
double frezeDalmaZ   = duzKesimZ + _ayarlar.Freze.Z_Ofseti;
```

**Önemli:** Y koordinatı her zaman `-Math.Abs()` ile negatife dönüştürülür (koordinat sistemi kuralı).

---

## 9. Ayar Yönetimi

Tüm ayarlar `makine_ayarlari.json` dosyasında JSON olarak saklanır:

```csharp
public static class AyarYoneticisi
{
    private static string dosyaYolu = "makine_ayarlari.json";

    public static void Kaydet(MakineAyarlari ayarlar)
    {
        string json = JsonConvert.SerializeObject(ayarlar, Formatting.Indented);
        File.WriteAllText(dosyaYolu, json);
    }

    public static MakineAyarlari Yukle()
    {
        if (File.Exists(dosyaYolu))
            return JsonConvert.DeserializeObject<MakineAyarlari>(json);
        else
            return VarsayilanAyarlariGetir();
    }
}
```

### Varsayılan Ayarlar

| Ayar | Varsayılan | Birim |
|------|-----------|-------|
| TestereCapi | 350 | mm |
| IlerlemeHizi | 2000 | mm/dk |
| DalmaHizi | 500 | mm/dk |
| DevirHizi | 2800 | RPM |
| GuvenlikMesafesi | 50 | mm |
| DuzKesimGuvenlikMesafesi | 20 | mm |
| KesimAcisi | 45 | ° |
| GirisOfseti | 50 | mm |
| CikisOfseti | 20 | mm |
| YatayKesimYaklasmaMesafesi | 10 | mm |
| DalmaMiktari | 2 | mm |
| Freze.IlerlemeHizi | 1000 | mm/dk |
| Freze.DalmaHizi | 300 | mm/dk |
| Freze.DevirHizi | 8000 | RPM |
| Freze.UzatmaMesafesi | 10 | mm |
| Freze.AktifEtmeKodu | M50 | - |
| Freze.PasifEtmeKodu | M51 | - |

---

## 10. G-Code Üretici API

```csharp
public class GCodeUretici
{
    // Başlangıç: %, G90, M3 S[devir], F[hız], G0 Z[tepe]
    public void BaslangicKodlari(double devir, double ilerlemeHizi, double enTepe);

    // Hızlı Hareket (G0) - Nullable parametreler
    public void HizliGit(double? x=null, double? y=null, double? z=null, double? c=null, double? a=null);

    // Kesim Hareketi (G1)
    public void KesimYap(double? x=null, double? y=null, double? z=null, double? f=null);

    // Dairesel Kesim (G2/G3)
    public void DaireYap(bool saatYonu, double xBitis, double yBitis, double yaricap);

    // Serbest kod ekleme (M kodları, yorumlar, G4 bekleme vs.)
    public void KodEkle(string kod);

    // Program sonu: G0X0Y0C0A0, M5, M30
    public void Bitir();

    // Dosyaya kaydet (UTF-8, nokta ayırıcı)
    public void DosyayaKaydet(string dosyaYolu);
}
```

**Sayı Formatı:** Tüm değerler `F3` formatında (0.001mm hassasiyetle), `CultureInfo.InvariantCulture` ile nokta ayırıcılı yazılır.

---

## 11. Yeni Projeye İmplementasyon Rehberi

### Minimum Gerekli Sınıflar

Başka bir projeye radiuslu evye kesimini eklemek için şu sınıflar/yapılar gereklidir:

1. **`EvyeBilgisi`** - Evye parametre modeli
2. **`FrezeAyarlari`** - Freze konfigürasyonu
3. **`MakineAyarlari`** (evye ile ilgili kısımlar) - Makine parametreleri
4. **`GCodeUretici`** veya benzeri G-Code üretici - G0, G1, KodEkle metotları
5. **`GetArcPoints()`** - Yay noktaları üretici
6. **`ZigzagKesimYap()`** - Çok pasolu zigzag dalma algoritması
7. **`CokertmeYazdir()`** - Çökertme (opsiyonel)
8. **`RadiusuG1IleDon()`** - G1 ile yay simülasyonu (çökertme için)
9. **`KinematikHesaplayici.EvyeIcOfsetHesapla()`** - İç ofset hesabı

### İmplementasyon Sırası

```
1. Veri modellerini oluştur (EvyeBilgisi, FrezeAyarlari)
2. GCode üreticiyi oluştur/adapte et
3. Koordinat sistemi kurallarını belirle (X, Y yönleri, Z referansı)
4. EvyeIcOfsetHesapla() fonksiyonunu implement et
5. GetArcPoints() ve Hesapla() yardımcı fonksiyonları ekle
6. 4x düz kesim mantığını implement et (güvenlik payı hesabı ile)
7. ZigzagKesimYap() algoritmasını implement et
8. 4 köşe freze patlatma mantığını implement et (uzatma noktaları dahil)
9. CokertmeYazdir() ve RadiusuG1IleDon() ekle (opsiyonel)
10. Freze aktivasyon/deaktivasyon sırasını implement et
```

### Dikkat Edilecek Kritik Noktalar

> **⚠ UYARI 1:** Y koordinatı her zaman negatife dönüştürülür (`-Math.Abs(y)`). Bu, makinenin koordinat sistemine bağlıdır.

> **⚠ UYARI 2:** Freze ofseti (`fX`, `fY`, `fZ`) her freze noktasına uygulanmalıdır. Atlanırsa freze düz kesim çizgisini ıskalayacaktır.

> **⚠ UYARI 3:** Zigzag dalma algoritmasında `pasoMiktari = 2.0 mm` hardcoded'dır. Malzemeye göre ayarlanabilir yapılabilir.

> **⚠ UYARI 4:** `FrezeUzatmaMesafesi` ile düz kesim kısa bırakma mesafesi koordine edilmelidir. Uzatma mesafesi, düz kesimin bıraktığı boşluğa tam otursun diye `guvenlikPayi` hesabına dahildir.

> **⚠ UYARI 5:** Çökertme sadece Radiuslu tipin alt özelliğidir. `CokertmeGenisligi` ve `CokertmeDerinligi` her ikisi de > 0 olmalıdır.

---

## 12. Tam Kesim Sırası (Özet Akış Diyagramı)

```
GCodeDosyasiOlustur() çağrılır
    │
    ├── Başlangıç kodları (%, G90, M3, F, G0 Z)
    │
    ├── Kinematik ofsetler hesaplanır (KinematikHesaplayici)
    │
    ├── 4 kenar kesimi (Sol, Ön, Sağ, Arka) - sıra kullanıcı tarafından belirlenir
    │
    ├── EvyeKesimleriniYap() çağrılır (Evye_Sira'ya göre)
    │      │
    │      ├── Her evye için tip kontrolü
    │      │      │
    │      │      ├── [Tip == Kose45] → 4 kenarda 45° eğik kesim
    │      │      │
    │      │      └── [Tip == Radiuslu veya Duz] →
    │      │             │
    │      │             ├── AŞAMA 1: 4x Düz Kesim (testere, güvenlik payı ile kısa)
    │      │             │
    │      │             ├── [Tip == Radiuslu && FrezeModuAktif] →
    │      │             │      │
    │      │             │      ├── AŞAMA 2: Freze aktif et (M50, devir, bekleme)
    │      │             │      ├── 4x Köşe Patlatma (ZigzagKesimYap)
    │      │             │      ├── AŞAMA 3: Çökertme (opsiyonel)
    │      │             │      └── Freze pasif et (M51)
    │      │             │
    │      │             └── [Tip == Duz] → Bitti
    │      │
    │      └── Sonraki evye...
    │
    ├── Kafa güvenliğe çık, kaldır
    ├── G0X0Y0C0A0, M5, M30
    └── Dosyaya kaydet
```

---

*Bu doküman, `EVYELI4TARAFADA` projesinin kaynak kodundan (commit tarihi: Mart 2026) otomatik olarak üretilmiştir.*
