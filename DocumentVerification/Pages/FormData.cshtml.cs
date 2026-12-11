using DocumentVerification.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DocumentVerification.Pages;

public class FormDataModel : PageModel
{
    private readonly IWebHostEnvironment _env;
    private readonly FormDataService _service;

    public FormDataModel(IWebHostEnvironment env, FormDataService service)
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
                : System.IO.File.OpenRead(Path.Combine(_env.WebRootPath, "Data", "Form-Data.pdf"));
            Result = _service.ReadFormData(input);
        }
        catch (Exception ex)
        {
            Result = "Error: " + ex.Message;
        }
    }
}
