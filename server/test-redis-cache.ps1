# Simple Redis Cache Test
Write-Host "`n=== Redis Cache Test ===" -ForegroundColor Cyan

$baseUrl = "http://localhost:5000"
$endpoint = "$baseUrl/api/category"

Write-Host "`nTesting endpoint: $endpoint" -ForegroundColor Yellow
Write-Host "(Using Invoke-RestMethod to avoid security prompts)`n" -ForegroundColor Gray

# Clear cache first
Write-Host "Clearing cache..." -ForegroundColor Yellow
docker exec chinese-sale-redis redis-cli DEL "ChineseSale_categories-all" | Out-Null

# Test 1: First Request (should hit database)
Write-Host "`n1️⃣  First Request (CACHE MISS expected)" -ForegroundColor Yellow
$time1 = Measure-Command { 
    $data1 = Invoke-RestMethod -Uri $endpoint 
}
Write-Host "   Time: $([math]::Round($time1.TotalMilliseconds, 2)) ms" -ForegroundColor White

# Test 2: Second Request (should hit cache)
Start-Sleep -Seconds 1
Write-Host "`n2️⃣  Second Request (CACHE HIT expected)" -ForegroundColor Green
$time2 = Measure-Command { 
    $data2 = Invoke-RestMethod -Uri $endpoint 
}
Write-Host "   Time: $([math]::Round($time2.TotalMilliseconds, 2)) ms" -ForegroundColor White

# Performance Comparison
Write-Host "`n📊 Performance Comparison:" -ForegroundColor Cyan
Write-Host "   Database (MISS): $([math]::Round($time1.TotalMilliseconds, 2)) ms" -ForegroundColor Yellow
Write-Host "   Redis (HIT):     $([math]::Round($time2.TotalMilliseconds, 2)) ms" -ForegroundColor Green
if ($time2.TotalMilliseconds -gt 0) {
    $speedup = [math]::Round($time1.TotalMilliseconds / $time2.TotalMilliseconds, 1)
    Write-Host "   🚀 $speedup x FASTER!" -ForegroundColor Magenta
}

# Verify in Redis
Write-Host "`n🔍 Verifying in Redis:" -ForegroundColor Cyan
$keys = docker exec chinese-sale-redis redis-cli KEYS "ChineseSale_*"
Write-Host "   Cache keys found: $($keys.Count)" -ForegroundColor White
foreach ($key in $keys) {
    Write-Host "   • $key" -ForegroundColor Gray
}

Write-Host "`n✅ Test Complete!" -ForegroundColor Green
Write-Host "`nTry these commands:" -ForegroundColor Yellow
Write-Host "• View cache: docker exec -it chinese-sale-redis redis-cli" -ForegroundColor White
Write-Host "• Monitor: docker logs chinese-sale-api -f" -ForegroundColor White
Write-Host "• Swagger: http://localhost:5000/swagger`n" -ForegroundColor White
