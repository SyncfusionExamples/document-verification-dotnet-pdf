using Microsoft.AspNetCore.Http.Features;
using DocumentVerification.Services;

var builder = WebApplication.CreateBuilder(args);

// The key comes from appsettings.json or the SyncfusionLicenseKey environment variable
// (environment variables override appsettings.json). Never commit a real key.
Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(
    builder.Configuration["SyncfusionLicenseKey"]);

const long MaxUploadBytes = 25 * 1024 * 1024; // 25 MB
builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = MaxUploadBytes);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = MaxUploadBytes);

builder.Services.AddRazorPages();
builder.Services.AddSingleton<TextExtractionService>();
builder.Services.AddSingleton<FormDataService>();
builder.Services.AddSingleton<SignatureValidationService>();
builder.Services.AddSingleton<FormGenerationService>();
builder.Services.AddSingleton<OcrService>();

var app = builder.Build();

// Serve the app under /document-verification-dotnet-pdf (matches <base href> in _Layout.cshtml)
app.UsePathBase("/document-verification-dotnet-pdf");

app.UseStaticFiles();
app.MapRazorPages();

app.Run();
