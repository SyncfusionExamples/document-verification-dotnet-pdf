using DocumentVerification.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DocumentVerification.Pages;

public class GenerateFormModel : PageModel
{
    private readonly FormGenerationService _service;

    public GenerateFormModel(FormGenerationService service)
    {
        _service = service;
    }

    public static readonly string[] Genders = ["Male", "Female", "Unspecified"];
    public static readonly string[] Places = ["Karnataka", "Tamil Nadu", "Kerala", "Maharashtra", "Delhi"];

    // Pre-filled sample values; a posted form replaces them.
    [BindProperty]
    public ApplicationFormModel Form { get; set; } = new()
    {
        Name = "Priya Sharma",
        Email = "priya.sharma@example.com",
        Gender = "Female",
        DateOfBirth = new DateTime(1994, 3, 12),
        ComingFrom = "Karnataka",
        Newsletter = true
    };

    public IActionResult OnPost()
    {
        // The values are limited to the options the template offers.
        if (!Genders.Contains(Form.Gender) || !Places.Contains(Form.ComingFrom))
        {
            return BadRequest();
        }

        return File(_service.Generate(Form), "application/pdf", "ApplicationForm.pdf");
    }
}
