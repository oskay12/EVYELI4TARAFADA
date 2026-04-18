# Kinematik Düzeltme Implementation Planı
## Proje: EVYELI4TARAFADA (4 Tarafı 45° Ada Evyeli Kesim CNC Yazılımı)

---

## 1. BAĞLAM VE SORUNUN KÖKÜ

### Makine Fizik Modeli

Bu bir 5 eksenli mermer kesim makinesidir. 45° pah (gönye) kesimi için:
- C ekseni döner (0°, ±90°, ±180°) — hangi kenarın kesileceğini belirler
- A ekseni / pnömatik — kafayı 46° yatırır (kesim açısı ayarlanabilir)
- Z ekseni — kafa yukarı/aşağı

**Z Sıfırlama Protokolü (operatörün her testere değişiminde uyguladığı):**
1. Kafa DİK konumda, testere çalışırken tahtaya (tezgah altındaki tahta) değdirilir
2. Z sıfırlanır (display = 0)
3. Z yukarı kaldırılır, display 40mm gösterince tekrar Z sıfırlanır
4. Artık: Z=0 = tahtanın 40mm üzerinde (bıçak ucu referansı)
5. `tahtaYuzeyiZ = -40`, `duzKesimZ = -40 - DalmaMiktarı = -42`

**Pivot Kalibrasyonu (tek seferlik, ilk kurulumda):**
- Kafa 46° yatırılır, tahta kesilir, ekrandaki Z okunur (örn: 69.5)
- AyarlarForm → Pivot Hesaplayıcıya: testere çapı, zDik=-42, zYatik=69.5 girilir
- Formül: `pivot = |zYatik - zDik| / (1-cos(46°)) - R`
- **KRİTİK MATH:** `teorikZ = duzKesimZ + Z_Kaymasi = -42 + 111.5 = 69.5 = zYatik`
- Bu, DOĞRU kalibrasyonda teorikZ'nin daima zYatik'e eşit olduğunu kanıtlar.

### Tespit Edilen Kök Nedenler

#### Neden 1 — KalibrasyonTestereCapi Z'yi Yanlış Donutuyor

`KinematikHesaplayici.cs` içinde:
```csharp
double kalibYaricap = (ayar.KalibrasyonTestereCapi > 0)
    ? ayar.KalibrasyonTestereCapi / 2.0   // ← ESKİ testere (donuk)
    : testereYaricap;

double toplamKolUzunlugu  = ayar.PivotMesafesi + testereYaricap;  // X: mevcut bıçak ✓
double toplamKolUzunluguZ = ayar.PivotMesafesi + kalibYaricap;    // Z: KALİBRASYON bıçağı ✗
```

**Sorun:** Operatör her testere değişiminde yeniden 40mm sıfırlama yapıyor. Sıfırlama sonrası Z referansı yeni testerenin ucuna göre kurulmuştur. `kalibYaricap` eski testerenin değerini kullanmaya devam edince `teorikZ` empirik değerden sapıyor. Operatör farkı görünce `ManuelYatikZ` giriyor.

#### Neden 2 — ManuelYatikZ X'i de Değiştiriyor (Çift Düzeltme)

`KesimMotoru.cs` — SOL kenar örneği (satır ~154-157):
```csharp
double teorikZ = duzKesimZ + zOfset;
double zHedef = (ManuelYatikZ > 0) ? ManuelYatikZ : teorikZ;
double manuelZ_Farki = (ManuelYatikZ > 0) ? (ManuelYatikZ - teorikZ) : 0;
double gercekXyOfset = xyOfset - (manuelZ_Farki * tanAci);  // ← BU YANLIŞ
```

**Sorun:** `xyOfset` (yani `X_Kaymasi`) _zaten_ mevcut testere çapıyla doğru hesaplanmış. `manuelZ_Farki * tanAci` buna ek/çıkarma yapınca çift düzeltme oluşuyor. Kullanıcının gözlemi: 6mm hata varken yeni kod 4mm kurtardı, 2mm kaldı.

#### Neden 3 — Z Referans Sistemi Testereye Bağımlı

Sıfırlama bıçak UCU referansıyla yapılıyor. Her testere değişimi + sıfırlama sonrasında koordinat sistemi fiilen yeniden kuruluyor. Bu DOĞRU ve tutarlı bir süreç. KalibrasyonTestereCapi mantığı ise "sıfırlama YAPILMADAN testere değiştirme" senaryosu için tasarlanmıştı — ama operatör her zaman sıfırlıyor, bu senaryo geçersiz.

---

## 2. ÇÖZÜM STRATEJİSİ

### Temel Prensipler

1. **Her testere değişimi + sıfırlama sonrasında sistem sıfırdan tutarlı:** `Z_Kaymasi` ve `X_Kaymasi` her ikisi de `TestereCapi` (mevcut) kullanacak.
2. **ManuelYatikZ sadece Z override'ı:** X'e hiç dokunmayacak.
3. **Taş kalınlığı X kompanzasyonu korunuyor:** `KalibrasyonTasKalinligi` farkından gelen X düzeltmesi doğru ve kalmalı.
4. **Motor Merkez Ofseti korunuyor:** kafa döndüğünde kayıklık kompanzasyonu geçerli.
5. **KalibrasyonTestereCapi tamamen kaldırılıyor:** hem modelden hem UI'dan hem hesaptan.

### Değiştirilmeyecekler

- `KalibrasyonTasKalinligi` ve buna bağlı X kompanzasyonu (doğru çalışıyor)
- `MotorMerkezOfseti` (doğru çalışıyor)
- `ManuelYatikZ` (sadece Z'yi override etmesi için tutulacak, ama X kompanzasyonu silinecek)
- Pnömatik/freze/evye mantığı (dokunulmayacak)
- Tüm diğer UI ve lokalizasyon (dokunulmayacak)

---

## 3. DEĞİŞTİRİLECEK DOSYALAR VE DETAYLAR

---

### Dosya 1: `VeriModelleri.cs`

**Kaldırılacak alan (satır ~136):**
```csharp
// KALDIRILACAK:
public double KalibrasyonTestereCapi { get; set; } = 0;
```

`MakineAyarlari` sınıfından bu property silinecek. `KalibrasyonTasKalinligi` **KALACAK**.

---

### Dosya 2: `KinematikHesaplayici.cs`

**Mevcut kod (tamamı):**
```csharp
public static OfsetSonucu OfsetleriHesapla(MakineAyarlari ayar, double mevcutTasKalinligi)
{
    OfsetSonucu sonuc = new OfsetSonucu();

    double testereYaricap = ayar.TestereCapi / 2.0;

    // KALİBRASYON TESTERE YARIYAPI:
    double kalibYaricap = (ayar.KalibrasyonTestereCapi > 0)
        ? ayar.KalibrasyonTestereCapi / 2.0
        : testereYaricap;

    double toplamKolUzunlugu  = ayar.PivotMesafesi + testereYaricap; // X için: mevcut bıçak
    double toplamKolUzunluguZ = ayar.PivotMesafesi + kalibYaricap;   // Z için: kalibrasyon bıçağı

    if (toplamKolUzunlugu <= 0) return sonuc;

    double aciDerece = ayar.KesimAcisi > 0 ? ayar.KesimAcisi : 45.0;
    double aciRadyan = aciDerece * (Math.PI / 180.0);
    double tanAci = Math.Tan(aciRadyan);

    double tipXKaymasi = toplamKolUzunlugu  * Math.Sin(aciRadyan);
    double tipZKaymasi = toplamKolUzunluguZ * (1.0 - Math.Cos(aciRadyan));

    double kalibrasyonRef = ayar.KalibrasyonTasKalinligi > 0 ? ayar.KalibrasyonTasKalinligi : 0;
    double kalinlikFarki = mevcutTasKalinligi - kalibrasyonRef;
    double telafiX = kalinlikFarki * tanAci;

    sonuc.X_Kaymasi = tipXKaymasi - telafiX;
    sonuc.Z_Kaymasi = tipZKaymasi;

    return sonuc;
}
```

**YENİ KOD (tüm sınıfın içeriği değişecek):**
```csharp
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
```

**Değişen şey:** `kalibYaricap` ve `toplamKolUzunluguZ` kaldırıldı. Artık tek `toplamKolUzunlugu` var ve hem X hem Z için kullanılıyor.

---

### Dosya 3: `KesimMotoru.cs`

Bu dosyada **ÇOK SAYIDA** yer değişiklik var. ManuelZ bloğu tüm kenarlarda (Sol, Ön, Sağ, Arka, Evye) tekrarlıyor. Her biri aynı pattern:

**MEVCUT PATTERN (tüm 4 kenar + evye için):**
```csharp
double teorikZ = duzKesimZ + zOfset;
double zHedef = (_ayarlar.ManuelYatikZ > 0) ? _ayarlar.ManuelYatikZ : teorikZ;
double manuelZ_Farki = (_ayarlar.ManuelYatikZ > 0) ? (_ayarlar.ManuelYatikZ - teorikZ) : 0;
double gercekXyOfset = xyOfset - (manuelZ_Farki * tanAci);   // ← BU SATIR KALDIRILACAK

// Ardından gercekXyOfset kullanılıyor:
double xHedef = xSol - gercekXyOfset - (tas.TesterePayi / 2);
// veya:
double yHedef = yOn - gercekXyOfset - (tas.TesterePayi / 2);
```

**YENİ PATTERN (tüm 4 kenar + evye için):**
```csharp
double teorikZ = duzKesimZ + zOfset;
double zHedef = (_ayarlar.ManuelYatikZ > 0) ? _ayarlar.ManuelYatikZ : teorikZ;
// ManuelZ artık SADECE Z'yi etkiliyor. X kompanzasyonu yok.
// xyOfset direkt kullanılıyor:
double xHedef = xSol - xyOfset - (tas.TesterePayi / 2);
// veya:
double yHedef = yOn - xyOfset - (tas.TesterePayi / 2);
```

**Kaldırılacak iki satır her blokta:**
```csharp
double manuelZ_Farki = ...;          // KALDIR
double gercekXyOfset = ...;          // KALDIR
```
Ve `gercekXyOfset` → `xyOfset` ile değiştirilecek.

#### Etkilenen Bloklar (KesimMotoru.cs satır numaraları)

> ℹ️ Hem `GCodeDosyasiOlustur` hem `TekTezgahIslemleriOlustur` metodlarında aynı pattern var.
> Her metodda 4 kenar × 2 satır = 8 yer. Evye de dahil toplamda ~12 yer.

| Blok | GCodeDosyasiOlustur | TekTezgahIslemleriOlustur |
|------|---------------------|--------------------------|
| Sol 45 kesim | ~satır 154-157 | ~satır 526-531 |
| Ön 45 kesim | ~satır 213-219 | ~satır 581-587 |
| Sağ 45 kesim | ~satır 275-281 | ~satır 638-643 |
| Arka 45 kesim | ~satır 337-343 | ~satır 693-699 |
| Evye 45 kesim | ~satır 746-752 | (aynı EvyeKesimleriniYap metodu) |

#### Çıta Kesim Blokları

Çıta bloklarında ManuelZ kullanılmıyor (doğrudan `duzKesimZ + zOfset` veya manuel yönlendirme yok). **DOKUNULMAYACAK.**

#### yaklasmaZ Hesabı (Opsiyonel İyileştirme)

Şu an `yaklasmaZ = tasUstuZ + zOfset + YatayKesimYaklasmaMesafesi`. ManuelZ var iken bu yaklaşma noktası hatalı olabiliyor (zFarkiKisa yanlış hesaplanıyor, xBaslangic etkileniyor). Ana hata bu değil ama daha doğru yapmak için:

```csharp
// Opsiyonel iyileştirme: ManuelZ varsa yaklasmaZ da buna göre
double referansZ = (_ayarlar.ManuelYatikZ > 0) ? _ayarlar.ManuelYatikZ : teorikZ;
double yaklasmaZ = referansZ + _ayarlar.YatayKesimYaklasmaMesafesi;
double zFarkiKisa = Math.Abs(yaklasmaZ - zHedef);
```

> ⚠️ Bu opsiyonel. Ana düzeltme ManuelZ X kompanzasyonunu kaldırmak — test ettikten sonra yaklasmaZ'ya da bakılabilir.

---

### Dosya 4: `AyarlarForm.cs`

#### 4a. UI Kaldırma

`txtKalibTestereCapi` TextBox kontrolü ve onun kartındaki satırı kaldır:

Satır ~387:
```csharp
AddModernInput(cardKinematik, Dil.Al("calib_saw_diameter"), "mm", ref txtKalibTestereCapi, cardY); cardY += 50;
// ↑ BU SATIR KALDIRILACAK
```

Sınıf üst kısmındaki değişken bildirimi (satır ~17):
```csharp
private TextBox txtKalibTestereCapi;  // KALDIRILACAK
```

#### 4b. VerileriYukle Kaldırma

Satır ~143:
```csharp
txtKalibTestereCapi.Text = _ayarlar.KalibrasyonTestereCapi.ToString();  // KALDIRILACAK
```

#### 4c. btnKaydet_Click Kaldırma

Satır ~211:
```csharp
_ayarlar.KalibrasyonTestereCapi = Oku(txtKalibTestereCapi);  // KALDIRILACAK
```

#### 4d. Pivot Hesaplayıcı Güncelleme

`GuncelTeorikZyiHesaplaVeGoster` metodunda (satır ~97-99):
```csharp
// MEVCUT:
double capInput = OkuGuvenli(txtCalibCap);
double ayarCapi = (_ayarlar != null) ? _ayarlar.TestereCapi : 350;
double cap = (capInput > 0) ? capInput : ayarCapi;
```

Bu kısım zaten doğru çalışıyor (`txtCalibCap` = mevcut testere çapı). Değiştirilmeyecek.

**Pivot hesap formülünün null kontrolü güncellemesi:**

```csharp
// MEVCUT (satır ~70):
if (lblCanliTeorikZ == null || txtCalibZ_Dik == null || txtCalibZ_Yatik == null ||
    txtPivot == null || txtKesimAcisi == null || txtCalibCap == null || txtManuelYatikZ == null)
    return;

// YENİ (txtKalibTestereCapi kontrolü olmadığından zaten doğru, değişiklik yok)
```

---

## 4. DEĞERE DOKUNULMAYACAK KONULAR

Bu değerlere/mantıklara **hiç dokunulmayacak:**

- `ManuelYatikZ` alanı VeriModelleri'nde ve UI'da **kalacak** — sadece Z'yi override ediyor, X'e etki kaldırılıyor
- `KalibrasyonTasKalinligi` ve ona bağlı taş kalınlığı X kompanzasyonu **korunuyor**
- `MotorMerkezOfseti` (Ofset_90, Ofset_180) ve uygulaması **korunuyor**
- Freze, evye, batarya tapası, dairesel evye mantığı **dokunulmayacak**
- Pnömatik, hız, güvenlik mesafesi ayarları **dokunulmayacak**
- Tüm dil/lokalizasyon (Dil.cs) — sadece `calib_saw_diameter` anahtarı artık kullanılmıyor ama silinmesine gerek yok
- `yaklasmaZ` opsiyonel iyileştirme: şimdilik dokunma, ayrıca test edilebilir

---

## 5. TEST PLANI

Kod değişikliği sonrasında şu sırayla doğrulama:

### Test 1 — Temel Kinematik Tutarlılık
- Bir taş için G-code üret
- teorikZ değerini not al
- Makineye yükle, taş 40mm sıfırlama yap
- Kafayı 46° yatırıp tahtayı kes: ekrandaki Z = teorikZ olmalı ✓

### Test 2 — Testere Değişimi
- Farklı çaplı testere tak (örn: 370 → 346)
- 40mm sıfırla
- G-code yeniden üret (TestereCapi güncellendi)
- Kesim ölçüsü = beklenen ölçü olmalı ✓
- teorikZ değeri değişmiş (yeni testere çapına göre) ama bu DOĞRU

### Test 3 — ManuelZ Sadece Z
- ManuelYatikZ = teorikZ + 5 gir
- G-code üret
- Z 5mm yukarıda → taşa daha sığ girecek (ölçüde kayma olmayacak!) ✓
- X'in değişmemesi bekleniyor

### Test 4 — Farklı Taş Kalınlığı
- Kalibrasyon taş: 20mm, test taş: 30mm
- `KalibrasyonTasKalinligi = 20`, `GercekKalinlik = 30`
- G-code X_Kaymasi daha büyük olmalı (kalın taş → daha içeri) ✓

---

## 6. ÖZET — YAPILACAK DEĞİŞİKLİK LİSTESİ

```
[ ] VeriModelleri.cs
    - MakineAyarlari'ndan: KalibrasyonTestereCapi property'si silinecek

[ ] KinematikHesaplayici.cs → OfsetleriHesapla metodu
    - kalibYaricap değişkeni kaldırılacak
    - toplamKolUzunluguZ kaldırılacak
    - tipZKaymasi için toplamKolUzunluguZ → toplamKolUzunlugu kullanılacak

[ ] KesimMotoru.cs → GCodeDosyasiOlustur (4 kenar × 45° blokları)
    - Sol 45: manuelZ_Farki + gercekXyOfset satırları kaldır, xyOfset doğrudan kullan
    - Ön 45: aynı
    - Sağ 45: aynı
    - Arka 45: aynı

[ ] KesimMotoru.cs → TekTezgahIslemleriOlustur (4 kenar × 45° blokları)
    - Sol 45: aynı
    - Ön 45: aynı
    - Sağ 45: aynı
    - Arka 45: aynı

[ ] KesimMotoru.cs → EvyeKesimleriniYap
    - Evye 45 bloku: aynı (manuelZ_Farki + gercekXyOfset kaldır)

[ ] AyarlarForm.cs
    - txtKalibTestereCapi değişken bildirimi kaldır
    - InitializeUI içindeki AddModernInput satırı kaldır
    - VerileriYukle içindeki txtKalibTestereCapi.Text satırı kaldır
    - btnKaydet_Click içindeki KalibrasyonTestereCapi = Oku(...) satırı kaldır
    - null kontrol satırında txtKalibTestereCapi varsa kaldır
```

---

## 7. ÖNEMLİ NOT — NEDEN KalibrasyonTestereCapi KALDIRILDI

Bu özellik önceki bir sohbette şu senaryo için eklenmişti:
> "Operatör sıfırlama yapmadan testere değiştirirse Z'nin bozulmasını önle"

**Ancak saha araştırması şunu ortaya koydu:**
- Operatör **her testere değişiminde** 40mm Z sıfırlama yapıyor
- Sıfırlama yeni bıçağın ucunu referans alarak koordinat sistemini yeniden kuruyor
- Bu durumda "eski bıçakta Z dondurma" gereksiz ve zararlı oluyor
- Eski bıçak için donuk Z → teorikZ hatalı → operatör ManuelZ giriyor → X bozuluyor

---

## 8. MANÜELYATIKZden X'İ AYIRMANIN MATEMATİK GEREKÇESİ

`teorikZ = zYatik` (kalibrasyon matematikten kanıtlı).

Eğer operatör `ManuelZ ≠ teorikZ` giriyorsa bunun iki olası sebebi var:
1. **Z referansı kayması** (testere değişimi + KalibrasyonTestereCapi hatası) → X zaten kinematikle doğru, ekstra X kompanzasyonu YANLIŞ
2. **Gerçek derinlik sapması** (örn: tahta ayarı değişti) → Bu durumda sadece Z değişmeli, X'e dokunulmamalı çünkü kesim açısı (45°) sabit

**İki durumda da ManuelZ → X kompanzasyonu yanlış.**

X'i doğru tutmanın yolu: `TestereCapi` ve `KalibrasyonTasKalinligi` alanlarını doğru girmek — kinematik formül zaten X'i doğru hesaplıyor.
