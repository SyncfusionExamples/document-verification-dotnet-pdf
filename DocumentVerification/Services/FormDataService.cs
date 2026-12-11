using System.Text.Json;
using Syncfusion.Pdf.Parsing;
using Syncfusion.Pdf.Interactive;
using Syncfusion.Pdf.Xfa;

namespace DocumentVerification.Services;

public class FormDataService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private record FormField(string name, string type, string value);

    public string ReadFormData(Stream pdf)
    {
        // Try XFA first. If the file is not an XFA form, read it as an AcroForm.
        List<FormField>? xfaFields = TryReadXfa(pdf);
        if (xfaFields != null)
        {
            return ToJson("XFA", xfaFields);
        }

        pdf.Position = 0;
        return ReadAcroForm(pdf);
    }

    // ---------- XFA ----------

    private static List<FormField>? TryReadXfa(Stream pdf)
    {
        try
        {
            PdfLoadedXfaDocument xfaDocument = new PdfLoadedXfaDocument(pdf);
            if (xfaDocument.XfaForm == null || xfaDocument.XfaForm.Fields.Count == 0)
            {
                return null;
            }

            List<FormField> fields = new List<FormField>();
            ReadXfaFields(xfaDocument.XfaForm.Fields, "", fields);
            return fields;
        }
        catch
        {
            return null; // not an XFA document
        }
    }

    private static void ReadXfaFields(PdfLoadedXfaFieldCollection xfaFields, string parentPath, List<FormField> result)
    {
        foreach (PdfLoadedXfaField field in xfaFields)
        {
            string path = parentPath == "" ? field.Name : parentPath + "." + field.Name;

            if (field is PdfLoadedXfaForm subform)
            {
                ReadXfaFields(subform.Fields, path, result);
                continue;
            }

            string? value = field switch
            {
                PdfLoadedXfaTextBoxField f => f.Text,
                PdfLoadedXfaNumericField f => f.NumericValue.ToString(),
                PdfLoadedXfaDateTimeField f => f.Value.ToString("yyyy-MM-dd"),
                PdfLoadedXfaCheckBoxField f => f.IsChecked ? "Checked" : "Unchecked",
                PdfLoadedXfaRadioButtonGroup f => f.Fields.OfType<PdfLoadedXfaRadioButtonField>()
                    .FirstOrDefault(r => r.IsChecked)?.Name ?? "",
                PdfLoadedXfaComboBoxField f => f.SelectedValue,
                PdfLoadedXfaListBoxField f => string.Join(", ", f.SelectedItems),
                _ => null
            };

            if (value != null)
            {
                result.Add(new FormField(path, TypeName(field), value));
            }
        }
    }

    // ---------- AcroForm ----------

    private static string ReadAcroForm(Stream pdf)
    {
        PdfLoadedDocument document = new PdfLoadedDocument(pdf);
        try
        {
            if (document.Form == null || document.Form.Fields.Count == 0)
            {
                return ToJson("None", new List<FormField>());
            }

            List<FormField> fields = new List<FormField>();
            foreach (PdfLoadedField field in document.Form.Fields)
            {
                string? value = field switch
                {
                    PdfLoadedTextBoxField f => f.Text,
                    PdfLoadedCheckBoxField f => f.Checked ? "Checked" : "Unchecked",
                    PdfLoadedRadioButtonListField f => f.SelectedValue,
                    PdfLoadedComboBoxField f => f.SelectedValue,
                    PdfLoadedListBoxField f => string.Join(", ", f.SelectedValue),
                    PdfLoadedSignatureField f => f.IsSigned ? "Signed" : "Not signed",
                    _ => null
                };

                if (value != null)
                {
                    fields.Add(new FormField(field.Name, TypeName(field), value));
                }
            }

            return ToJson("AcroForm", fields);
        }
        finally
        {
            document.Close(true);
        }
    }

    // ---------- Helpers ----------

    // "PdfLoadedTextBoxField" -> "TextBox", "PdfLoadedXfaCheckBoxField" -> "CheckBox"
    private static string TypeName(object field) =>
        field.GetType().Name
            .Replace("PdfLoadedXfa", "")
            .Replace("PdfLoaded", "")
            .Replace("Field", "");

    private static string ToJson(string formType, List<FormField> fields) =>
        JsonSerializer.Serialize(new { formType, fields }, JsonOptions);
}
