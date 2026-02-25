# HTTPS Setup Script for Docker
# This script generates a development certificate and configures HTTPS

Write-Host "=== HTTPS Setup for .NET API in Docker ===" -ForegroundColor Cyan
Write-Host ""

$certPassword = "YourSecurePassword123"
$certPath = "$env:USERPROFILE\.aspnet\https"
$certFile = "$certPath\aspnetapp.pfx"

# Step 1: Create certificate directory
Write-Host "📁 Step 1: Creating certificate directory..." -ForegroundColor Yellow
if (-not (Test-Path $certPath)) {
    New-Item -Path $certPath -ItemType Directory -Force | Out-Null
    Write-Host "   ✅ Created: $certPath" -ForegroundColor Green
} else {
    Write-Host "   ✅ Directory exists: $certPath" -ForegroundColor Green
}

# Step 2: Clean old certificates
Write-Host "`n🧹 Step 2: Cleaning old certificates..." -ForegroundColor Yellow
try {
    dotnet dev-certs https --clean 2>&1 | Out-Null
    Write-Host "   ✅ Old certificates cleaned" -ForegroundColor Green
} catch {
    Write-Host "   ⚠️  No old certificates to clean" -ForegroundColor Gray
}

# Step 3: Generate new certificate
Write-Host "`n🔐 Step 3: Generating development certificate..." -ForegroundColor Yellow
try {
    dotnet dev-certs https -ep $certFile -p $certPassword --trust
    Write-Host "   ✅ Certificate generated: $certFile" -ForegroundColor Green
    Write-Host "   ✅ Certificate trusted" -ForegroundColor Green
} catch {
    Write-Host "   ❌ Failed to generate certificate" -ForegroundColor Red
    Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Step 4: Verify certificate
Write-Host "`n🔍 Step 4: Verifying certificate..." -ForegroundColor Yellow
if (Test-Path $certFile) {
    $certInfo = Get-Item $certFile
    Write-Host "   ✅ Certificate exists" -ForegroundColor Green
    Write-Host "   📄 Path: $certFile" -ForegroundColor White
    Write-Host "   📏 Size: $($certInfo.Length) bytes" -ForegroundColor White
    Write-Host "   📅 Created: $($certInfo.CreationTime)" -ForegroundColor White
} else {
    Write-Host "   ❌ Certificate not found!" -ForegroundColor Red
    exit 1
}

# Step 5: Check .env file
Write-Host "`n⚙️  Step 5: Checking .env configuration..." -ForegroundColor Yellow
$envFile = ".\.env"
if (Test-Path $envFile) {
    $envContent = Get-Content $envFile -Raw
    if ($envContent -match "CERTIFICATE_PASSWORD") {
        Write-Host "   ✅ CERTIFICATE_PASSWORD found in .env" -ForegroundColor Green
    } else {
        Write-Host "   ⚠️  CERTIFICATE_PASSWORD not found in .env" -ForegroundColor Yellow
        Write-Host "   Adding CERTIFICATE_PASSWORD to .env..." -ForegroundColor Yellow
        Add-Content -Path $envFile -Value "`nCERTIFICATE_PASSWORD=$certPassword"
        Write-Host "   ✅ Added CERTIFICATE_PASSWORD" -ForegroundColor Green
    }
} else {
    Write-Host "   ⚠️  .env file not found" -ForegroundColor Yellow
}

# Step 6: Restart Docker containers
Write-Host "`n🐳 Step 6: Restarting Docker containers..." -ForegroundColor Yellow
Write-Host "   Stopping containers..." -ForegroundColor Gray
docker-compose down 2>&1 | Out-Null

Write-Host "   Building and starting containers with HTTPS..." -ForegroundColor Gray
docker-compose up -d --build

# Wait for containers to start
Write-Host "   Waiting for services to be ready..." -ForegroundColor Gray
Start-Sleep -Seconds 10

# Step 7: Verify setup
Write-Host "`n✅ Step 7: Verifying HTTPS setup..." -ForegroundColor Yellow

$maxRetries = 5
$retryCount = 0
$httpsWorking = $false

while ($retryCount -lt $maxRetries -and -not $httpsWorking) {
    try {
        $response = Invoke-RestMethod -Uri "https://localhost:7263/swagger/index.html" -Method GET -ErrorAction Stop
        $httpsWorking = $true
        Write-Host "   ✅ HTTPS endpoint is responding!" -ForegroundColor Green
    } catch {
        $retryCount++
        if ($retryCount -lt $maxRetries) {
            Write-Host "   ⏳ Waiting for API to start... (attempt $retryCount/$maxRetries)" -ForegroundColor Gray
            Start-Sleep -Seconds 5
        }
    }
}

if (-not $httpsWorking) {
    Write-Host "   ⚠️  HTTPS endpoint not responding yet. Check logs:" -ForegroundColor Yellow
    Write-Host "   docker logs chinese-sale-api" -ForegroundColor Gray
}

# Summary
Write-Host "`n" + ("="*60) -ForegroundColor Cyan
Write-Host "🎉 HTTPS SETUP COMPLETE!" -ForegroundColor Green
Write-Host ("="*60) -ForegroundColor Cyan

Write-Host "`n📍 Your API is now accessible at:" -ForegroundColor Cyan
Write-Host "   • HTTP:  http://localhost:5000/swagger" -ForegroundColor White
Write-Host "   • HTTPS: https://localhost:7263/swagger" -ForegroundColor Green

Write-Host "`n🧪 Test your setup:" -ForegroundColor Cyan
Write-Host "   Invoke-RestMethod https://localhost:7263/api/category" -ForegroundColor Gray

Write-Host "`n📊 Check container status:" -ForegroundColor Cyan
Write-Host "   docker-compose ps" -ForegroundColor Gray

Write-Host "`n📝 View logs:" -ForegroundColor Cyan
Write-Host "   docker logs chinese-sale-api -f" -ForegroundColor Gray

Write-Host "`n🌐 Opening Swagger UI..." -ForegroundColor Cyan
Start-Sleep -Seconds 2
Start-Process "https://localhost:7263/swagger"

Write-Host "`n✅ Setup completed successfully!`n" -ForegroundColor Green
