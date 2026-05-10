using CvAnalysis.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CvAnalysis.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;

        public HomeController(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClient = httpClientFactory.CreateClient();
            _apiBaseUrl = config["ApiSettings:BaseUrl"] ?? "";
        }

        public IActionResult Index()
        {
            return View(new CVAnalysisViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Analyze(CVAnalysisViewModel model)
        {
            try
            {
                using var formData = new MultipartFormDataContent();

                if (model.UploadedFile != null && model.UploadedFile.Length > 0)
                {
                    // Dosya varsa stream olarak ekle
                    var stream = model.UploadedFile.OpenReadStream();
                    var fileContent = new StreamContent(stream);
                    formData.Add(fileContent, "file", model.UploadedFile.FileName);
                }
                else if (!string.IsNullOrWhiteSpace(model.CVText))
                {
                    // Metin varsa text olarak ekle
                    formData.Add(new StringContent(model.CVText), "cvText");
                }
                else
                {
                    model.ErrorMessage = "Lütfen CV metni girin veya dosya yükleyin.";
                    return View("Index", model);
                }

                var response = await _httpClient.PostAsync(
                    $"{_apiBaseUrl}/api/CvAnalysis/analyze-file", formData);

                var responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    // JSON'dan analiz metnini çek
                    var json = System.Text.Json.JsonDocument.Parse(responseString);
                    model.AnalysisResult = json.RootElement
                        .GetProperty("analysis")
                        .GetString();
                }
                else
                {
                    model.ErrorMessage = $"Hata: {responseString}";
                }
            }
            catch (Exception ex)
            {
                model.ErrorMessage = $"Baðlantý hatasý: {ex.Message}";
            }

            return View("Index", model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
