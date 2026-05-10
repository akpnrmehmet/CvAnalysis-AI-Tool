namespace CvAnalysisApi.Models
{
    // 1. Gemini'ye Göndereceğimiz İstek Modeli
    public class GeminiRequest
    {
        public Content[] contents { get; set; }
    }

    // 2. Gemini'den Gelecek Cevap Modeli
    public class GeminiResponse
    {
        public Candidate[] candidates { get; set; }
    }

    // Ortak Sınıflar (İç içe JSON yapısı için)
    public class Candidate
    {
        public Content content { get; set; }
    }

    public class Content
    {
        public Part[] parts { get; set; }
    }

    public class Part
    {
        public string text { get; set; }
    }
}