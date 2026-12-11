using Syncfusion.Pdf.Interactive;
using Syncfusion.Pdf.Parsing;

namespace DocumentVerification.Services;

public class ApplicationFormModel
{
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Gender { get; set; } = "Male";
    public DateTime DateOfBirth { get; set; }
    public string ComingFrom { get; set; } = "";
    public bool Newsletter { get; set; }
}

public class FormGenerationService
{
    private readonly string _templatePath;

    public FormGenerationService(IWebHostEnvironment env)
    {
        _templatePath = Path.Combine(env.WebRootPath, "Data", "Application-Form.pdf");
    }

    // Opens the AcroForm template, fills its fields and returns the PDF.
    public byte[] Generate(ApplicationFormModel model)
    {
        PdfLoadedDocument document = new PdfLoadedDocument(_templatePath);
        try
        {
            PdfLoadedForm form = document.Form;

            ((PdfLoadedTextBoxField)form.Fields["Name"]).Text = model.Name;
            ((PdfLoadedTextBoxField)form.Fields["Email"]).Text = model.Email;
            ((PdfLoadedRadioButtonListField)form.Fields["Gender"]).SelectedValue = model.Gender;
            ((PdfLoadedTextBoxField)form.Fields["DateOfBirth"]).Text = model.DateOfBirth.ToString("dd/MM/yyyy");
            ((PdfLoadedComboBoxField)form.Fields["ComingFrom"]).SelectedValue = model.ComingFrom;
            ((PdfLoadedCheckBoxField)form.Fields["Newsletter"]).Checked = model.Newsletter;

            using MemoryStream stream = new MemoryStream();
            document.Save(stream);
            return stream.ToArray();
        }
        finally
        {
            document.Close(true);
        }
    }
}
