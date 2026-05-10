using System.Text;
using System.Text.Json;
using CvAnalysisApi.Models;

namespace CvAnalysisApi.Services
{
    public class GeminiApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        // HttpClient ve IConfiguration Dependency Injection ile alınıyor
        public GeminiApiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<string> AnalyzeCvAsync(string cvText)
        {
            var apiKey = _configuration["Gemini:ApiKey"];
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            var prompt = $"Sen profesyonel bir İK uzmanısın. Aşağıdaki CV metnini analiz et. Güçlü yanları, eksik anahtar kelimeleri ve geliştirme önerilerini profesyonel bir dille açıkla ve 10 üzerinden puanla.\n\nCV Metni:\n{cvText}";

            var requestModel = new GeminiRequest
            {
                contents = new[]
                {
                    new Content { parts = new[] { new Part { text = prompt } } }
                }
            };

            // C# objemizi JSON'a çeviriyoruz
            var jsonContent = new StringContent(JsonSerializer.Serialize(requestModel), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, jsonContent);

            //// Eğer bir hata olduysa (Örn: 401 Unauthorized), kodu burada durdurur ve hata fırlatır
            //var responseStringg = await response.Content.ReadAsStringAsync();
            //throw new Exception(responseStringg);
            response.EnsureSuccessStatusCode();

            // Gelen cevabı okuyup C# nesnesine geri çeviriyoruz
            var responseString = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<GeminiResponse>(responseString);

            return result?.candidates?[0]?.content?.parts?[0]?.text ?? "Analiz yapılamadı veya boş döndü.";
        }
    }
}