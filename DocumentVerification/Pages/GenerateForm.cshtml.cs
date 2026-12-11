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

    // Starts with the default values; a posted form replaces them.
    [BindProperty] public ApplicationFormModel Form { get; set; } = new();

    public IActionResult OnPost()
    {
        // Gender and city must be one of the options offered on the page.
        if (!ApplicationFormModel.Genders.Contains(Form.Gender) || !ApplicationFormModel.Cities.Contains(Form.ComingFrom))
        {
            return BadRequest();
        }

        byte[] bytes = _service.Generate(Form);
        return File(bytes, "application/pdf", "ApplicationForm.pdf");
    }
}
