# Quick Commands Reference for Redis Testing

## Start the services
docker-compose up --build -d

## View logs (watch for CACHE HIT/MISS)
docker-compose logs -f api

## Access Redis CLI
docker exec -it chinese-sale-redis redis-cli

## Redis CLI Commands:
# View all keys
KEYS *

# Get a specific cache value
GET "ChineseSale_gifts-all-category:null-price:null"

# Check TTL (time to live)
TTL "ChineseSale_gifts-all-category:null-price:null"

# Clear all cache
FLUSHALL

# Monitor Redis in real-time
MONITOR

# Get Redis info
INFO

## Test the cache with PowerShell
.\test-redis-cache.ps1

## Manual testing with curl
curl -i http://localhost:5000/api/gift

## Stop services
docker-compose down

## Stop and remove all data
docker-compose down -v
