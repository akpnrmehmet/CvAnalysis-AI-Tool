using CvAnalysis.Services;
using CvAnalysisApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CvAnalysisApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CvAnalysisController : ControllerBase
    {
        private readonly PdfReaderService _pdfReader;
        private readonly WordReaderService _wordReader;
        private readonly GeminiApiService _geminiService;

        public CvAnalysisController(PdfReaderService pdfReader, WordReaderService wordReader, GeminiApiService geminiService)
        {
            _pdfReader = pdfReader;
            _wordReader = wordReader;
            _geminiService = geminiService;
        }

        [HttpPost("analyze-file")]
        public async Task<IActionResult> AnalyzeFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("Lütfen bir CV dosyası (PDF veya Word) yükleyin.");
            }

            string cvText = string.Empty;

            try
            {
                // 2. Dosyanın içeriğini okumak için bir Stream (akış) açıyoruz
                using (var stream = file.OpenReadStream())
                {
                    // 3. Dosyanın uzantısına göre doğru servisi seçiyoruz
                    var extension = Path.GetExtension(file.FileName).ToLower();

                    if (extension == ".pdf")
                    {
                        cvText = _pdfReader.ExtractText(stream);
                    }
                    else if (extension == ".docx" || extension == ".doc")
                    {
                        cvText = _wordReader.ExtractText(stream);
                    }
                    else
                    {
                        return BadRequest("Sadece .pdf ve .docx uzantılı dosyalar desteklenmektedir.");
                    }
                }

                // Eğer dosya içi boşsa veya okunamadıysa uyarı ver
                if (string.IsNullOrWhiteSpace(cvText))
                {
                    return BadRequest("Dosyadan metin çıkarılamadı. Dosya şifreli veya resim formatında olabilir.");
                }

                // 4. Metni Yapay Zekaya Gönder ve Analiz Sonucunu Al
                var analysisResult = await _geminiService.AnalyzeCvAsync(cvText);

                // 5. Başarılı sonucu (HTTP 200 OK) ve analizi kullanıcıya döndür
                return Ok(new { Analysis = analysisResult });
            }
            catch (Exception ex)
            {
                // Beklenmedik bir hata olursa sunucu hatası (HTTP 500) döndür
                return StatusCode(500, $"İşlem sırasında bir hata oluştu: {ex.Message}");
            }
        }
    }
}