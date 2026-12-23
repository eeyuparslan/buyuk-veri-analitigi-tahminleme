# Büyük Veri Analitiği, Veri Görselleştirme ve Satış Tahminleme

![.NET 6](https://img.shields.io/badge/.NET-6.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)
![EF Core](https://img.shields.io/badge/EF%20Core-6.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-CC2927?logo=microsoftsqlserver&logoColor=white)
![ML.NET](https://img.shields.io/badge/ML.NET-5.0-blue)
![OpenAI](https://img.shields.io/badge/OpenAI-GPT--4o--mini-412991?logo=openai&logoColor=white)

ASP.NET Core MVC ile geliştirilmiş kapsamlı bir satış ve pazarlama yönetim paneli. Sipariş, müşteri, ürün ve yorum verilerini yönetir; ML.NET ile zaman serisi tahminlemesi ve sadakat skoru analizi yapar; OpenAI GPT-4o-mini ile müşteriye özel profil ve pazarlama önerileri üretir.

## İçindekiler

- [Proje Detayları](#proje-detayları)
- [Özellikler](#özellikler)
- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [Veri Modeli](#veri-modeli)
- [Proje Yapısı](#proje-yapısı)
- [Yapay Zeka ve ML Entegrasyonları](#yapay-zeka-ve-ml-entegrasyonları)
- [Sayfalar](#sayfalar)
- [Ekran Görüntüleri](#ekran-görüntüleri)
- [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)

## Proje Detayları

Büyük ölçekli satış, sipariş ve müşteri verilerini tek bir panelde toplayarak görselleştirmelere, istatistiksel özetlere ve tahminlere dönüştüren uygulama. Kural tabanlı RFM analizi, makine öğrenmesi modelleri ve üretken yapay zeka entegrasyonu bir arada sunulur.

## Özellikler

| Modül | Açıklama |
|---|---|
| **Dashboard** | KPI kartları, sipariş durumu grafikleri, ülke istatistikleri, harita, düşük stoklu ürünler ve son yorumlar |
| **Yönetim** | Kategori, müşteri, ürün, sipariş ve yorum ekranları |
| **Müşteri Analitiği** | Segmentasyon, şehir ve kategori bazlı analizler |
| **Ödeme Yöntemi Tahmini** | 2025 verisinden 2026'nın ilk 3 ayı için sipariş adedi tahmini (SSA) |
| **Almanya Şehir Tahmini** | 2023–2025 verisinden şehir bazlı 2026 sipariş tahmini (SSA) |
| **İtalya Sadakat Skoru** | Kural tabanlı RFM skoru (%40 yenilik, %30 sıklık, %30 harcama) ve ML.NET SDCA regresyonu |
| **AI Müşteri Analizi** | Müşterinin son 20 siparişinden GPT-4o-mini ile profil ve pazarlama önerileri |
| **İstatistikler** | Satış, ürün, müşteri ve kategori özetleri |

## Kullanılan Teknolojiler

- **.NET 6, ASP.NET Core MVC** (Razor, ViewComponent)
- **Entity Framework Core 6, SQL Server**
- **ML.NET 5** (Microsoft.ML, Microsoft.ML.TimeSeries)
- **OpenAI Chat Completions API**
- **Bootstrap, Chart.js, ApexCharts, Leaflet**

## Veri Modeli

| Tablo | İlişki |
|---|---|
| `Category` | Birden çok ürün içerir |
| `Product` | Bir kategoriye aittir |
| `Customer` | Birden çok sipariş ve yorum içerir |
| `Order` | Bir müşteri ve bir ürüne bağlıdır |
| `Review` | Bir müşteri ve bir ürüne bağlıdır |

## Proje Yapısı

```text
Context/         EF Core DbContext
Controllers/     MVC controller'ları
Dtos/            Grafik, tahmin ve sadakat veri modelleri
Entities/        Veritabanı varlıkları
Models/          View modelleri
ViewComponents/  Panel bileşenleri
Views/           Razor sayfaları
wwwroot/         Statik dosyalar, tema, ML modeli


Yapay Zeka ve ML Entegrasyonları
Zaman Serisi Tahminlemesi (SSA): 2025 siparişlerinden 2026 ilk çeyrek ödeme yöntemi tahmini; 2023–2025 verilerinden Almanya şehir bazlı 2026 sipariş tahmini.
Sadakat Skoru Analizi: Kural tabanlı RFM ağırlıkları (%40 yenilik, %30 sıklık, %30 harcama) ve ML.NET SDCA regresyon modeli.
AI Müşteri Analizi: Müşterinin son 20 siparişi OpenAI Chat Completions API (GPT-4o-mini) ile işlenerek profil ve pazarlama aksiyon önerilerine dönüştürülür.
Sayfalar
Adres	İçerik
/Dashboard/Index	Ana panel
/CustomerAnalytics/Index	Müşteri analitiği
/CustomerDetail/Index/{id}	Müşteri detayı ve AI analizi
/Forecast/PaymentMethodForecast	Ödeme yöntemi tahmini
/Forecast/GermanyCitiesForecast	Almanya şehir tahmini
/CustomerLoyalty/ItalyLoyaltyScore	Sadakat skoru
/CustomerLoyalty/ItalyLoyaltyScoreWithML	ML ile sadakat skoru
Ekran Görüntüleri

Buraya ekran görüntüleri eklenecek.

Kurulum ve Çalıştırma

Gereksinimler: .NET 6 SDK, SQL Server (Express yeterli), OpenAI API anahtarı.

Depoyu klonlayın:
git clone [https://github.com/eeyuparslan/buyuk-veri-analitigi-tahminleme.git](https://github.com/eeyuparslan/buyuk-veri-analitigi-tahminleme.git)
cd buyuk-veri-analitigi-tahminleme
appsettings.json içindeki DefaultConnection değerini kendi SQL Server'ınıza göre düzenleyin.
Veritabanını oluşturun:
dotnet tool install --global dotnet-ef --version 6.0.36
dotnet ef migrations add InitialCreate
dotnet ef database update
OpenAI anahtarını tanımlayın:
dotnet user-secrets init
dotnet user-secrets set "OpenAI:ApiKey" "ANAHTARINIZ"
Çalıştırın:
dotnet run

Not: Depoda örnek veri yoktur. Grafiklerin ve tahminlerin çalışması için tabloları veriyle doldurmanız gerekir.
