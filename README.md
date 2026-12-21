<div align="center">

# 🏠 Stayora

**İstanbul'un en güzel semtlerinde konaklama: MongoDB ve yapay zekâ destekli bir konaklama platformu**

Semt semt keşfet, tarihe ve bütçeye göre filtrele, üye olmadan rezervasyon talebi bırak.<br>
Yönetim panelinden konaklamaları, rezervasyonları, müşterileri ve yorumları tek yerden yönet.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-5C2D91?style=flat-square&logo=dotnet&logoColor=white)
![MongoDB](https://img.shields.io/badge/MongoDB-Driver_3-47A248?style=flat-square&logo=mongodb&logoColor=white)
![AutoMapper](https://img.shields.io/badge/AutoMapper-13-BE1E2D?style=flat-square)
![Gemini](https://img.shields.io/badge/Google_Gemini-AI-8E75B2?style=flat-square&logo=googlegemini&logoColor=white)
![Chart.js](https://img.shields.io/badge/Chart.js-4-FF6384?style=flat-square&logo=chartdotjs&logoColor=white)
![Leaflet](https://img.shields.io/badge/Leaflet-Harita-199900?style=flat-square&logo=leaflet&logoColor=white)

[Ekran Görüntüleri](#-ekran-görüntüleri) •
[Özellikler](#-özellikler) •
[Hızlı Başlangıç](#-hızlı-başlangıç) •
[Veri Modeli](#️-veri-modeli) •
[Yapay Zekâ](#-yapay-zekâ) •
[Proje Yapısı](#-proje-yapısı)

<sub>M&Y Yazılım Eğitim Akademi · 12. Dönem · 3. Proje (Stayora Case)</sub>

</div>

---

## 📖 Proje Hakkında

Stayora, **M&Y Academy 12. Dönem Bootcamp** kapsamında geliştirilmiş, Airbnb benzeri bir konaklama platformudur.
Platformda **İstanbul**'un 8 semtindeki evler listelenir. Ziyaretçiler evleri semte, tarihe, bütçeye ve olanaklara göre arayabilir,
fiyatı anında hesaplatıp **üye olmadan** rezervasyon talebi bırakabilir.

Veriler **MongoDB**'de tutulur. Yapay zekâ tarafında **Google Gemini** ile konaklama asistanı, yorum analizi,
içerik üretimi ve yönetim raporu çalışır. Arayüz **Türkçe, İngilizce ve Almanca** olarak kullanılabilir.

---

## 📸 Ekran Görüntüleri

<table>
<tr>
<td width="50%" align="center">
<b>🏠 Ana Sayfa</b><br><br>
<img src="docs/screenshots/01-ana-sayfa.png" alt="Ana sayfa" width="100%">
</td>
<td width="50%" align="center">
<b>🔎 Konaklamalar ve Filtreler</b><br><br>
<img src="docs/screenshots/02-konaklamalar.png" alt="Konaklama listesi ve filtreler" width="100%">
</td>
</tr>
<tr>
<td width="50%" align="center">
<b>🛏️ Konaklama Detayı</b><br><br>
<img src="docs/screenshots/03-konaklama-detay.png" alt="Konaklama detayı" width="100%">
</td>
<td width="50%" align="center">
<b>✨ AI Konaklama Asistanı</b><br><br>
<img src="docs/screenshots/04-ai-asistan.png" alt="AI asistan" width="100%">
</td>
</tr>
<tr>
<td width="50%" align="center">
<b>🌐 Çoklu Dil (EN / DE)</b><br><br>
<img src="docs/screenshots/05-coklu-dil.png" alt="İngilizce veya Almanca arayüz" width="100%">
</td>
<td width="50%" align="center">
<b>🔑 Yönetici Girişi</b><br><br>
<img src="docs/screenshots/06-giris.png" alt="Admin giriş sayfası" width="100%">
</td>
</tr>
<tr>
<td width="50%" align="center">
<b>📊 Dashboard</b><br><br>
<img src="docs/screenshots/07-dashboard.png" alt="Dashboard" width="100%">
</td>
<td width="50%" align="center">
<b>📋 Rezervasyonlar</b><br><br>
<img src="docs/screenshots/08-rezervasyonlar.png" alt="Rezervasyon listesi" width="100%">
</td>
</tr>
<tr>
<td width="50%" align="center">
<b>📅 Rezervasyon Takvimi</b><br><br>
<img src="docs/screenshots/09-takvim.png" alt="Rezervasyon takvimi" width="100%">
</td>
<td width="50%" align="center">
<b>📝 Konaklama Formu (AI Açıklama)</b><br><br>
<img src="docs/screenshots/10-konaklama-formu.png" alt="Konaklama formu" width="100%">
</td>
</tr>
<tr>
<td width="50%" align="center">
<b>👥 Müşteriler ve Segmentler</b><br><br>
<img src="docs/screenshots/11-musteriler.png" alt="Müşteri listesi" width="100%">
</td>
<td width="50%" align="center">
<b>⭐ AI Yorum Analizi</b><br><br>
<img src="docs/screenshots/12-yorum-analizi.png" alt="AI yorum analizi" width="100%">
</td>
</tr>
</table>

---

## ✨ Özellikler

<table>
<tr>
<td width="50%" valign="top">

### 🌍 Ziyaretçi Arayüzü
- Ana sayfada arama çubuğu, **popüler semtler**, kategoriler, öne çıkanlar ve misafir yorumları
- Semt, kategori, **fiyat aralığı**, kişi sayısı, **tarih**, puan ve olanak filtreleri
- Fiyata, puana ve tarihe göre sıralama, sayfalama
- Detay sayfasında galeri, olanaklar, **harita**, puan dağılımı ve benzer evler
- Tarih seçince **anlık fiyat hesabı**, dolu tarihlerin listesi
- **Üye olmadan** rezervasyon talebi

</td>
<td width="50%" valign="top">

### 📅 Rezervasyon Yönetimi
- Beklemede, Onaylandı, Tamamlandı, İptal Edildi durumları ve ödeme durumu
- **Tarih, kapasite ve çakışma** kontrolü
- Gece sayısı × gecelik fiyat ile otomatik hesap
- Rezervasyon anındaki fiyat korunur, ev fiyatı değişse de eski tutar değişmez
- İptaller doluluğa ve gelire dahil edilmez
- **Takvim** görünümü ve yaklaşan 7 gün
- Filtreli listeyi **Excel'e aktarma**

</td>
</tr>
<tr>
<td width="50%" valign="top">

### 🏘️ Konaklama Yönetimi
- Konaklama CRUD: yayınla / yayından kaldır, **öne çıkar**
- Çoklu görsel, olanak seçimi, **haritadan konum seçme**
- Kategori, bölge ve olanak CRUD, aktif / pasif
- Bölge listesinde **ev sayısı, ortalama fiyat ve gelir**
- Kullanılan kayıtlar silinemez, pasif yapılır

</td>
<td width="50%" valign="top">

### 📊 Dashboard ve Müşteriler
- **12 dinamik istatistik** ve **3 grafik** (aylık gelir, durumlar, bölge geliri)
- Doluluk oranı, iptal oranı, beklenen gelir, en çok kazandıran evler
- Müşteri başına rezervasyon sayısı, toplam harcama, son konaklama
- Dinamik segmentler: **Yeni, Standart, Sadık, VIP**
- Yorum onaylama / gizleme, puan dağılımı, olumlu oran, son 30 gün

</td>
</tr>
</table>

---

## 🚀 Hızlı Başlangıç

### Gereksinimler

| Araç | Sürüm |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.0 |
| [MongoDB](https://www.mongodb.com/try/download/community) | Yerelde çalışan sunucu (`localhost:27017`) |
| Visual Studio 2022+ | *(önerilir)* |
| Google Gemini API anahtarı | *(AI özellikleri için, ücretsiz)* |

### 1️⃣ Projeyi indir

```bash
git clone https://github.com/dcanylmz/MYAcademy_AirBnB.git
cd MYAcademy_AirBnB
```

### 2️⃣ Veritabanı

Bağlantı ayarı `appsettings.json` → `MongoDbSettings` altındadır. Veritabanı adı `MYAcademyAirbnbDb`'dir.

> 💡 Uygulama ilk açıldığında `Houses` koleksiyonu boşsa **192 kayıtlık İstanbul örnek verisi** ve index'ler otomatik oluşturulur.
> Veritabanında eski kayıtlar varsa örnek veri eklenmez. Bu durumda veritabanını silip uygulamayı yeniden başlat
> ya da panelde **Ayarlar → Örnek veriyi yeniden yükle** adımını kullan.

### 3️⃣ Gemini API anahtarını gir

1. [Google AI Studio](https://aistudio.google.com/apikey) sayfasından ücretsiz bir anahtar oluştur
2. Anahtarı **User Secrets**'a kaydet (kodun içine veya repoya **yazma**):

```powershell
dotnet user-secrets set "AiSettings:ApiKey" "anahtarin"
```

<details>
<summary>Visual Studio ile yapmak istersen</summary>

<br>

Solution Explorer → projeye sağ tıkla → **Manage User Secrets** → şunu yapıştır:

```json
{
  "AiSettings": {
    "ApiKey": "anahtarin"
  }
}
```

</details>

<details>
<summary>İsteğe bağlı: onay e-postaları için SMTP</summary>

<br>

```json
{
  "EmailSettings": {
    "Host": "smtp.gmail.com",
    "UserName": "adresin@gmail.com",
    "Password": "uygulama-sifren",
    "FromAddress": "adresin@gmail.com"
  }
}
```

</details>

> AI anahtarı girilmezse AI butonları pasif görünür. **Diğer tüm modüller normal çalışır.**

### 4️⃣ Çalıştır

```bash
dotnet run
```

| Alan | Adres |
|---|---|
| 🌐 Site | `/` |
| 🛠️ Yönetim paneli | `/Account/Login` |
| 👤 Kullanıcı adı | `admin` |
| 🔑 Şifre | `Stayora123!` *(ilk girişten sonra **Ayarlar**'dan değiştir)* |

---

## 🗄️ Veri Modeli

| Koleksiyon | Kayıt | İçerik |
|---|---|---|
| 🏷️ **Categories** | 6 | Şehir Dairesi, Tarihi Ev, Boğaz Manzaralı, Lüks Villa, Loft & Stüdyo, Aile Evi |
| 📍 **Districts** | 8 | Beyoğlu, Kadıköy, Beşiktaş, Sultanahmet, Üsküdar, Sarıyer, Nişantaşı, Balat |
| 🧩 **Amenities** | 12 | Wi-Fi, mutfak, klima, havuz, otopark… |
| 🏠 **Houses** | 25 | Fiyat, kapasite, oda/yatak/banyo, görseller, konum, TR/EN/DE içerik |
| 👥 **AppUsers** | 30 | İletişim, ülke, kayıt tarihi, durum |
| 📅 **Reservations** | 50 | Geçmiş, devam eden ve gelecek; tüm durumlar, çakışmasız |
| ⭐ **Reviews** | 60 | Onaylı, bekleyen, reddedilen ve gizli yorumlar |
| 🔐 **Admins** | 1 | Şifresi hash'lenmiş yönetici hesabı |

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

İlişkiler **referans (Id)** ile kurulur. Ekranlarda Id yerine her zaman **ad** gösterilir. Silinmiş bir kayda verilen referans uygulamayı çökertmez,
"Bilinmeyen konaklama / müşteri" olarak gösterilir.

### İlişkisel sorgular

| Sorgu | Nerede kullanılıyor? |
|---|---|
| Yorum → Müşteri + Konaklama | Yorum listesi, ana sayfa, detay sayfası |
| Konaklama → Kategori + Bölge + Olanaklar | Tüm konaklama listeleri ve kartlar |
| Rezervasyon → Konaklama (+ Bölge) + Müşteri | Rezervasyon listesi, detay, takvim, Excel |
| Müşteri → Rezervasyonlar (`$group`) | Harcama, rezervasyon sayısı, son konaklama, segment |
| Bölge → Konaklamalar + Rezervasyonlar (`$group`) | Ev sayısı, ortalama fiyat, gelir |
| Konaklama → Rezervasyonlar + Yorumlar (`$group`) | Dashboard'da en çok kazandıranlar, ortalama puanlar |

---

## 🤖 Yapay Zekâ

AI katmanı ayrı bir servis olarak yazıldı (`IAiService` → `GeminiAiService`). Hata, zaman aşımı veya kota dolması durumunda
anlaşılır bir mesaj gösterilir, uygulama çökmez.

| Senaryo | Nerede? | AI'a giden veri |
|---|---|---|
| ✨ **Konaklama asistanı** | Site → AI Asistan | Ziyaretçinin isteği + ilan özetleri. Asistan sadece sitedeki gerçek ilanları önerir |
| 💬 **Yorum analizi** | Panel → AI Yorum Analizi | Sadece puan ve yorum metni (isim yok) |
| ✍️ **İçerik üretimi** | Konaklama formu | Evin özellikleri. Metin forma yazılır, admin düzenleyip kaydederek onaylar |
| 📈 **Yönetim raporu** | Dashboard | Sadece toplu istatistikler |
| 🌐 **AI çeviri** *(bonus)* | Konaklama, kategori, bölge, olanak formları | Çevrilecek metin |

---

## 🌐 Çoklu Dil

| | |
|---|---|
| 🇹🇷 🇬🇧 🇩🇪 **3 dil** | Türkçe (varsayılan), İngilizce ve Almanca |
| 📄 **.resx kaynakları** | Menüler, butonlar, formlar, filtreler, doğrulama mesajları ve bildirimler |
| 🗃️ **Veritabanı içeriği** | Ev başlığı/açıklaması, kategori, bölge ve olanak adları `...Translations` alanlarında tutulur |
| 🍪 **Kalıcı seçim** | Seçilen dil cookie'ye yazılır, sayfalar arasında korunur |

---

## 🛡️ Güvenlik

| Önlem | Ne işe yarar? |
|---|---|
| 🔒 **Panel kilitli** | Tüm yönetim sayfaları giriş ister (global `AuthorizeFilter`), site sayfaları herkese açık |
| 🔑 **Hash'li şifre** | Admin şifresi `PasswordHasher` ile saklanır |
| 🛡️ **CSRF koruması** | Tüm POST isteklerinde AntiForgery token doğrulanır |
| 🔐 **Sırlar koddan uzak** | API anahtarı ve SMTP şifresi User Secrets'ta tutulur, repoya girmez |
| 🙈 **Kişisel veri gönderilmez** | AI'a müşteri adı veya iletişim bilgisi gitmez |
| ✅ **Doğrulama** | Data Annotations ve sunucu tarafı `ModelState` kontrolü |

---

## 🎁 Bonuslar

- [x] 🗺️ **Harita:** detay sayfasında konum, formda haritadan seçim (Leaflet + OpenStreetMap)
- [x] 📊 **Excel raporu:** rezervasyonlar filtreleriyle `.xlsx` olarak indirilir
- [x] ✉️ **Onay e-postası:** rezervasyon onaylanınca müşteriye e-posta (SMTP ayarlıysa)
- [x] 🌐 **AI çeviri:** içerikleri tek tıkla İngilizce ve Almancaya çevirme
- [x] ⚡ **Index ve aggregation:** sık sorgulanan alanlarda index, istatistikler `$group` / `$match` ile

---

## 📁 Proje Yapısı

```
MYAcademy_AirBnB
│
├── Controllers/        Site (Home, Stays, Assistant) ve panel controller'ları
├── Data/               MongoContext, örnek veri ve index'ler (DataSeeder)
├── Dtos/               Create / Update / Result / GetById DTO'ları
├── Entities/           MongoDB dokümanları
├── Enums/              Rezervasyon, ödeme, yorum durumu ve müşteri segmenti
├── Helpers/            İkonlar ve görünüm yardımcıları
├── Localization/       SharedResource ve çeviri yardımcıları
├── Mapping/            AutoMapper profili
├── Resources/          .resx çeviri dosyaları (EN, DE)
├── Services/           İş kuralları (Abstract = interface, Concrete = uygulama)
├── Settings/           appsettings bölümleri için ayar sınıfları
├── Views/              Razor sayfaları
├── docs/screenshots/   README'deki ekran görüntüleri
└── wwwroot/            CSS, JavaScript ve statik dosyalar
```

---

## 🧰 Kullanılan Teknolojiler

- **Backend:** ASP.NET Core MVC (.NET 10), Dependency Injection, Cookie Authentication
- **Veritabanı:** MongoDB, MongoDB.Driver 3 (LINQ, aggregation, index)
- **Eşleme:** AutoMapper
- **Yapay zekâ:** Google Gemini REST API
- **Çoklu dil:** ASP.NET Core Localization, `.resx`
- **Frontend:** Razor, Vanilla JavaScript, Chart.js, Leaflet

---

<div align="center">

**M&Y Academy · 12. Dönem Bootcamp** kapsamında geliştirilmiştir.

⭐ Projeyi beğendiysen yıldız bırakmayı unutma!

</div>
