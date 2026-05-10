namespace CvAnalysis.Services
{
    public interface IDocumentReader
    {
        string ExtractText(Stream fileStream);
    }
}
