using System.Security.Cryptography.X509Certificates;
using WeatherServer.Services;

var builder = WebApplication.CreateBuilder(args);

var useValidCert = builder.Configuration.GetValue<bool>("UseValidCertificate");
var certPassword = builder.Configuration.GetValue<string>("CertificatePassword");
var certPath = useValidCert ? builder.Configuration.GetValue<string>("ValidCertificatePath") : builder.Configuration.GetValue<string>("InvalidCertificatePath");

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var certificate = new X509Certificate2(certPath, certPassword);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5001, listenOptions =>
    {
        listenOptions.UseHttps(certificate);
    });
});

builder.Services.AddSingleton<IWeatherService, WeatherService>();
builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

Console.WriteLine($"Сервер запущен на https://localhost:5001");
Console.WriteLine($"Используется сертификат: {(useValidCert ? "ВАЛИДНЫЙ" : "НЕВАЛИДНЫЙ")}");
Console.WriteLine($"Отпечаток: {certificate.Thumbprint}");

app.Run();
