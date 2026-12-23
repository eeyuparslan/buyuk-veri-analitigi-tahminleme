using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SatisPazarlama_Tahmin.Context;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace BigDataOrdersDashboard.ViewComponents.CustomerDetailViewComponents
{
    public class _CustomerDetailAIAnalysisByLastOrdersComponentPartial : ViewComponent
    {
        private readonly BigDataOrdersDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public _CustomerDetailAIAnalysisByLastOrdersComponentPartial(
            BigDataOrdersDbContext context,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            // 1️⃣ MÜŞTERİ + SON 20 SİPARİŞ
            var customer = await _context.Customers
                .Include(c => c.Orders)
                    .ThenInclude(o => o.Product)
                        .ThenInclude(p => p.Category)
                .Where(c => c.CustomerID == id)
                .Select(c => new
                {
                    c.CustomerName,
                    c.CustomerSurname,
                    Orders = c.Orders
                        .OrderByDescending(o => o.OrderDate)
                        .Take(20)
                        .Select(o => new
                        {
                            o.OrderDate,
                            Product = o.Product.ProductName,
                            Category = o.Product.Category.CategoryName,
                            o.Quantity,
                            o.Product.UnitPrice,
                            TotalPrice = o.Quantity * o.Product.UnitPrice
                        })
                })
                .FirstOrDefaultAsync();

            if (customer == null)
            {
                ViewBag.AnalysisSection1 = "<p>Müşteri bulunamadı.</p>";
                return View();
            }

            var jsonData = JsonSerializer.Serialize(customer);

            // 2️⃣ PROMPT
            string prompt = $@"
Kesinlikle markdown, kod bloğu veya ``` kullanma.
Sadece SAF HTML üret.

<h4>👤 Müşteri Profili</h4>
<h4>🛍️ Ürün Tercihleri</h4>
<h4>⏰ Zaman Bazlı Alışveriş Davranışı</h4>
<h4>💰 Ortalama Harcama ve Sıklık</h4>
<h4>🎯 Sadakat ve Tekrar Harcama Eğilimi</h4>
<h4>🚀 Pazarlama Önerileri</h4>

Veri:
{jsonData}
";

            // 3️⃣ OPENAI REQUEST
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", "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");

            var requestBody = new
            {
                model = "gpt-4o-mini",
                messages = new[]
                {
                    new { role = "system", content = "You are a senior marketing data analyst." },
                    new { role = "user", content = prompt }
                },
                temperature = 0.5
            };

            var httpContent = new StringContent(
                JsonSerializer.Serialize(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            string aiHtml = "<p>AI analizi üretilemedi.</p>";

            try
            {
                var response = await client.PostAsync(
                    "https://api.openai.com/v1/chat/completions",
                    httpContent
                );

                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    aiHtml = $"<p>AI servis hatası: {response.StatusCode}</p>";
                }
                else
                {
                    using var doc = JsonDocument.Parse(responseString);
                    var root = doc.RootElement;

                    // ✅ GÜVENLİ JSON PARSE
                    if (root.TryGetProperty("choices", out var choices) &&
                        choices.GetArrayLength() > 0 &&
                        choices[0].TryGetProperty("message", out var message) &&
                        message.TryGetProperty("content", out var content))
                    {
                        aiHtml = content.GetString() ?? aiHtml;
                    }
                    else if (root.TryGetProperty("error", out var error))
                    {
                        aiHtml = $"<p>AI Hatası: {error.GetProperty("message").GetString()}</p>";
                    }
                }
            }
            catch (Exception ex)
            {
                aiHtml = $"<p>AI bağlantı hatası: {ex.Message}</p>";
            }

            // 4️⃣ HTML BÖLME (CRASH YOK)
            var sections = aiHtml
                .Split("<h4>", StringSplitOptions.RemoveEmptyEntries);

            ViewBag.AnalysisSection1 = sections.Length > 0 ? "<h4>" + sections[0] : "";
            ViewBag.AnalysisSection2 = sections.Length > 1 ? "<h4>" + sections[1] : "";
            ViewBag.AnalysisSection3 = sections.Length > 2 ? "<h4>" + sections[2] : "";
            ViewBag.AnalysisSection4 = sections.Length > 3 ? "<h4>" + sections[3] : "";
            ViewBag.AnalysisSection5 = sections.Length > 4 ? "<h4>" + sections[4] : "";
            ViewBag.AnalysisSection6 = sections.Length > 5 ? "<h4>" + sections[5] : "";

            return View();
        }
    }
}
