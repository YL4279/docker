# Angular to .NET HTTPS API Connection Guide

## Problem: Angular Can't Connect to HTTPS API

When Angular tries to connect to `https://localhost:7263`, you might encounter these errors:
- ❌ CORS policy error
- ❌ NET::ERR_CERT_AUTHORITY_INVALID
- ❌ SSL certificate problem

---

## ✅ Solution 1: Trust the Development Certificate (Recommended)

### Step 1: Generate and Trust Certificate
```powershell
# Generate certificate
dotnet dev-certs https -ep $env:USERPROFILE\.aspnet\https\aspnetapp.pfx -p YourSecurePassword123

# Trust it (very important!)
dotnet dev-certs https --trust
```

When prompted, click **"Yes"** to trust the certificate.

### Step 2: Restart Docker
```powershell
docker-compose down
docker-compose up --build -d
```

### Step 3: Test in Browser
Open: https://localhost:7263/swagger

If you see a certificate warning:
1. Click **"Advanced"**
2. Click **"Proceed to localhost (unsafe)"** or **"Accept the Risk"**

This teaches your browser to trust the local certificate.

---

## ✅ Solution 2: Use HTTP Instead (Quick Fix)

If HTTPS is causing issues, use HTTP temporarily:

### In Your Angular Service:
```typescript
http: HttpClient = inject(HttpClient);
BASE_URL: string = 'http://localhost:5000/api/User';  // Use HTTP port
```

**Advantages:**
- ✅ No certificate issues
- ✅ Works immediately
- ✅ Good for development

**Note:** HTTPS is still available on port 7263 if you need it later.

---

## ✅ Solution 3: Fix CORS for HTTPS (Already Done!)

I've updated your `Program.cs` to allow both HTTP and HTTPS connections:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        policy.WithOrigins(
                "http://localhost:4200",      // ✅ Angular HTTP
                "https://localhost:4200",     // ✅ Angular HTTPS
                "https://localhost:7263",     // ✅ API HTTPS
                "http://localhost:5000"       // ✅ API HTTP
              )
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();  // ✅ For authentication
    });
});
```

---

## 🧪 Testing the Connection

### Test 1: Direct Browser Test
```
Open: https://localhost:7263/api/User
```
You should see data or an auth error (but not CORS error).

### Test 2: Angular HTTP Request
```typescript
// In your component or service
this.http.get(`${this.BASE_URL}`).subscribe({
  next: (data) => console.log('✅ Success:', data),
  error: (err) => console.error('❌ Error:', err)
});
```

### Test 3: Check Browser Console
Press `F12` and look for:
- ✅ **200 OK** - Everything works!
- ❌ **CORS error** - CORS not configured (already fixed)
- ❌ **NET::ERR_CERT_AUTHORITY_INVALID** - Certificate not trusted
- ❌ **401 Unauthorized** - Auth needed (this is OK, meanction works)

---

## 🔧 Common Angular Connection Issues

### Issue 1: "CORS policy: No 'Access-Control-Allow-Origin' header"

**Solution:** Already fixed with updated CORS policy. Make sure containers are rebuilt:
```powershell
docker-compose down
docker-compose up --build -d
```

### Issue 2: "NET::ERR_CERT_AUTHORITY_INVALID"

**Solution:**
```powershell
# Trust the certificate
dotnet dev-certs https --trust
```

Then **restart your browser** and **clear cache** (Ctrl+Shift+Delete).

### Issue 3ction refused" or "Cannot connect"

**Check if API is running:**
```powershell
docker-compose ps
```

All containers should show **"Up"** status.

**Check logs:**
```powershell
docker logs chinese-sale-api --tail 30
```

### Issue 4: Mixed Content (HTTP page loading HTTPS resource)

If your Angular runs on HTTP but tries to load HTTPS API, modern browsers may block it.

**Solution A:** Use HTTP for both:
```typescript
BASE_URL = 'http://localhost:5000/api/User';  // ✅ HTTP to HTTP
```

**Solution B:** Use HTTPS for both (requires Angular HTTPS setup):
```powershell
# In Angular project
ng serve --ssl
```
Then:
```typescript
BASE_URL = 'https://localhost:7263/api/User';  // ✅ HTTPS to HTTPS
```

---

## 📋 Quick Troubleshooting Checklist

1. ✅ **Is API running?**
   ```powershell
   docker-compose ps
   # Should show: chinese-sale-api Up
   ```

2. ✅ **Can you access Swagger?**
   - HTTP: http://localhost:5000/swagger
   - HTTPS: https://localhost:7263/swagger

3. ✅ **Is CORS configured?**
   - Already done! Just rebuild: `docker-compose up --build -d`

4. ✅ **Is certificate trusted?**
   ```powershell
   dotnet dev-certs https --check --trust
   ```

5. ✅ **Check browser console** (F12)
   - Look for CORS errors
   - Look for certificate errors

6. ✅ **Try HTTP first**
   ```typescript
   BASE_URL = 'http://localhost:5000/api/User';
   ```

---

## 🎯 Recommended Setup for Development

### Option A: HTTP Only (Simplest)
```typescript
// Angular
BASE_URL = 'http://localhost:5000/api/User';
```
- ✅ No certificate issues
- ✅ No mixed content warnings
- ✅ Fast development

### Option B: HTTPS Only (More Secure)
```typescript
// Angular
BASE_URL = 'https://localhost:7263/api/User';
```
**Requirements:**
1. Trust certificate: `dotnet dev-certs https --trust`
2. Accept certificate in browser once
3. Restart browser

---

## 🧪 Testction Now

```typescript
// Add this to your Angular component
ngOnInit() {
  console.log('🔗 Testing connection to:', this.BASE_URL);
  
  this.http.get(this.BASE_URL).subscribe({
    next: (data) => {
      console.log('✅ API Connection SUCCESS!', data);
    },
    error: (err) => {
      console.error('❌ API Connection FAILED:', err);
      console.error('Status:', err.status);
      console.error('Message:', err.message);
    }
  });
}
```

---

## 🚀 Quick Fix Script

Run this in PowerShell if nothing works:

```powershell
# Complete reset and setup
dotnet dev-certs https --clean
dotnet dev-certs https -ep $env:USERPROFILE\.aspnet\https\aspnetapp.pfx -p YourSecurePassword123
dotnet dev-certs https --trust
docker-compose down
docker-compose up --build -d
Start-Sleep 15
Start-Process "http://localhost:5000/swagger"
Write-Host "✅ Use HTTP URL in Angular: http://localhost:5000/api/User" -ForegroundColor Green
```

---

## 💡 My Recommendation

**For now, use HTTP** to avoid certificate headaches:

```typescript
BASE_URL = 'http://localhost:5000/api/User';
```

Your API supports both HTTP and HTTPS simultaneously, so you can:
- ✅ Develop with HTTP (port 5000)
- ✅ Switch to HTTPS later if needed (port 7263)
- ✅ Everything works the same!

The Redis caching works perfectly on both HTTP and HTTPS! 🚀
