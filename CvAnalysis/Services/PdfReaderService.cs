using System.Text;
using UglyToad.PdfPig;

namespace CvAnalysis.Services
{
    public class PdfReaderService : IDocumentReader
    {
        public string ExtractText(Stream fileStream)
        {
            var extractedText = new StringBuilder();

            using (var pdfDocument = PdfDocument.Open(fileStream))
            {
                foreach (var page in pdfDocument.GetPages())
                {
                    extractedText.AppendLine(page.Text);
                }
            }
            return extractedText.ToString();
        }
    }
}
