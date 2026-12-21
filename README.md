# Stayora — İstanbul Konaklama Platformu

M&Y Akademi 12. dönem **Stayora Case** projesi. İstanbul'daki evlerin listelendiği, ziyaretçilerin filtreleyip rezervasyon talebi bırakabildiği, yöneticinin konaklama, rezervasyon, müşteri ve yorumları yönettiği Airbnb benzeri bir platform.

- **Şehir:** İstanbul (8 semt)
- **Diller:** Türkçe (varsayılan), İngilizce, Almanca
- **AI sağlayıcısı:** Google Gemini (ücretsiz katman yeterli)

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Web | ASP.NET Core MVC (.NET 10) |
| Veritabanı | MongoDB + `MongoDB.Driver` 3.x (LINQ, aggregation, index) |
| Nesne eşleme | AutoMapper |
| Mimari | Entity → DTO → Service (interface + concrete) → Controller → View, Dependency Injection |
| Çoklu dil | `IStringLocalizer`, `.resx` kaynakları, cookie ile kalıcı dil seçimi |
| Yapay zekâ | Google Gemini REST API (`HttpClient`, ayrı `IAiService` katmanı) |
| Kimlik doğrulama | Cookie authentication, şifreler `PasswordHasher` ile hash'lenir |
| Grafik / harita | Chart.js, Leaflet + OpenStreetMap |

## Kurulum

1. **Gereksinimler:** .NET 10 SDK ve yerelde çalışan MongoDB (`mongodb://localhost:27017`).
2. Bağlantı ayarı `appsettings.json` → `MongoDbSettings` altındadır. Veritabanı adı: `MYAcademyAirbnbDb`.
3. Projeyi çalıştırın:
   ```bash
   dotnet run
   ```
4. **Örnek veri otomatik yüklenir.** Uygulama ilk açılışta `Houses` koleksiyonu boşsa 192 kayıtlık İstanbul verisini ekler ve index'leri oluşturur.
   > Veritabanınızda daha önceden test kayıtları varsa örnek veri **eklenmez**. Bu durumda ya `MYAcademyAirbnbDb` veritabanını silip uygulamayı yeniden başlatın ya da panelde **Ayarlar → Örnek veriyi yeniden yükle** adımını kullanın (onay için `EVET` yazılır).
5. **Yönetim paneli:** `/Account/Login`
   - Kullanıcı adı: `admin`
   - Şifre: `Stayora123!` (ilk girişten sonra **Ayarlar → Şifre değiştir** ile değiştirin)

### Gizli anahtarlar (repoya yazılmaz)

API anahtarı ve SMTP şifresi `appsettings.json` içinde boş bırakılmıştır. Proje `UserSecretsId` içerir; değerleri şu şekilde verin:

```bash
# Gemini API anahtarı: https://aistudio.google.com/apikey adresinden ücretsiz alınır
dotnet user-secrets set "AiSettings:ApiKey" "<GEMINI_API_KEY>"

# İsteğe bağlı: onay e-postaları için SMTP
dotnet user-secrets set "EmailSettings:Host" "smtp.gmail.com"
dotnet user-secrets set "EmailSettings:UserName" "<e-posta>"
dotnet user-secrets set "EmailSettings:Password" "<uygulama şifresi>"
dotnet user-secrets set "EmailSettings:FromAddress" "<e-posta>"
```

Model adı `appsettings.json` → `AiSettings:Model` alanındadır (varsayılan `gemini-3.5-flash-lite`). Anahtar girilmezse AI butonları pasif görünür, **diğer tüm modüller normal çalışır**.

## Koleksiyonlar ve ilişkiler

| Koleksiyon | Örnek kayıt | Açıklama |
|---|---|---|
| Categories | 6 | Şehir Dairesi, Tarihi Ev, Boğaz Manzaralı, Lüks Villa, Loft & Stüdyo, Aile Evi |
| Districts | 8 | Beyoğlu, Kadıköy, Beşiktaş, Sultanahmet, Üsküdar, Sarıyer, Nişantaşı, Balat (koordinatlı) |
| Amenities | 12 | Wi-Fi, mutfak, klima, havuz, otopark… |
| Houses | 25 | Fiyat, kapasite, oda/yatak/banyo, görseller, olanaklar, koordinat, TR/EN/DE başlık-açıklama |
| AppUsers | 30 | Müşteriler (iletişim, ülke, kayıt tarihi, durum) |
| Reservations | 50 | Geçmiş, devam eden ve gelecek; tüm durumlar; tarih çakışması olmadan üretilir |
| Reviews | 60 | Tamamlanan konaklamalara bağlı; onaylı, bekleyen, reddedilen ve gizli yorumlar |
| Admins | 1 | Yönetici hesabı (şifre hash'li) |

```mermaid
erDiagram
    Categories ||--o{ Houses : "CategoryId"
    Districts  ||--o{ Houses : "DistrictId"
    Amenities  }o--o{ Houses : "AmenityIds[]"
    Houses     ||--o{ Reservations : "HouseId"
    AppUsers   ||--o{ Reservations : "AppUserId"
    Houses     ||--o{ Reviews : "HouseId"
    AppUsers   ||--o{ Reviews : "AppUserId"
```

İlişkiler **referans (Id)** ile kurulur. Ekranlarda Id yerine her zaman ad gösterilir. Geçersiz ya da silinmiş bir referans uygulamayı çökertmez; "Bilinmeyen konaklama / müşteri" olarak gösterilir.

### İlişkisel sorgular (5'ten fazla)

1. **Yorum → Müşteri + Konaklama:** yorum listesinde müşteri adı, ülkesi ve konaklama başlığı (`ReviewService.EnrichAsync`)
2. **Konaklama → Kategori + Bölge + Olanaklar:** ad listeleri, ortalama puan, yorum ve rezervasyon sayısı (`HouseService.EnrichAsync`)
3. **Rezervasyon → Konaklama (+ Bölge) + Müşteri** (`ReservationService.GetAllWithDetailsAsync`)
4. **Müşteri → Rezervasyonlar:** rezervasyon sayısı, toplam harcama, son konaklama ve dinamik segment (`$group`)
5. **Bölge → Konaklamalar + Rezervasyonlar:** ev sayısı, ortalama fiyat, toplam gelir (`$group`)
6. **Kategori → Konaklama sayısı**, **Dashboard:** bölgelere göre gelir, en çok kazandıran evler

## İş kuralları

- **Tarih kontrolü:** çıkış > giriş; bekleyen/onaylı rezervasyon geçmiş tarihli olamaz; en fazla 90 gece.
- **Kapasite kontrolü:** kişi sayısı evin kapasitesini aşamaz.
- **Çakışma kontrolü:** `mevcut.Giriş < yeni.Çıkış && mevcut.Çıkış > yeni.Giriş` (iptaller hariç). Çıkış günü bir sonraki misafirin giriş günü olabilir.
- **Fiyat:** gece sayısı × gecelik fiyat. Gecelik fiyat rezervasyon anında kayda yazılır; evin fiyatı sonradan değişse de eski rezervasyon tutarı korunur.
- **Durumlar:** Beklemede, Onaylandı, Tamamlandı, İptal Edildi. İptaller doluluk ve gelir hesabına girmez.
- **Silme güvenliği:** konaklaması olan kategori/bölge, rezervasyonu olan müşteri silinmez (pasif yapılması önerilir); rezervasyonu olan ev silinmek yerine yayından kaldırılır; silinen olanak evlerden de çıkarılır.
- **Pasif kayıtlar:** sitede görünmez; pasif müşteriye yeni rezervasyon açılamaz.

## Yönetim paneli

- **Dashboard:** 12 dinamik istatistik (aylık gelir, doluluk, iptal oranı, beklenen gelir, VIP sayısı…), 3 grafik (aylık gelir, rezervasyon durumları, bölgelere göre gelir), puan dağılımı, yaklaşan 7 gün, en çok kazandıran evler, AI yönetim raporu
- **Konaklamalar:** CRUD, yayınla/yayından kaldır, öne çıkar, çoklu görsel, olanak seçimi, haritadan konum seçme, AI açıklama üretimi, EN/DE çeviri alanları
- **Kategoriler / Bölgeler / Olanaklar:** CRUD, aktif/pasif, vitrin; bölge listesinde ev sayısı, ortalama fiyat ve gelir
- **Rezervasyonlar:** filtreli liste, detay, oluşturma/düzenleme (anlık ücret hesabı), durum ve ödeme yönetimi, **takvim** (giriş/çıkışlar, durumlar, günlük doluluk), **Excel'e aktar**
- **Müşteriler:** iletişim, ülke, kayıt tarihi, durum, rezervasyon sayısı, toplam harcama, son konaklama, dinamik segment (Yeni / Standart / Sadık / VIP), müşteri detay sayfası
- **Değerlendirmeler:** müşteri ve konaklama adıyla liste, onayla/reddet/gizle, puan dağılımı, olumlu oran, son 30 gün istatistikleri, AI yorum analizi
- **Ayarlar:** şifre değiştirme, AI bağlantı durumu, örnek veriyi yeniden yükleme

Panelin tamamı `[Authorize]` ile korunur (global filtre); ziyaretçi sayfaları `[AllowAnonymous]`.

## Ziyaretçi arayüzü

- **Ana sayfa:** arama çubuğu, popüler semtler, kategoriler, öne çıkan konaklamalar, misafir yorumları, AI asistan tanıtımı
- **Konaklamalar:** semt, kategori, fiyat aralığı, kişi sayısı, tarih (dolu evler elenir), minimum puan ve olanak filtreleri; fiyat, puan ve tarihe göre sıralama; sayfalama
- **Detay:** galeri (büyütülebilir), açıklama, olanaklar, semt bilgisi, harita, puan dağılımı ve yorumlar, benzer konaklamalar, tarihe göre anlık fiyat hesabı, dolu tarihler
- **Üyeliksiz rezervasyon talebi:** ad, e-posta ve tarihlerle talep bırakılır; panelde "Beklemede" olarak düşer

## Yapay zekâ senaryoları

AI katmanı `Services/Abstract/IAiService.cs` ve `Services/Concrete/GeminiAiService.cs` içindedir. Hata, zaman aşımı veya kota dolması durumunda kullanıcıya anlaşılır bir mesaj gösterilir, uygulama çökmez.

| # | Senaryo | Nerede | AI'a giden veri |
|---|---|---|---|
| 1 | **Konaklama asistanı:** doğal dildeki isteği kriterlere çevirir, MongoDB'de gerçek ilanları arar, sonuçları açıklar | `/Assistant` | Ziyaretçinin isteği + ilan özetleri |
| 2 | **Yorum analizi:** duygu oranı, güçlü yönler, şikâyetler, öneriler | Panel → Değerlendirmeler → AI Yorum Analizi | Sadece puan + yorum metni (isim yok) |
| 3 | **İçerik üretimi:** ev özelliklerinden açıklama üretir; metin forma yazılır, admin düzenleyip kaydederek onaylar | Konaklama formu | Ev özellikleri |
| 4 | **Yönetim raporu:** istatistiklerden performans özeti ve öneriler | Dashboard | Sadece toplu sayılar |
| + | **AI çeviri (bonus):** Türkçe içeriği EN/DE alanlarına çevirir | Konaklama, kategori, bölge, olanak formları | Çevrilecek metin |

## Çoklu dil

- Arayüz metinleri `Resources/Localization/SharedResource.en.resx` ve `SharedResource.de.resx` dosyalarındadır. Anahtar olarak Türkçe metin kullanıldığı için Türkçe ayrı bir dosyaya ihtiyaç duymaz.
- Menüler, butonlar, formlar, filtreler, doğrulama mesajları (DataAnnotations + model binding), bildirimler ve enum adları çevrilir.
- **Veritabanı içeriği** (ev başlığı/açıklaması, kategori, bölge, olanak adları) `TitleTranslations`, `NameTranslations` gibi sözlük alanlarında saklanır; çeviri yoksa Türkçe metin gösterilir.
- Dil seçimi cookie'ye yazılır ve sayfalar arasında korunur (`?culture=en` ile de değiştirilebilir).

## Bonuslar

- 🗺️ **Harita:** detay sayfasında konum, admin formunda haritadan konum seçme (Leaflet + OpenStreetMap)
- 📊 **Excel raporu:** rezervasyon listesi filtreleriyle `.xlsx` olarak indirilir
- ✉️ **Onay e-postası:** rezervasyon onaylandığında müşteriye e-posta (SMTP ayarlıysa)
- 🌐 **AI çeviri:** içerik formlarında tek tıkla EN/DE çeviri
- ⚡ **Mongo index & aggregation:** ev, rezervasyon, yorum ve kullanıcı koleksiyonlarında index'ler (`DataSeeder.EnsureIndexesAsync`); istatistikler `$group`/`$match` ile veritabanında hesaplanır

## Ekran görüntüleri

Ekran görüntüleri `docs/screenshots/` klasörüne eklenecektir:

1. Ana sayfa (hero + popüler semtler)
2. Konaklama listesi ve filtreler
3. Konaklama detayı (galeri, fiyat hesabı, harita)
4. AI konaklama asistanı
5. Dil değişimi (EN veya DE)
6. Admin giriş sayfası
7. Dashboard (istatistikler ve grafikler)
8. Rezervasyon listesi
9. Rezervasyon takvimi
10. Konaklama formu (AI açıklama + çeviriler)
11. Müşteri listesi (segmentler)
12. Değerlendirmeler + AI yorum analizi

## Proje yapısı

```
Controllers/      MVC controller'ları (admin + ziyaretçi)
Data/             MongoContext, örnek veri ve index'ler (DataSeeder)
Dtos/             Create / Update / Result / GetById DTO'ları
Entities/         MongoDB dokümanları
Enums/            Rezervasyon, ödeme, yorum durumu, müşteri segmenti
Helpers/          İkonlar ve görünüm yardımcıları
Infrastructure/   Kültürden bağımsız sayı model binder'ı
Localization/     SharedResource ve çeviri yardımcıları
Mapping/          AutoMapper profili
Resources/        .resx çeviri dosyaları
Services/         İş kuralları (Abstract = interface, Concrete = uygulama)
Settings/         appsettings bölümleri için ayar sınıfları
Views/            Razor görünümleri
```
