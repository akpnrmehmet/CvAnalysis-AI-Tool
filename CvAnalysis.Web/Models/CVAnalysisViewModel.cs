namespace CvAnalysis.Web.Models
{
    public class CVAnalysisViewModel
    {
        public string? CVText { get; set; }
        public IFormFile? UploadedFile { get; set; }
        public string? AnalysisResult { get; set; }
        public string? ErrorMessage { get; set; }
        public bool IsLoading { get; set; }
    }
}
