using System.Security.Cryptography.X509Certificates;
using System.Text;
using Syncfusion.Pdf.Parsing;
using Syncfusion.Pdf.Security;

namespace DocumentVerification.Services;

public class SignatureValidationService
{
    private readonly X509CertificateCollection _trustedRoots = new();

    // Load every .cer / .crt file in wwwroot/TrustedRoots once, at startup.
    public SignatureValidationService(IWebHostEnvironment env)
    {
        string folder = Path.Combine(env.WebRootPath, "TrustedRoots");
        if (!Directory.Exists(folder)) return;

        foreach (string file in Directory.EnumerateFiles(folder))
        {
            string extension = Path.GetExtension(file).ToLowerInvariant();
            if (extension == ".cer" || extension == ".crt")
            {
                _trustedRoots.Add(X509CertificateLoader.LoadCertificateFromFile(file));
            }
        }
    }

    public string Validate(Stream pdf, string fileName)
    {
        PdfLoadedDocument document = new PdfLoadedDocument(pdf);
        try
        {
            List<PdfLoadedSignatureField> signedFields = new();
            if (document.Form != null)
            {
                foreach (PdfLoadedField field in document.Form.Fields)
                {
                    if (field is PdfLoadedSignatureField signatureField && signatureField.IsSigned)
                    {
                        signedFields.Add(signatureField);
                    }
                }
            }

            if (signedFields.Count == 0)
            {
                return "No digital signatures found in this document.";
            }

            StringBuilder report = new StringBuilder();
            report.AppendLine($"Document          : {fileName}");
            report.AppendLine($"Signatures found  : {signedFields.Count}");

            for (int i = 0; i < signedFields.Count; i++)
            {
                PdfSignatureValidationResult result = signedFields[i].ValidateSignature(_trustedRoots);
                report.AppendLine();
                report.AppendLine($"---------- Signature {i + 1} : {signedFields[i].Name} ----------");
                AppendSignatureDetails(report, result, signedFields[i].Signature.SignedDate);
            }

            return report.ToString();
        }
        finally
        {
            document.Close(true);
        }
    }

    private static void AppendSignatureDetails(StringBuilder report, PdfSignatureValidationResult result, DateTime signedDate)
    {
        X509Certificate2? signer = result.SignerCertificates?.FirstOrDefault()?.Certificate;
        TimeStampInformation? timeStamp = result.TimeStampInformation;

        report.AppendLine($"Signature status  : {result.SignatureStatus}");
        report.AppendLine($"Document modified : {YesNo(result.IsDocumentModified)}");
        report.AppendLine($"Signed by         : {(signer == null ? NotAvailable : signer.GetNameInfo(X509NameType.SimpleName, false))}");
        report.AppendLine($"Issuer            : {(signer == null ? NotAvailable : signer.GetNameInfo(X509NameType.SimpleName, true))}");
        report.AppendLine($"Valid from / to   : {(signer == null ? NotAvailable : $"{signer.NotBefore:dd-MM-yyyy} / {signer.NotAfter:dd-MM-yyyy}")}");
        report.AppendLine($"Signature algorithm : {result.SignatureAlgorithm}");
        report.AppendLine($"Hash algorithm    : {result.DigestAlgorithm}");
        report.AppendLine($"Signing time      : {(timeStamp == null ? signedDate : timeStamp.Time).ToString("dd-MM-yyyy HH:mm")}");
        report.AppendLine($"Timestamp valid   : {(timeStamp == null ? "Not timestamped" : YesNo(timeStamp.IsValid))}");
        report.AppendLine($"OCSP status       : {(result.RevocationResult == null ? NotAvailable : result.RevocationResult.OcspRevocationStatus)}");
        report.AppendLine($"CRL revoked       : {(result.RevocationResult == null ? NotAvailable : YesNo(result.RevocationResult.IsRevokedCRL))}");
        report.AppendLine($"LTV enabled       : {(result.LtvVerificationInfo == null ? NotAvailable : YesNo(result.LtvVerificationInfo.IsLtvEnabled))}");
    }

    private const string NotAvailable = "Not available";

    private static string YesNo(bool value) => value ? "Yes" : "No";
}
