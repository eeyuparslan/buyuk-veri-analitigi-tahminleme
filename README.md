# 📊 Büyük Veri Analitiği, Veri Görselleştirme ve Satış Tahminleme

![.NET 6](https://img.shields.io/badge/.NET-6.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)
![EF Core](https://img.shields.io/badge/EF%20Core-6.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-CC2927?logo=microsoftsqlserver&logoColor=white)
![ML.NET](https://img.shields.io/badge/ML.NET-5.0-blue)
![OpenAI](https://img.shields.io/badge/OpenAI-GPT--4o--mini-412991?logo=openai&logoColor=white)

Satış, sipariş ve müşteri verilerini tek panelde toplayan **ASP.NET Core MVC** uygulaması. Verileri görselleştirir, **ML.NET** ile satış tahmini ve sadakat analizi yapar, **OpenAI** ile müşteriye özel pazarlama önerileri üretir.

## 📑 İçindekiler

- [Özellikler](#-özellikler)
- [Ekran Görüntüleri](#-ekran-görüntüleri)
- [Teknolojiler](#-teknolojiler)
- [Mimari](#-mimari)
- [Yapay Zeka ve ML](#-yapay-zeka-ve-ml)
- [Kurulum](#-kurulum)
- [Sayfalar](#-sayfalar)
- [Yol Haritası](#-yol-haritası)

## ✨ Özellikler

| Modül | Açıklama |
|---|---|
| **Dashboard** | KPI kartları, sipariş durumu grafikleri, ülke haritası, düşük stoklu ürünler, son yorumlar |
| **Yönetim** | Kategori, müşteri, ürün, sipariş ve yorum ekranları |
| **Müşteri Analitiği** | Segmentasyon, şehir ve kategori bazlı analizler |
| **Satış Tahmini** | Ödeme yöntemi ve Almanya şehirleri için sipariş tahmini |
| **Sadakat Analizi** | İtalya müşterileri için RFM tabanlı sadakat skoru |
| **AI Müşteri Analizi** | Sipariş geçmişinden müşteri profili ve pazarlama önerileri |
| **İstatistikler** | Satış, ürün, müşteri ve kategori özetleri |


## 🛠 Teknolojiler

| Katman | Kullanılan |
|---|---|
| Backend | .NET 6, ASP.NET Core MVC, ViewComponent |
| Veri | Entity Framework Core 6, SQL Server |
| Makine Öğrenmesi | ML.NET 5 (TimeSeries, SDCA) |
| Yapay Zeka | OpenAI Chat Completions API (GPT-4o-mini) |
| Arayüz | Razor, Bootstrap, Chart.js, ApexCharts, Leaflet |

## 🏗 Mimari

```mermaid
flowchart LR
    U[Kullanıcı] --> W[ASP.NET Core MVC]
    W --> E[EF Core] --> D[(SQL Server)]
    W --> M[ML.NET]
    W --> O[OpenAI API]
```

### Veri Modeli

```mermaid
erDiagram
    Category ||--o{ Product : icerir
    Product ||--o{ Order : siparis_edilir
    Customer ||--o{ Order : verir
    Product ||--o{ Review : alir
    Customer ||--o{ Review : yazar
```

### Proje Yapısı

```text
├── Context/          EF Core DbContext
├── Controllers/      MVC controller'ları
├── Dtos/             Grafik, tahmin ve sadakat veri modelleri
├── Entities/         Veritabanı varlıkları
├── Models/           View modelleri
├── ViewComponents/   Panel bileşenleri
├── Views/            Razor sayfaları
└── wwwroot/          Statik dosyalar, tema, ML modeli
```

## 🤖 Yapay Zeka ve ML

### Zaman Serisi Tahmini (SSA)
- **Ödeme yöntemleri:** 2025 verisinden 2026'nın ilk 3 ayı
- **Almanya şehirleri:** 2023–2025 verisinden 2026 sipariş adedi

### Sadakat Skoru

| Ölçüt | Ağırlık |
|---|---|
| Yenilik (son sipariş tarihi) | %40 |
| Sıklık (sipariş sayısı) | %30 |
| Harcama (toplam tutar) | %30 |

ML.NET SDCA regresyon modeli, yenilik, sıklık ve harcama değerlerinden bu kural tabanlı skoru tahmin etmeyi öğrenir.

### AI Müşteri Analizi
Müşterinin son 20 siparişi GPT-4o-mini'ye gönderilir ve profil, ürün tercihleri, harcama davranışı ve pazarlama önerileri üretilir.

> ⚠️ Müşteri adı ve sipariş geçmişi OpenAI API'sine gönderilir. Gerçek veriyle kullanmadan önce kişisel veri yükümlülüklerini değerlendirin.

## 🚀 Kurulum

**Gereksinimler:** .NET 6 SDK, SQL Server (Express yeterli), OpenAI API anahtarı

**1. Depoyu klonlayın**
```bash
git clone https://github.com/eeyuparslan/buyuk-veri-analitigi-tahminleme.git
cd buyuk-veri-analitigi-tahminleme
```

**2. Veritabanı bağlantısını ayarlayın**

`appsettings.json` içindeki `DefaultConnection` değerini kendi SQL Server'ınıza göre düzenleyin.

**3. Veritabanını oluşturun**
```bash
dotnet tool install --global dotnet-ef --version 6.0.36
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**4. OpenAI anahtarını tanımlayın**
```bash
dotnet user-secrets init
dotnet user-secrets set "OpenAI:ApiKey" "ANAHTARINIZ"
```

**5. Çalıştırın**
```bash
dotnet run
```

> ℹ️ Depoda örnek veri yoktur. Grafikler ve tahminler için tabloları veriyle doldurmanız gerekir.

## 🧭 Sayfalar

| Adres | İçerik |
|---|---|
| `/Dashboard/Index` | Ana panel |
| `/CustomerAnalytics/Index` | Müşteri analitiği |
| `/CustomerDetail/Index/{id}` | Müşteri detayı ve AI analizi |
| `/Forecast/PaymentMethodForecast` | Ödeme yöntemi tahmini |
| `/Forecast/GermanyCitiesForecast` | Almanya şehir tahmini |
| `/CustomerLoyalty/ItalyLoyaltyScore` | Sadakat skoru |
| `/CustomerLoyalty/ItalyLoyaltyScoreWithML` | ML ile sadakat skoru |
| `/İstatistik/Index` | İstatistikler |

## 🗺 Yol Haritası

- [ ] Örnek veri ve migration dosyaları
- [ ] Kullanıcı girişi ve yetkilendirme
- [ ] .NET'in güncel LTS sürümüne geçiş
- [ ] Birim testleri

## 👤 Geliştirici

[@eeyuparslan](https://github.com/eeyuparslan)

