# HTTPS Setup Guide for Docker

## Prerequisites
Make sure you have .NET SDK installed on your Windows machine.

## Step 1: Generate Development Certificate

Run these commands in PowerShell:

```powershell
# Navigate to your project directory
cd "c:\Users\User\Desktop\Chinese Sale\server"

# Clean existing certificates (optional, if you have issues)
dotnet dev-certs https --clean

# Generate new development certificate
dotnet dev-certs https -ep $env:USERPROFILE\.aspnet\https\aspnetapp.pfx -p YourSecurePassword123

# Trust the certificate
dotnet dev-certs https --trust
```

**Note:** The password `YourSecurePassword123` should match the `CERTIFICATE_PASSWORD` in your `.env` file.

## Step 2: Verify Certificate Location

The certificate should be created at:
```
C:\Users\User\.aspnet\https\aspnetapp.pfx
```

Verify it exists:
```powershell
Test-Path "$env:USERPROFILE\.aspnet\https\aspnetapp.pfx"
# Should return: True
```

## Step 3: Restart Docker Containers

```powershell
# Stop current containers
docker-compose down

# Start with new HTTPS configuration
docker-compose up --build -d
```

## Step 4: Test HTTPS

### Access your API:
- **HTTPS**: https://localhost:7263/swagger
- **HTTP**: http://localhost:5000/swagger

### Test with PowerShell:
```powershell
# Test HTTPS endpoint
Invoke-RestMethod https://localhost:7263/api/category

# Test HTTP endpoint (still works)
Invoke-RestMethod http://localhost:5000/api/category
```

## Port Configuration

| Protocol | Host Port | Container Port | URL |
|----------|-----------|----------------|-----|
| HTTP     | 5000      | 80            | http://localhost:5000 |
| HTTPS    | 7263      | 443           | https://localhost:7263 |

## Troubleshooting

### Certificate Not Found Error
If you get "certificate not found" error:

1. Check certificate exists:
   ```powershell
   ls $env:USERPROFILE\.aspnet\https\
   ```

2. Regenerate certificate:
   ```powershell
   dotnet dev-certs https --clean
   dotnet dev-certs https -ep $env:USERPROFILE\.aspnet\https\aspnetapp.pfx -p YourSecurePassword123
   dotnet dev-certs https --trust
   ```

### Certificate Password Mismatch
If you get password errors:

1. Check `.env` file has correct password:
   ```
   CERTIFICATE_PASSWORD=YourSecurePassword123
   ```

2. Regenerate certificate with matching password

### Port Already in Use
If port 7263 is already in use, change it in `docker-compose.yml`:
```yaml
ports:
  - "7264:443"  # Change 7263 to any available port
```

And update `ASPNETCORE_HTTPS_PORT` environment variable:
```yaml
- ASPNETCORE_HTTPS_PORT=7264
```

## Security Notes

### For Development:
- ✅ Current setup with dev certificates is perfect
- ✅ Self-signed certificate is automatically trusted

### For Production:
- ❌ Don't use dev certificates
- ✅ Use real SSL certificates (Let's Encrypt, commercial CA)
- ✅ Store certificates securely (Azure Key Vault, Docker Secrets)

## Quick Start Command

```powershell
# Generate certificate and start everything
dotnet dev-certs https -ep $env:USERPROFILE\.aspnet\https\aspnetapp.pfx -p YourSecurePassword123
dotnet dev-certs https --trust
docker-compose down
docker-compose up --build -d
Start-Process "https://localhost:7263/swagger"
```

## Verify HTTPS is Working

```powershell
# Check containers are running
docker-compose ps

# Check API logs
docker logs chinese-sale-api --tail 30

# Test both HTTP and HTTPS
Write-Host "Testing HTTP..." -ForegroundColor Yellow
Invoke-RestMethod http://localhost:5000/api/category | Select-Object -First 1

Write-Host "`nTesting HTTPS..." -ForegroundColor Green
Invoke-RestMethod https://localhost:7263/api/category | Select-Object -First 1

Write-Host "`n✅ Both HTTP and HTTPS are working!" -ForegroundColor Green
```

## Docker Compose Configuration Summary

Your `docker-compose.yml` now includes:

- ✅ HTTP on port 5000 (maps to container port 80)
- ✅ HTTPS on port 7263 (maps to container port 443)
- ✅ Certificate mounted from `~/.aspnet/https`
- ✅ Certificate password from environment variable
- ✅ Both protocols supported simultaneously

The API will be accessible via:
- Swagger HTTP: http://localhost:5000/swagger
- Swagger HTTPS: https://localhost:7263/swagger
