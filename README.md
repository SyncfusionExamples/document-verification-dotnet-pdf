# Document Verification

A small ASP.NET Core Razor Pages sample (.NET 10) that shows how the Syncfusion .NET PDF Library handles five server-side tasks of a document verification portal. Each task has one page and one small service class that you can copy into your own project.

## What the sample shows

| Page | What it does | Main Syncfusion classes |
|---|---|---|
| Text Extraction | Reads the text layer of the first 5 pages of a PDF | `PdfLoadedDocument`, `PdfLoadedPage.ExtractText()` |
| Form Data | Reads AcroForm and XFA field values and returns JSON | `PdfLoadedXfaDocument`, `PdfLoadedDocument.Form` |
| Signature Validation | Checks integrity, trust chain, OCSP/CRL and changes after signing | `PdfLoadedSignatureField.ValidateSignature` |
| Generate Form | Builds a blank, fillable AcroForm from scratch with default values and downloads it (the fields stay editable) | `PdfDocument`, `PdfTextBoxField`, `PdfRadioButtonListField`, `PdfComboBoxField`, `PdfCheckBoxField` |
| OCR | Reads text from scanned PDFs and JPG/PNG/TIFF images (English) | `OCRProcessor` |

Every page works without choosing a file: it uses a default file from `DocumentVerification/wwwroot/Data`.

## Prerequisites

- .NET 10 SDK
- A Syncfusion license key (community or commercial). Without a key the library adds a trial message to the PDFs it creates, and it shows up in extracted text and OCR results.

Packages (same version for both): `Syncfusion.Pdf.Net.Core` and `Syncfusion.PDF.OCR.Net.Core` 35.2.17.

## Run

Set the license key with an environment variable (it overrides `appsettings.json`). Never commit a key.

```
set SyncfusionLicenseKey=<your key>
dotnet run --project DocumentVerification
```

The app listens on `http://document-verification-dotnet-pdf` (port 80, set in `Properties/launchSettings.json`). Run `add-hosts-entry.cmd` once (it asks for administrator rights) so the name resolves. Or add this line to `C:\Windows\System32\drivers\etc\hosts` yourself, then open the URL.

```
127.0.0.1  document-verification-dotnet-pdf
```

You can also put the key in `DocumentVerification/appsettings.json` (`"SyncfusionLicenseKey"`) on your own machine, but do not commit it.

## Default files

The files in `DocumentVerification/wwwroot/Data` and `wwwroot/TrustedRoots/Demo-Root.cer` are created by a console app. They contain only synthetic data.

```
set SyncfusionLicenseKey=<your key>
dotnet run --project tools/DefaultFilesGenerator
```

Run it with a valid license key, otherwise the files contain the trial message. The generator signs `Signed-Document.pdf` with a new demo certificate every time and writes only the public certificate (`Demo-Root.cer`). The private key stays in memory and is never saved. Do not commit a PFX or private key.

`Form-Data-XFA.pdf` is an extra sample: upload it on the Form Data page to see the XFA path.

The generator uses `Syncfusion.PdfToImageConverter.Net.Core` (not `Syncfusion.PdfToImageConverter.Net`), because the `.Net` package clashes with `Syncfusion.Pdf.Net.Core` (duplicate `Syncfusion.Drawing` types).

## Indian Certifying Authority roots

Signature validation trusts every `.cer` / `.crt` file in `DocumentVerification/wwwroot/TrustedRoots`. To show signatures from Indian CAs as trusted, download the CCA India root certificates from the CCA India website and copy them into this folder, then restart the app.

## Deploy to IIS

1. Install the .NET 10 Hosting Bundle on the server.
2. Publish: `dotnet publish DocumentVerification -c Release -r win-x64`
3. Create the site and set the application pool to **No Managed Code**.
4. Make sure the publish output contains the OCR (Tesseract) files: `libSyncfusionTesseract.dll`, `runtimes/win-x64/native` and `runtimes/tessdata/eng.traineddata`. The app pool identity needs read access to them.
5. Set the `SyncfusionLicenseKey` environment variable for the site.

## Load balancer and revocation checks

- The sample keeps no state, so no sticky sessions are needed. Every node needs the same `TrustedRoots` folder.
- Revocation is checked online. Allow outbound access (or a proxy) to the OCSP/CRL URLs of the CAs. If they cannot be reached, the OCSP status shows as unknown or none.

## Main code locations

- `DocumentVerification/Program.cs`: license key, 25 MB upload limit, service registration
- `DocumentVerification/Services/TextExtractionService.cs`: text of the first 5 pages
- `DocumentVerification/Services/FormDataService.cs`: XFA first, then AcroForm, JSON output
- `DocumentVerification/Services/SignatureValidationService.cs`: loads trusted roots, builds the report
- `DocumentVerification/Services/FormGenerationService.cs`: builds the fillable AcroForm from scratch
- `DocumentVerification/Services/OcrService.cs`: OCR for PDFs and images
- `DocumentVerification/Pages/`: one Razor Page per task
- `tools/DefaultFilesGenerator/Program.cs`: creates the default files
