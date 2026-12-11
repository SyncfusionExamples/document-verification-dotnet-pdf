# Document Verification using the Syncfusion .NET PDF Library

This sample is an ASP.NET Core Razor Pages application (.NET 10) that shows how the [Syncfusion .NET PDF Library](https://www.syncfusion.com/document-sdk/net-pdf-library) handles five server-side tasks in a document verification portal. Each task has one page and one small service class that you can copy into your own project.

## Features

| Page | What it does | Main Syncfusion classes |
|---|---|---|
| Text Extraction | Reads the text layer of the first 5 pages of a PDF | `PdfLoadedDocument`, `PdfLoadedPage.ExtractText()` |
| Form Data | Reads AcroForm and XFA field values and returns them as JSON | `PdfLoadedXfaDocument`, `PdfLoadedDocument.Form` |
| Signature Validation | Checks signature integrity, trust chain, OCSP and CRL status, and changes made after signing | `PdfLoadedSignatureField.ValidateSignature` |
| Generate Form | Builds a fillable AcroForm from scratch with default values and downloads it. The fields stay editable. | `PdfDocument`, `PdfTextBoxField`, `PdfRadioButtonListField`, `PdfComboBoxField`, `PdfCheckBoxField` |
| OCR | Reads text from scanned PDFs and JPG, PNG, and TIFF images (English) | `OCRProcessor` |

Every page works without choosing a file. It uses a default file from `DocumentVerification/wwwroot/Data`, which contains synthetic data only. To see the XFA path on the Form Data page, upload `Form-Data-XFA.pdf` from the same folder.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 or later, or Visual Studio Code
- A Syncfusion license key. See [License](#license).

The project uses these NuGet packages:

- `Syncfusion.Pdf.Net.Core`
- `Syncfusion.PDF.OCR.Net.Core`

## How to run the sample

1. Clone this repository and open a terminal in the repository folder.
2. Set your Syncfusion license key as an environment variable. It overrides the value in `appsettings.json`.

   ```powershell
   $env:SyncfusionLicenseKey = "<your license key>"
   ```

   You can also set the `SyncfusionLicenseKey` value in `DocumentVerification/appsettings.json` on your own machine. Don't commit the key.

3. Run the application.

   ```powershell
   dotnet run --project DocumentVerification
   ```

4. Open the application at `http://localhost:5000/document-verification-dotnet-pdf/`. The app is served under the `/document-verification-dotnet-pdf` base path.

## Trusted root certificates

Signature validation trusts every `.cer` and `.crt` file in `DocumentVerification/wwwroot/TrustedRoots`. The folder includes `Demo-Root.cer`, the public certificate that matches the signed sample document. To validate signatures issued by another certificate authority, add its root certificate to this folder and restart the app.

Signature validation checks revocation online. Allow outbound access to the OCSP and CRL URLs of the issuing authority. If the app can't reach them, the OCSP status shows as unknown.

## Project structure

- `DocumentVerification/Program.cs`: license key registration, base path, 25 MB upload limit, and service registration
- `DocumentVerification/Services/TextExtractionService.cs`: extracts text from the first 5 pages
- `DocumentVerification/Services/FormDataService.cs`: reads XFA fields first, then AcroForm fields, and returns JSON
- `DocumentVerification/Services/SignatureValidationService.cs`: loads the trusted roots and builds the validation report
- `DocumentVerification/Services/FormGenerationService.cs`: builds the fillable AcroForm
- `DocumentVerification/Services/OcrService.cs`: runs OCR on PDFs and images
- `DocumentVerification/Pages/`: one Razor Page for each task

## Resources

- [Syncfusion .NET PDF Library](https://www.syncfusion.com/document-sdk/net-pdf-library)
- [.NET PDF Library documentation](https://help.syncfusion.com/document-processing/pdf/pdf-library/net/overview)
- [Syncfusion Document SDK](https://help.syncfusion.com/document-processing/introduction)

## Support and feedback

- For help, [create a support ticket](https://support.syncfusion.com/support/tickets/create) or ask in the [Syncfusion forums](https://www.syncfusion.com/forums).
- To request a feature, use the [feedback portal](https://www.syncfusion.com/feedback).

## License

This sample uses Syncfusion libraries, which require a valid license key. A license is available through a paid plan or the free [Community License](https://www.syncfusion.com/products/communitylicense) for qualifying individuals and small businesses. Without a key, the library adds a trial message to the PDFs it creates, and the message also appears in extracted text and OCR results. See [licensing](https://help.syncfusion.com/common/essential-studio/licensing/overview) for how to generate and register a key.

Syncfusion is a commercial product. A [Syncfusion Software License Agreement](https://www.syncfusion.com/content/downloads/syncfusion_license.pdf) applies to its use.
