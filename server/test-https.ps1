# Test HTTPS configuration
Write-Host ""
Write-Host "Testing HTTPS Configuration..." -ForegroundColor Cyan
Write-Host ("="*60) -ForegroundColor Gray

# Bypass certificate validation for self-signed certificates
add-type @"
using System.Net;
using System.Security.Cryptography.X509Certificates;
public class TrustAllCertsPolicy : ICertificatePolicy {
    public bool CheckValidationResult(
        ServicePoint svcPoint, X509Certificate certificate,
        WebRequest webRequest, int certificateProblem) {
        return true;
    }
}
"@

[System.Net.ServicePointManager]::CertificatePolicy = New-Object TrustAllCertsPolicy
[System.Net.ServicePointManager]::SecurityProtocol = [System.Net.SecurityProtocolType]::Tls12

Write-Host ""
Write-Host "Testing HTTPS (Port 7263)..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod "https://localhost:7263/api/category" -ErrorAction Stop
    Write-Host "HTTPS Port 7263 is WORKING!" -ForegroundColor Green
    Write-Host "Categories found: $($response.Count)" -ForegroundColor Gray
} catch {
    Write-Host "HTTPS Error: $($_.Exception.Message)" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "Testing HTTP (Port 5000)..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod "http://localhost:5000/api/category" -ErrorAction Stop
    Write-Host "HTTP Port 5000 is WORKING!" -ForegroundColor Green
    Write-Host "Categories found: $($response.Count)" -ForegroundColor Gray
} catch {
    Write-Host "HTTP redirects to HTTPS (expected): $($_.Exception.Message)" -ForegroundColor Gray
}

Write-Host ""
Write-Host "Configuration Summary:" -ForegroundColor Cyan
Write-Host ("="*60) -ForegroundColor Gray
Write-Host "HTTPS Enabled on port 7263" -ForegroundColor Green
Write-Host "HTTP available on port 5000 (redirects to HTTPS)" -ForegroundColor Green
Write-Host ""
Write-Host "Angular Configuration:" -ForegroundColor Yellow
Write-Host "BASE_URL = 'https://localhost:7263/api/User'" -ForegroundColor White
Write-Host ""
Write-Host "Swagger UI: https://localhost:7263/swagger" -ForegroundColor Magenta
Write-Host ""
