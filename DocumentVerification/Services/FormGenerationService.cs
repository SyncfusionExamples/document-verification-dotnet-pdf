using Syncfusion.Drawing;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Interactive;

namespace DocumentVerification.Services;

public class ApplicationFormModel
{
    public static readonly string[] Genders = ["Male", "Female", "Other"];
    public static readonly string[] Cities = ["Bengaluru", "Chennai", "Hyderabad", "Mumbai", "Delhi"];

    public string Name { get; set; } = "Priya Sharma";
    public string Email { get; set; } = "priya.sharma@example.com";
    public string Gender { get; set; } = "Female";
    public DateTime DateOfBirth { get; set; } = new DateTime(1994, 3, 12);
    public string ComingFrom { get; set; } = "Bengaluru";
    public bool Newsletter { get; set; } = true;
}

public class FormGenerationService
{
    private const float Margin = 40;

    // Builds a fillable AcroForm from scratch with the entered values. The fields stay editable.
    public byte[] Generate(ApplicationFormModel model)
    {
        PdfDocument document = new PdfDocument();
        try
        {
            document.PageSettings.Size = PdfPageSize.A4;
            document.PageSettings.Margins.All = Margin;
            PdfPage page = document.Pages.Add();
            PdfGraphics graphics = page.Graphics;
            float width = page.GetClientSize().Width;

            PdfFont titleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 18, PdfFontStyle.Bold);
            PdfFont labelFont = new PdfStandardFont(PdfFontFamily.Helvetica, 11, PdfFontStyle.Bold);
            PdfFont textFont = new PdfStandardFont(PdfFontFamily.Helvetica, 11);
            PdfFont smallFont = new PdfStandardFont(PdfFontFamily.Helvetica, 9);

            // Header
            graphics.DrawRectangle(new PdfSolidBrush(Color.FromArgb(255, 0x3B, 0x5B, 0xDB)), new RectangleF(0, 0, width, 44));
            graphics.DrawString("APPLICATION FORM", titleFont, PdfBrushes.White, new PointF(12, 13));
            graphics.DrawString("Fill in the fields below. You can edit any value in a PDF viewer.", smallFont, PdfBrushes.Black, new PointF(0, 54));

            const float labelX = 0;
            const float fieldX = 150;
            float y = 90;

            // Name
            graphics.DrawString("Name", labelFont, PdfBrushes.Black, new PointF(labelX, y + 4));
            document.Form.Fields.Add(new PdfTextBoxField(page, "Name")
            {
                Bounds = new RectangleF(fieldX, y, 250, 22),
                Text = model.Name
            });
            y += 40;

            // Email
            graphics.DrawString("Email", labelFont, PdfBrushes.Black, new PointF(labelX, y + 4));
            document.Form.Fields.Add(new PdfTextBoxField(page, "Email")
            {
                Bounds = new RectangleF(fieldX, y, 250, 22),
                Text = model.Email
            });
            y += 40;

            // Gender
            graphics.DrawString("Gender", labelFont, PdfBrushes.Black, new PointF(labelX, y + 4));
            PdfRadioButtonListField gender = new PdfRadioButtonListField(page, "Gender");
            for (int i = 0; i < ApplicationFormModel.Genders.Length; i++)
            {
                float x = fieldX + i * 80;
                gender.Items.Add(new PdfRadioButtonListItem(ApplicationFormModel.Genders[i]) { Bounds = new RectangleF(x, y + 3, 14, 14) });
                graphics.DrawString(ApplicationFormModel.Genders[i], textFont, PdfBrushes.Black, new PointF(x + 20, y + 4));
            }
            gender.SelectedIndex = Array.IndexOf(ApplicationFormModel.Genders, model.Gender);
            document.Form.Fields.Add(gender);
            y += 40;

            // Date of birth
            graphics.DrawString("Date of Birth", labelFont, PdfBrushes.Black, new PointF(labelX, y + 4));
            document.Form.Fields.Add(new PdfTextBoxField(page, "DateOfBirth")
            {
                Bounds = new RectangleF(fieldX, y, 250, 22),
                Text = model.DateOfBirth.ToString("dd/MM/yyyy")
            });
            y += 40;

            // Coming from
            graphics.DrawString("Coming from", labelFont, PdfBrushes.Black, new PointF(labelX, y + 4));
            PdfComboBoxField comingFrom = new PdfComboBoxField(page, "ComingFrom")
            {
                Bounds = new RectangleF(fieldX, y, 250, 22)
            };
            foreach (string city in ApplicationFormModel.Cities)
            {
                comingFrom.Items.Add(new PdfListFieldItem(city, city));
            }
            comingFrom.SelectedIndex = Array.IndexOf(ApplicationFormModel.Cities, model.ComingFrom);
            document.Form.Fields.Add(comingFrom);
            y += 40;

            // Newsletter
            graphics.DrawString("Newsletter", labelFont, PdfBrushes.Black, new PointF(labelX, y + 4));
            document.Form.Fields.Add(new PdfCheckBoxField(page, "Newsletter")
            {
                Bounds = new RectangleF(fieldX, y + 3, 14, 14),
                Checked = model.Newsletter
            });
            graphics.DrawString("Send me the newsletter", textFont, PdfBrushes.Black, new PointF(fieldX + 20, y + 4));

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
