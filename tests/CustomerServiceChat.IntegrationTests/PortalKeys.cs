using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Hosting;

namespace CustomerServiceChat.IntegrationTests;

// Every fixture owns its data protection directory and private wrapping certificate.
// Nothing is installed in a certificate store or trusted by the machine.
internal sealed class PortalKeys : IDisposable
{
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("support-keys-");
    private readonly string password = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    private readonly string certificate;
    internal string Ring { get; }

    public PortalKeys()
    {
        Ring = root.CreateSubdirectory("ring").FullName;
        certificate = Path.Combine(root.FullName, "wrapping.pfx");
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=synthetic-portal", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        var now = DateTimeOffset.UtcNow;
        using var cert = request.CreateSelfSigned(now.AddMinutes(-1), now.AddHours(1));
        File.WriteAllBytes(certificate, cert.Export(X509ContentType.Pkcs12, password));
    }

    public void Configure(IWebHostBuilder host)
    {
        host.UseSetting("PortalKeys:Directory", Ring);
        host.UseSetting("PortalKeys:Certificate", certificate);
        host.UseSetting("PortalKeys:Password", password);
    }

    public void Dispose() => root.Delete(recursive: true);
}
