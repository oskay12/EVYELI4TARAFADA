# 🏭 CNC MERMER KESİM SİSTEMİ — Detaylı Proje Analizi

**Proje**: EVYELI4TARAFADA (4 Taraflı 45° Ada Evyeli Kesim)  
**Platform**: Windows Forms (.NET / C#)  
**Versiyon**: v2.0  
**Toplam Kod**: ~6,500+ satır, 16 kaynak dosya

---

## 📋 Proje Özeti

Bu proje, mermer/granit işleme atölyelerinde **CNC köprü kesim makinelerini** kontrol etmek için geliştirilmiş profesyonel bir **G-Code üretici yazılımdır**. Operatör, taş boyutlarını, kenar tiplerini, evye parametrelerini ve makine kalibrasyon değerlerini girerek otomatik G-Code dosyası üretir. Üretilen dosya doğrudan CNC makinesine aktarılarak kesim işlemi başlatılır.

---

## 🎯 OPERATÖRÜN YAPABİLECEKLERİ — Tam Özellik Listesi

---

### 1. 🔲 KENAR SEÇME — 4 Taraflı Bağımsız Kontrol

Her bir kenar (Sol, Ön, Sağ, Arka) birbirinden bağımsız olarak kontrol edilebilir.

**Özellikler:**

- **45° Açılı Kesim (Ada Kesim):** Her kenar için tek tıkla açılı kesim açılıp kapatılabilir
- **Düz Kesim (90°):** 45° kapalıysa otomatik olarak düz kesim uygulanır
- **Kenar İptali:** İstenmeyen herhangi bir kenar tamamen iptal edilebilir (hiç kesilmez)
- **Kesim Sırası:** Hangi kenarın kaçıncı sırada kesilmesi gerektiği 1-10 arası ayarlanır
- **Görsel Geri Bildirim:** 
  - Yeşil renk = Açılı Kesim aktif
  - Kırmızı renk = Düz Kesim aktif
  - Anlık renk değişimi ile sezgisel kontrol

**Kullanım Senaryosu:**
> Operatör Sol kenarı 45°, Ön kenarı düz, Sağ kenarı 45°, Arka kenarı tamamen iptal edebilir — her kombinasyon mümkündür.

---

### 2. 🧱 DAMAR TAKİBİ (Çıta / Bukmec Kesimi)

Mermer damar yönüne göre yapıştırılacak çıta parçasının kesilmesi için geliştirilmiş sistem.

**Özellikler:**

- **4 Kenar Bağımsız Çıta Seçimi:** Sol, Ön, Sağ, Arka kenarların her biri için ayrı ÇITA butonu
- **Otomatik Çift Paso Kesim:** Çıta aktif edildiğinde:
  1. Önce düz (90°) düzleme kesimi yapılır
  2. Sonra 45° açılı kesim yapılır
  3. İki paso tek seferde otomatik üretilir
- **Çıta Genişliği Ayarı:** Operatör istediği çıta genişliğini mm cinsinden ana ekrandan girebilir
- **Çıta Ara Boşluğu:** Ayarlardan çıta ile ana parça arasındaki tolerans mesafesi belirlenir
- **Dikey Toggle Butonlar:** Sol ve sağ kenardaki çıta butonları dikey döndürülmüş tasarımla (RotatedCheckBox) sezgisel kullanım sağlar

**Teknik Not:**
> Çıta kesimi her zaman ilgili kenarın 45° ana kesiminden ÖNCE yapılır. Sıra: Düz düzleme → 45° açılı çıta → 45° ana kenar kesimi.

---

### 3. 🔧 GELİŞMİŞ EVYE YERLEŞTİRME — 4 Farklı Evye Tipi

Program 4 farklı evye tipi destekler ve her biri farklı kesim yöntemiyle üretilir.

#### 3.1 Evye Tipleri

| Tip | Görsel | Kesim Yöntemi | Gereksinim |
|-----|--------|---------------|------------|
| **Radiuslu** | Köşeleri yuvarlak evye | Testere ile 4 düz kenar + Freze ile 4 köşe radius patlatma | Freze modu AKTİF olmalı |
| **Köşe 45°** | 4 kenarı 45° açılı evye | Her 4 kenar testere ile 45° yatık kesim | — |
| **Düz** | Standart dikdörtgen evye | Testere ile 4 düz kenar kesimi | — |
| **Batarya Tapası** | Dairesel freze deliği | Freze ile 360° tam daire kesim (musluk deliği) | Freze modu AKTİF olmalı |

#### 3.2 Evye Konumlandırma Sistemi

- **Ölçü Noktası Seçimi:**
  - `📏 Evye Kenarı`: Ölçü evyenin en yakın kenarına göre alınır
  - `✚ Evye Merkezi`: Ölçü evyenin merkezine göre alınır

- **X Ölçü Yönü:**
  - `◀ Soldan`: Taşın sol kenarından ölçülür
  - `Sağdan ▶`: Taşın sağ kenarından ölçülür

- **Y Ölçü Yönü:**
  - `▲ Arkadan (Üst)`: Taşın arka kenarından ölçülür
  - `▼ Önden (Alt)`: Taşın ön kenarından ölçülür

#### 3.3 Ek Evye Özellikleri

- **Çoklu Evye:** Aynı taş üzerine birden fazla evye eklenebilir
- **Evye Düzenleme:** Eklenen evyeler tekrar açılıp düzenlenebilir
- **Evye Silme:** İstenmeyen evyeler listeden silinebilir
- **Çökertme Ayarı:** Radiuslu evyelerde çökertme genişliği ve derinliği girilir
  - Freze ile spiral şekilde kademe kademe çökertme yapılır
- **Canlı 2D Önizleme:** Evye eklerken taş üzerinde gerçek zamanlı konum gösterimi
  - Mevcut evyeler turuncu, yeni evye yeşil kesikli çizgiyle gösterilir

#### 3.4 Batarya Tapası Konumlandırma

Batarya tapası evyeye bağlı olarak konumlandırılır:

- **Bağlı Evye Seçimi:** Hangi evyeye göre konumlandırılacağı seçilir
- **X Pozisyonu:**
  - `⊕ Evye Merkezinde`: Evyenin tam ortasında
  - `◀ Soldan`: Evyenin sol kenarından X mesafe uzaklıkta
  - `Sağdan ▶`: Evyenin sağ kenarından X mesafe uzaklıkta
- **Y Mesafesi:** Evyenin arka (üst) kenarından ne kadar yukarıda olduğu
- **Yakınlaştırılmış Önizleme:** Batarya tapası modunda evyenin üst yarısı ve delik büyütülerek gösterilir

---

### 4. 📐 PLAKA YERLEŞTİRME — Sürüklenebilir Önizleme

Taş plakasını CNC tablası üzerinde görsel olarak konumlandırma sistemi.

**Kontrol Yöntemleri:**

| Yöntem | İşlem |
|--------|-------|
| **Fare Sürükleme** | Sol tuş basılı → plakayı tablada sürükle |
| **Ok Tuşları** | 1mm hassasiyetle öteleme (sol, sağ, yukarı, aşağı) |
| **M Tuşu** | Hassas öteleme popup'ı — mm cinsinden X,Y girilebilir |
| **Scroll Tekerleği** | ±1° açılı döndürme |
| **R Tuşu** | Hassas açı girişi popup'ı — derece cinsinden girilir |
| **Enter** | Onay ve devam |
| **Escape** | İptal |

**Teknik Özellikler:**

- **Tabla Boyutu:** CNC tablasının en ve boy değerleri elle girilebilir (varsayılan 3200×2100mm)
- **Otomatik Tabla Boyutu:** Tüm plakaların kapladığı alana göre otomatik hesaplanır
- **Ofset Girişi:** X ve Y ofset değerleri manuel girilebilir
- **Döndürme Açısı:** -360° ile +360° arası, 0.001° hassasiyetle
- **Döndürme Merkezi Seçimi:**
  - Plaka Merkezi
  - Sol-Arka Köşe (orijin)
  - Sıfır Noktası (makine orijin)
- **Sığma Kontrolü:** Plaka tablaya sığmıyorsa uyarı verilir
- **Önceki Plakaların Görünümü:** Çoklu tezgah modunda daha önce yerleştirilen plakalar yarı-saydam gösterilir

---

### 5. 📋 ÇOKLU TEZGAH KESİMİ

Tek seferde birden fazla tezgah parçası için G-Code üretme sistemi.

**Özellikler:**

- **Sınırsız Tezgah Ekleme:** İstenen sayıda tezgah parçası oluşturulabilir
- **Bağımsız Parametreler:** Her tezgah kendi boyut, kalınlık, kenar tipi, çıta ve evye ayarlarına sahiptir
- **İsim Verme:** Her tezgaha açıklayıcı isim verilebilir (ör: "Mutfak Sol", "Banyo")
- **Global Sıralama:** Tezgahlar arası kesim sırası ▲/▼ butonlarıyla ayarlanır
- **Ayrı Yerleştirme:** Her tezgah tablaya bağımsız yerleştirilir
  - Diğer plakalar önizlemede yarı-saydam görünür, çakışma engellenir
- **Ayrı Kesim Sırası:** Her tezgah için kenar kesim sırası bağımsız belirlenir
- **Tek G-Code Dosyası:** Tüm tezgahlar tek bir G-Code dosyasında birleştirilir
  - Tezgahlar arası güvenlik yüksekliğine çıkılır
  - Her tezgah bilgi yorumu ile ayrılır
- **Durum Takibi:** Her tezgahın yerleştirme ve sıra durumu ✅/❌ ile görüntülenir
- **ListView Detay:** Sıra, Ad, Boyut, Kalınlık, Evye sayısı, Yerleştirme durumu, Kesim sırası bilgileri listelenir

---

### 6. 🔄 TEZGAH AÇILI YERLEŞTİRME

Plakayı CNC tablasında herhangi bir açıyla konumlandırma sistemi.

**Özellikler:**

- **Serbest Açılı Döndürme:** -360° ile +360° arası herhangi bir açıyla yerleştirilebilir
- **3 Farklı Merkez Noktası:** 
  - Plaka Merkezi: Plaka kendi merkezinde döner
  - Sol-Arka Köşe: Orijin noktasında döner
  - Sıfır Noktası: Makine orijininde döner
- **Koordinat Dönüşüm Matrisi:** G-Code'daki TÜM X,Y noktaları sin/cos matrisiyle otomatik dönüştürülür
- **C Ekseni Telafisi:** Testere yönü (C ekseni) de döndürme açısına göre otomatik telafi edilir
- **Tek Eksen → Çift Eksen:** Döndürme aktifken tek eksenli hareket bile X+Y olarak çıktılanır (geometrik doğruluk için)

### 9. 📁 KESİM GEÇMİŞİ

Önceki kesim parametrelerini saklama ve geri yükleme sistemi.

**Özellikler:**

- **Son 10 Kayıt Saklama:** Her kesim otomatik kaydedilir
- **Tam Parametre Geri Yükleme:** Geçmişten bir kesim seçilince tüm değerler yüklenir:
  - Taş boyutları (En, Boy, Kalınlık)
  - Testere payı ve Z mesafesi
  - Çıta genişliği
  - 4 kenar 45° durumları
  - 4 kenar çıta durumları
  - Tüm evye bilgileri
- **G-Code Arşivi:** Her kesimin G-Code dosyası `KesimGecmisi/` klasöründe saklanır
- **Akıllı Dosya Adlandırma:** `600x400_K20_20260409_143522.txt` formatı
- **Otomatik Temizleme:** 10'dan fazla kayıt birikince en eskileri silinir
- **JSON Tabanlı:** Kayıtlar `gecmis.json` dosyasında tutulur

---

### 10. 🖥️ KULLANICI DENEYİMİ ÖZELLİKLERİ

| Özellik | Açıklama |
|---------|----------|
| **Modern Koyu Tema** | Tüm formlar karanlık arka plan, neon renklerle tasarlanmış |
| **Animasyonlu Açılış** | Gradient arka plan animasyonu (50ms yenileme) |
| **Çerçevesiz Pencere** | Başlangıç formu borderless, üst bar ile sürüklenebilir |
| **Touch-Friendly** | Büyük butonlar, dokunmatik ekrana uygun boyutlar |
| **RotatedLabel / RotatedCheckBox** | Dikey kenarlar için döndürülmüş etiket ve checkbox kontrolları |
| **Canlı Önizleme** | Evye eklerken ve plaka yerleştirirken gerçek zamanlı 2D çizim |
| **Renk Kodlu Geri Bildirim** | Yeşil=aktif, Kırmızı=pasif, Mavi=seçili, Turuncu=evye |
| **Kültür Bağımsız Sayı** | Nokta ve virgül ayrımı otomatik (Türkçe/İngilizce uyumlu) |

---
 
 
## 📊 KESİM İŞ AKIŞI

### Tekli Mod İş Akışı

```
1. Programı başlat → Başlangıç Formu açılır
2. "TEKLİ KESİM" kartına tıkla → Ana ekran (Form1) açılır
3. Taş boyutlarını gir:
   - En (X), Boy (Y), Gerçek Kalınlık
   - Testere Payı, Z Referans Mesafesi
4. Her 4 kenar için seç:
   - 45° Açılı mı, Düz mü?
   - Çıta (damar takibi) gerekli mi?
   - Çıta genişliğini gir
5. Evye gerekiyorsa:
   - "Evye Yönet" butonuna bas
   - Evye tipi seç (Radiuslu / Köşe45 / Düz / Batarya)
   - Boyut ve konum gir
   - Canlı önizlemede doğrula
   - Birden fazla evye eklenebilir
6. Hız parametrelerini kontrol et/güncelle:
   - Testere devri, İlerleme hızı, Dalma hızı
7. Kaçıklık düzeltmeleri (opsiyonel):
   - Z Kaçıklığı, XY Kaçıklığı, Kenar bazlı kaçıklıklar
8. "G-CODE OLUŞTUR" butonuna bas
9. YERLEŞTİRME ÖNİZLEME açılır:
   - Plakayı tablada sürükle/döndür/konumlandır
   - ONAYLA
10. KESİM SIRASI formu açılır:
    - Hangi kenar kaçıncı sırada kesilsin?
    - İstenen kenarları iptal et
    - ONAYLA VE KESİME BAŞLA
11. G-Code üretilir → "GELİSİMOTOMASYON.txt" dosyasına yazılır
12. Geçmişe kaydedilir
13. Program kapanır
14. CNC makinesini başlat
```

### Çoklu Mod İş Akışı

```
1. Başlangıç Formu → "ÇOKLU KESİM" kartı
2. Çoklu Tezgah Listesi açılır
3. Her tezgah için:
   a. "➕ Tezgah Oluştur" → Boyut, kenar, çıta, evye parametreleri gir
   b. "🎯 Tablaya Yerleştir" → Plakayı konumlandır
   c. "📋 Kesim Sırası Belirle" → Kenar sırasını ayarla
4. Tezgahları ▲/▼ butonlarıyla sırala
5. "✅ ONAYLA VE G-CODE OLUŞTUR" → Tek dosya üretilir
6. Her tezgah bilgi yorumlarıyla ayrılır
7. CNC makinesini başlat
```

---

## 📝 HIZLI REFERANS TABLOSU

| İşlem | Nasıl Yapılır |
|-------|---------------|
| 45° açılı kesim aç | Kenar butonuna tıkla (yeşil = açılı) |
| Düz kesim yap | Kenar butonuna tıkla (kırmızı = düz) |
| Çıta (damar) ekle | Kenardaki "ÇITA" butonuna tıkla (mavi = aktif) |
| Evye ekle | "Evye Yönet" butonu → tip seç → boyut/konum gir |
| Batarya tapası ekle | Evye yönet → Batarya Tapası tipi → evyeye bağla |
| Plaka döndür | Yerleştirmede scroll veya R tuşu |
| Plaka ötetle | Yerleştirmede sürükle veya M tuşu |
| Kesim sırası değiştir | Sıra formunda +/- butonları |
| Kenar iptal et | Sıra formunda kenar satırına tıkla (KAPALI) |
| Geçmişten yükle | 📁 butonu → kayıt seç |
| Ayarlara gir | Şifre: 1234 |
| Freze modu aç | CTRL+SHIFT+ALT+2 |
| Freze modu kapa | CTRL+SHIFT+ALT+1 |
| Ayarları yedekle | Ayarlar → 📥 Dışa Aktar |
| Ayarları geri yükle | Ayarlar → 📤 İçe Aktar |
