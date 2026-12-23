Büyük Veri Analitiği, Veri Görselleştirme ve Satış Tahminleme

ASP.NET Core MVC ile geliştirilmiş kapsamlı bir satış ve pazarlama yönetim paneli. Sipariş, müşteri, ürün ve yorum verilerini yönetir; ML.NET ile zaman serisi tahminlemesi ve sadakat skoru analizi yapar; OpenAI GPT-4o-mini ile müşteriye özel profil ve pazarlama önerileri üretir.

İçindekiler
Proje Detayları
Temel Özellikler
Mimari Yapı
Veri Modeli
Kullanılan Teknolojiler
Yapay Zeka ve ML Entegrasyonları
Sayfa Rotaları
Ekran Görüntüleri
Kurulum ve Çalıştırma
Proje Detayları

Bu proje; büyük ölçekli satış, sipariş ve müşteri verilerini tek bir yönetim panelinde toplayarak anlamlı görselleştirmelere, istatistiksel özetlere ve geleceğe dönük tahminlere dönüştürmek amacıyla geliştirilmiştir. Kural tabanlı RFM analizi, makine öğrenmesi modelleri ve üretken yapay zeka entegrasyonu bir arada sunulmaktadır.

Temel Özellikler
Özellik	Açıklama
Dashboard	KPI kartları, sipariş durumu grafikleri, ülke istatistikleri, interaktif harita, düşük stoklu ürünler ve son yorumlar
Yönetim Modülleri	Kategori, müşteri, ürün, sipariş ve yorum CRUD ekranları
Müşteri Analitiği	Segmentasyon, şehir ve kategori bazlı davranış analizleri
Ödeme Yöntemi Tahmini	2025 verisinden 2026'nın ilk 3 ayı için sipariş adedi tahmini (SSA)
Almanya Şehir Tahmini	2023–2025 verisinden şehir bazlı 2026 sipariş tahmini (SSA)
İtalya Sadakat Skoru	Kural tabanlı RFM skoru (%40 yenilik, %30 sıklık, %30 harcama) ve ML.NET SDCA regresyonu
AI Müşteri Analizi	Müşterinin son 20 siparişinden GPT-4o-mini ile profil ve pazarlama önerileri
İstatistikler	Satış, ürün, müşteri ve kategori bazlı özet metrikler
Mimari Yapı
Context/ — EF Core DbContext
Controllers/ — MVC controller'ları
Dtos/ — Grafik, tahmin ve sadakat veri modelleri
Entities/ — Veritabanı varlıkları
Models/ — View modelleri
ViewComponents/ — Tekrar kullanılabilir panel bileşenleri
Views/ — Razor sayfaları
wwwroot/ — Statik dosyalar, tema varlıkları ve ML modeli
Veri Modeli
Tablo	Açıklama / İlişki
Category	Birden çok ürün (Product) içerir
Product	Bir kategoriye (Category) aittir
Customer	Birden çok sipariş (Order) ve yorum (Review) içerir
Order	Bir müşteri (Customer) ve bir ürüne (Product) bağlıdır
Review	Bir müşteri (Customer) ve bir ürüne (Product) bağlıdır
Kullanılan Teknolojiler
Backend ve Veri
Teknoloji	Açıklama
.NET 6 / ASP.NET Core MVC	Ana uygulama çatısı (Razor, ViewComponent)
Entity Framework Core 6	ORM ve veritabanı yönetimi
SQL Server	İlişkisel veritabanı (Express destekli)
ML.NET 5	Microsoft.ML ve Microsoft.ML.TimeSeries
Frontend ve Görselleştirme
Teknoloji	Açıklama
Bootstrap	Responsive arayüz ve panel tasarımı
Chart.js	Etkileşimli grafikler
ApexCharts	Gelişmiş analitik grafikleri
Leaflet	Ülke/konum bazlı harita görselleştirme
Yapay Zeka ve ML Entegrasyonları
1. Zaman Serisi Tahminlemesi (ML.NET SSA)
Ödeme Yöntemi Tahmini: 2025 yılı sipariş verileri kullanılarak 2026 yılının ilk 3 ayı için ödeme yöntemi bazlı sipariş adedi tahmini üretilir.
Almanya Şehir Tahmini: 2023–2025 verileriyle şehir bazında 2026 sipariş öngörüleri hesaplanır.
2. Sadakat Skoru Analizi (RFM + SDCA Regresyonu)
Kural Tabanlı Skor: Yenilik (%40), sıklık (%30) ve harcama (%30) ağırlıklarıyla RFM sadakat skoru hesaplanır.
ML Tabanlı Tahmin: ML.NET SDCA regresyon modeli ile sadakat skoru tahmini yapılır.
3. AI Müşteri Analizi (OpenAI GPT-4o-mini)
Akış: Müşterinin son 20 siparişi -> OpenAI Chat Completions API -> Kişiselleştirilmiş müşteri profili ve pazarlama aksiyon önerileri.
Güvenlik Notu: API anahtarınızı appsettings.json veya Git geçmişine eklemeyin; user-secrets kullanın.
Sayfa Rotaları
Adres	İçerik
/Dashboard/Index	Ana yönetim paneli
/CustomerAnalytics/Index	Müşteri analitiği ve segmentasyon
/CustomerDetail/Index/{id}	Müşteri detayı ve AI analizi
/Forecast/PaymentMethodForecast	Ödeme yöntemi sipariş tahmini
/Forecast/GermanyCitiesForecast	Almanya şehir bazlı tahmin
/CustomerLoyalty/ItalyLoyaltyScore	Kural tabanlı sadakat skoru
/CustomerLoyalty/ItalyLoyaltyScoreWithML	ML.NET ile sadakat skoru
Ekran Görüntüleri

Buraya ekran görüntüleri eklenecek.

Kurulum ve Çalıştırma
Ön Gereksinimler
.NET 6 SDK
SQL Server (Express sürümü yeterlidir)
OpenAI API anahtarı
Adımlar
Depoyu klonlayın:
git clone [https://github.com/eeyuparslan/buyuk-veri-analitigi-tahminleme.git](https://github.com/eeyuparslan/buyuk-veri-analitigi-tahminleme.git) ve cd buyuk-veri-analitigi-tahminleme
Veritabanı bağlantısını güncelleyin:
appsettings.json dosyasındaki DefaultConnection değerini kendi SQL Server bilgilerinize göre düzenleyin.
Veritabanını oluşturun:
dotnet tool install --global dotnet-ef --version 6.0.36, dotnet ef migrations add InitialCreate ve dotnet ef database update
OpenAI API anahtarını tanımlayın:
dotnet user-secrets init ve dotnet user-secrets set "OpenAI:ApiKey" "ANAHTARINIZ"
Uygulamayı başlatın:
dotnet run
