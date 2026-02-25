# Redis Caching Exercise - Complete Implementation

## ✅ What Was Implemented

### 1. Docker Configuration
Added Redis service to `docker-compose.yml`:
- **Image**: `redis:7-alpine` (lightweight Alpine Linux version)
- **Port**: 6379 (standard Redis port)
- **Health Check**: Automatic ping check to ensure Redis is ready
- **Persistent Volume**: `redis_data` for data persistence
- **Network**: Connected to `chinese-sale-network` with API and SQL Server

### 2. .NET Configuration
- **Package Installed**: `Microsoft.Extensions.Caching.StackExchangeRedis`
- **Configuration**: Added in `Program.cs` with connection string from environment variable
- **Instance Name**: `ChineseSale_` prefix for all cache keys

### 3. Caching Implementation in GiftController
Implemented caching in the `GET /api/gift` endpoint with:
- **Cache Key**: Dynamic based on filters (category, ticketPrice)
- **TTL**: 5 minutes (300 seconds)
- **Logging**: Clear indication of CACHE HIT ✅ or CACHE MISS ❌
- **HTTP Header**: `X-Cache` header shows HIT or MISS status

---

## 🚀 How to Run

### Step 1: Start All Services
```bash
cd "c:\Users\User\Desktop\Chinese Sale\server"
docker-compose up --build
```

You should see 3 containers starting:
- ✅ `chinese-sale-db` (SQL Server)
- ✅ `chinese-sale-redis` (Redis)
- ✅ `chinese-sale-api` (Your API)

### Step 2: Apply Database Migrations (if needed)
```bash
docker-compose exec api dotnet ef database update
```

### Step 3: Access the API
- **Swagger UI**: http://localhost:5000/swagger
- **API Endpoint**: http://localhost:5000/api/gift

---

## 🧪 Testing the Cache

### Test 1: Basic Cache Functionality

#### First Request (CACHE MISS)
```bash
curl -X GET "http://localhost:5000/api/gift" -i
```

**Expected Result:**
- Response Header: `X-Cache: MISS`
- API Log: `❌ CACHE MISS: Fetching gifts from database`
- Response time: ~10-50ms (database query)

#### Second Request (CACHE HIT)
```bash
curl -X GET "http://localhost:5000/api/gift" -i
```

**Expected Result:**
- Response Header: `X-Cache: HIT`
- API Log: `✅ CACHE HIT: Returning gifts from Redis cache`
- Response time: ~1ms (from Redis)

### Test 2: Cache with Different Filters

Each filter combination creates a different cache key:

```bash
# Request 1: No filters
curl "http://localhost:5000/api/gift"

# Request 2: With category filter (different cache key)
curl "http://localhost:5000/api/gift?category=Electronics"

# Request 3: With price filter (different cache key)
curl "http://localhost:5000/api/gift?ticketPrice=100"

# Request 4: Both filters (different cache key)
curl "http://localhost:5000/api/gift?category=Electronics&ticketPrice=100"
```

Each combination will have its own cache entry!

### Test 3: Verify Cache in Redis CLI

#### Access Redis container
```bash
docker exec -it chinese-sale-redis redis-cli
```

#### Inside Redis CLI, run:
```redis
# See all cache keys
KEYS *

# Example output:
# 1) "ChineseSale_gifts-all-category:null-price:null"
# 2) "ChineseSale_gifts-all-category:Electronics-price:null"

# View specific cache content
GET "ChineseSale_gifts-all-category:null-price:null"

# Check TTL (Time To Live)
TTL "ChineseSale_gifts-all-category:null-price:null"

# See how long until expiration (in seconds)
# Returns: 267 (means 267 seconds remaining, out of 300)

# Exit Redis CLI
EXIT
```

### Test 4: Cache Expiration

```bash
# 1. Make a request
curl "http://localhost:5000/api/gift"

# 2. Check TTL in Redis
docker exec -it chinese-sale-redis redis-cli TTL "ChineseSale_gifts-all-category:null-price:null"

# 3. Wait 5 minutes

# 4. Make the same request again - should be CACHE MISS
curl -i "http://localhost:5000/api/gift"
# Response Header: X-Cache: MISS
```

### Test 5: Performance Comparison

Using PowerShell to measure response time:

```powershell
# First request (CACHE MISS)
Measure-Command { Invoke-RestMethod "http://localhost:5000/api/gift" }
# TotalMilliseconds: ~15-50ms (from database)

# Second request (CACHE HIT)
Measure-Command { Invoke-RestMethod "http://localhost:5000/api/gift" }
# TotalMilliseconds: ~1-5ms (from Redis)
```

**Expected Performance Improvement: 10-50x faster! 🚀**

---

## 📊 Viewing Logs

### View API Logs (to see CACHE HIT/MISS)
```bash
docker-compose logs -f api
```

**Look for:**
```
✅ CACHE HIT: Returning gifts from Redis cache. Key: gifts-all-category:null-price:null
```
or
```
❌ CACHE MISS: Fetching gifts from database. Key: gifts-all-category:null-price:null
💾 Data cached successfully. TTL: 5 minutes. Key: gifts-all-category:null-price:null
```

### View Redis Logs
```bash
docker-compose logs -f redis
```

---

## 🔧 Advanced Testing

### Manually Clear Cache
```bash
docker exec -it chinese-sale-redis redis-cli FLUSHALL
```

### Monitor Redis in Real-Time
```bash
docker exec -it chinese-sale-redis redis-cli MONITOR
```

Then make API requests and watch Redis operations live!

### Check Redis Memory Usage
```bash
docker exec -it chinese-sale-redis redis-cli INFO memory
```

---

## 🎯 What You Learned

1. ✅ **Docker Compose Multi-Service Setup**: Redis + SQL Server + .NET API
2. ✅ **Distributed Caching**: Using IDistributedCache interface
3. ✅ **Cache Keys**: Creating unique keys based on query parameters
4. ✅ **TTL (Time To Live)**: Setting cache expiration
5. ✅ **Cache Strategies**: Implementing Cache-Aside pattern
6. ✅ **Performance**: 10-50x performance improvement for cached requests
7. ✅ **Monitoring**: Using logs and Redis CLI for debugging

---

## 📝 Key Concepts

### Why Redis?
- **In-Memory**: All data stored in RAM = extremely fast (< 1ms)
- **Distributed**: Can be shared across multiple API instances
- **Persistent**: Can save data to disk (optional)

### When to Use Cache?
- ✅ Frequently accessed data (e.g., product lists, categories)
- ✅ Data that doesn't change often
- ✅ Expensive database queries
- ❌ Don't cache: user-specific data, frequently changing data

### Cache-Aside Pattern (What We Implemented)
1. Check cache first
2. If found (HIT) → return cached data
3. If not found (MISS) → query database
4. Save result to cache for next time

---

## ⚠️ Important Notes

1. **Cache Invalidation**: When data changes (POST, PUT, DELETE), you should clear related cache entries
2. **Memory Limits**: Redis stores everything in RAM - don't cache too much data
3. **Serialization**: We use `System.Text.Json` - make sure your DTOs are serializable
4. **Error Handling**: If Redis is down, the app should still work (graceful degradation)

---

## 🎁 Bonus: Add Cache Invalidation

When gifts are modified, clear the cache:

```csharp
// In POST/PUT/DELETE methods, add:
await _cache.RemoveAsync($"gifts-all-category:null-price:null");
// Or clear all gift-related keys
```

Would you like me to implement automatic cache invalidation? Let me know! 🚀
