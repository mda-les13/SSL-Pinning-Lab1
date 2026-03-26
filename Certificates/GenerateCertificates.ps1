$validCertPath = ".\valid-cert.pfx"
$invalidCertPath = ".\invalid-cert.pfx"

$validCertPassword = 'ValidCert123!'
$invalidCertPassword = 'InvalidCert123!'

$validCert = New-SelfSignedCertificate `
    -Subject "CN=WeatherServer" `
    -CertStoreLocation "Cert:\CurrentUser\My" `
    -KeyExportPolicy Exportable `
    -KeyLength 2048 `
    -KeyAlgorithm RSA `
    -HashAlgorithm SHA256 `
    -NotAfter (Get-Date).AddYears(1)

$validCertBytes = $validCert.Export([System.Security.Cryptography.X509Certificates.X509ContentType]::Pfx, $validCertPassword)
[System.IO.File]::WriteAllBytes($validCertPath, $validCertBytes)

$validCertPublic = New-Object System.Security.Cryptography.X509Certificates.X509Certificate2
$validCertPublic.Import($validCertBytes, $validCertPassword, [System.Security.Cryptography.X509Certificates.X509KeyStorageFlags]::Exportable)
$publicKeyString = [Convert]::ToBase64String($validCertPublic.GetPublicKey())
[System.IO.File]::WriteAllText(".\pinned-public-key.txt", $publicKeyString)

Write-Host "✓ Valid certificate created: $validCertPath"
Write-Host "✓ Public key for pinning: .\pinned-public-key.txt"

$invalidCert = New-SelfSignedCertificate `
    -Subject "CN=WeatherServerFake" `
    -CertStoreLocation "Cert:\CurrentUser\My" `
    -KeyExportPolicy Exportable `
    -KeyLength 2048 `
    -KeyAlgorithm RSA `
    -HashAlgorithm SHA256 `
    -NotAfter (Get-Date).AddYears(1)

$invalidCertBytes = $invalidCert.Export([System.Security.Cryptography.X509Certificates.X509ContentType]::Pfx, $invalidCertPassword)
[System.IO.File]::WriteAllBytes($invalidCertPath, $invalidCertBytes)
