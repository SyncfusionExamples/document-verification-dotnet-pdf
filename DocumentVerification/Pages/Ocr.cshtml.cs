using DocumentVerification.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DocumentVerification.Pages;

public class OcrModel : PageModel
{
    private readonly IWebHostEnvironment _env;
    private readonly OcrService _service;

    public OcrModel(IWebHostEnvironment env, OcrService service)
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
            string fileName = File is { Length: > 0 } ? File.FileName : "Scanned-Document.pdf";
            using Stream input = File is { Length: > 0 }
                ? File.OpenReadStream()
                : System.IO.File.OpenRead(Path.Combine(_env.WebRootPath, "Data", "Scanned-Document.pdf"));
            Result = _service.Run(input, fileName);
        }
        catch (Exception ex)
        {
            Result = "Error: " + ex.Message;
        }
    }
}
