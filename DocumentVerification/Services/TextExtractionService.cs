using System.Text;
using Syncfusion.Pdf.Parsing;

namespace DocumentVerification.Services;

public class TextExtractionService
{
    private const int MaxPages = 5;

    public string ExtractText(Stream pdf)
    {
        PdfLoadedDocument document = new PdfLoadedDocument(pdf);
        try
        {
            int pageCount = document.Pages.Count;
            StringBuilder text = new StringBuilder();

            for (int i = 0; i < Math.Min(MaxPages, pageCount); i++)
            {
                text.AppendLine($"--- Page {i + 1} ---");
                text.AppendLine(document.Pages[i].ExtractText(true));
                text.AppendLine();
            }

            if (pageCount > MaxPages)
            {
                text.AppendLine($"(Only the first {MaxPages} of {pageCount} pages were extracted.)");
            }

            return text.ToString();
        }
        finally
        {
            document.Close(true);
        }
    }
}
