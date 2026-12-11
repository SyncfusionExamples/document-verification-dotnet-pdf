using DocumentVerification.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DocumentVerification.Pages;

public class TextExtractionModel : PageModel
{
    private readonly IWebHostEnvironment _env;
    private readonly TextExtractionService _service;

    public TextExtractionModel(IWebHostEnvironment env, TextExtractionService service)
    {
        _env = env;
        _service = service;
    }

    [BindProperty] public new IFormFile? File { get; set; }
    public string Result { get; set; } = "";

    public void OnPost()
    {
        try
        {
            using Stream input = File is { Length: > 0 }
                ? File.OpenReadStream()
                : System.IO.File.OpenRead(Path.Combine(_env.WebRootPath, "Data", "Text-Extraction.pdf"));
            Result = _service.ExtractText(input);
        }
        catch (Exception ex)
        {
            Result = "Error: " + ex.Message;
        }
    }
}
