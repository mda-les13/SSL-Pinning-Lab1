using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace WeatherClient.Services
{
    public class SslPinningHandler : HttpClientHandler
    {
        private readonly string _expectedPublicKey;
        private readonly ILogger<SslPinningHandler>? _logger;

        public SslPinningHandler(string pinnedPublicKey, ILogger<SslPinningHandler>? logger = null)
        {
            _expectedPublicKey = pinnedPublicKey.Trim();
            _logger = logger;

            CheckCertificateRevocationList = true;
            ClientCertificateOptions = ClientCertificateOption.Manual;

            ServerCertificateCustomValidationCallback = ValidateCertificate;

            _logger?.LogInformation("🔐 SSL Pinning Handler initialized");
            _logger?.LogInformation($"🔑 Expected public key length: {_expectedPublicKey.Length}");
        }

        private bool ValidateCertificate(HttpRequestMessage? message, X509Certificate2? certificate, X509Chain? chain, SslPolicyErrors sslPolicyErrors)
        {
            _logger?.LogInformation("🔍 Certificate validation started...");

            if (certificate == null)
            {
                _logger?.LogError("❌ VALIDATION FAILED: Certificate is NULL");
                return false;
            }

            _logger?.LogInformation($"📜 Certificate Subject: {certificate.Subject}");
            _logger?.LogInformation($"📜 Certificate Thumbprint: {certificate.Thumbprint}");
            _logger?.LogInformation($"📜 Certificate Issuer: {certificate.Issuer}");
            _logger?.LogInformation($"📜 SSL Policy Errors: {sslPolicyErrors}");

            string serverPublicKey;
            try
            {
                serverPublicKey = Convert.ToBase64String(certificate.GetPublicKey());
                _logger?.LogInformation($"🔑 Server public key length: {serverPublicKey.Length}");
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "❌ Failed to extract public key from certificate");
                return false;
            }

            _logger?.LogInformation($"🔑 Expected (first 60): {_expectedPublicKey.Substring(0, Math.Min(60, _expectedPublicKey.Length))}...");
            _logger?.LogInformation($"🔑 Server   (first 60): {serverPublicKey.Substring(0, Math.Min(60, serverPublicKey.Length))}...");

            if (serverPublicKey != _expectedPublicKey)
            {
                _logger?.LogError("❌ VALIDATION FAILED: Public key mismatch!");
                _logger?.LogError("❌ SSL Pinning rejected the server certificate");
                return false;
            }

            _logger?.LogInformation("✅ VALIDATION SUCCESS: Certificate accepted");
            return true;
        }
    }
}
