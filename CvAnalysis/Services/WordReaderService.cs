
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Packaging;
using System.Text;

namespace CvAnalysis.Services
{
    public class WordReaderService : IDocumentReader
    {
        public string ExtractText(Stream fileStream)
        {
            var extractedText = new StringBuilder();

            using (var wordDocument = WordprocessingDocument.Open(fileStream,false))
            {
                var body = wordDocument.MainDocumentPart?.Document.Body;
                if (body == null) return string.Empty;
                foreach (var paragraph in body.Descendants<Paragraph>())
                {
                    if (!string.IsNullOrWhiteSpace(paragraph.InnerText))
                    {
                        extractedText.AppendLine(paragraph.InnerText);
                    }
                }
            }
            return extractedText.ToString();
        }
    }
}
