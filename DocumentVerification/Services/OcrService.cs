using System.Text;
using Syncfusion.OCRProcessor;
using Syncfusion.Pdf.Parsing;

namespace DocumentVerification.Services;

public class OcrService
{
    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".tif", ".tiff"];

    public string Run(Stream input, string fileName)
    {
        using OCRProcessor processor = new OCRProcessor();
        processor.Settings.Language = Languages.English;

        // The NuGet package copies the English tessdata to <app folder>/runtimes/tessdata.
        string tessData = Path.Combine(AppContext.BaseDirectory, "runtimes", "tessdata");

        OCRLayoutResult layout;
        if (ImageExtensions.Contains(Path.GetExtension(fileName).ToLowerInvariant()))
        {
            processor.PerformOCR(input, tessData, out layout);
        }
        else
        {
            PdfLoadedDocument document = new PdfLoadedDocument(input);
            try
            {
                processor.PerformOCR(document, tessData, out layout);
            }
            finally
            {
                document.Close(true);
            }
        }

        // One line of text per row, with a heading before each page.
        StringBuilder text = new StringBuilder();
        bool recognised = false;
        for (int i = 0; i < layout.Pages.Count; i++)
        {
            text.AppendLine($"--- Page {i + 1} ---");
            foreach (Line line in layout.Pages[i].Lines)
            {
                string lineText = string.Join(" ", line.Words.Select(word => word.Text));
                text.AppendLine(lineText);
                recognised |= !string.IsNullOrWhiteSpace(lineText);
            }
            text.AppendLine();
        }

        return recognised ? text.ToString() : "No text was recognised.";
    }
}
