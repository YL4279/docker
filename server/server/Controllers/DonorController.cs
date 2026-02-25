using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using server.BLL.Interface;
using server.Models.DTO;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonorController : ControllerBase
    {
        private readonly IDonorService _donorService;
        private readonly ILogger<DonorController> _logger;
        private readonly IDistributedCache _cache;
        
        public DonorController(IDonorService donorService, ILogger<DonorController> logger, IDistributedCache cache)
        {
            this._donorService = donorService;
            this._logger = logger;
            this._cache = cache;
        }

        // GET: api/<DonorController>
        [HttpGet]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<IEnumerable<DonorDTO>>> Get([FromQuery] string? name, [FromQuery] string? email, [FromQuery] string? giftName)
        {
            // Create cache key based on filters
            var cacheKey = $"donors-all-name:{name ?? "null"}-email:{email ?? "null"}-gift:{giftName ?? "null"}";
            
            // Try to get from cache
            var cachedData = await _cache.GetStringAsync(cacheKey);
            
            if (!string.IsNullOrEmpty(cachedData))
            {
                _logger.LogInformation("✅ CACHE HIT: Returning donors from Redis cache. Key: {CacheKey}", cacheKey);
                var cachedDonors = JsonSerializer.Deserialize<IEnumerable<DonorDTO>>(cachedData);
                Response.Headers.Add("X-Cache", "HIT");
                return Ok(cachedDonors);
            }
            
            // Cache MISS - fetch from database
            _logger.LogWarning("❌ CACHE MISS: Fetching donors from database. Key: {CacheKey}", cacheKey);
            _logger.LogInformation("Fetching all donors ");
            var donors = await _donorService.GetDonors(name, email, giftName);
            
            // Save to cache with 5 minutes expiration
            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            };
            
            var serializedData = JsonSerializer.Serialize(donors);
            await _cache.SetStringAsync(cacheKey, serializedData, cacheOptions);
            
            _logger.LogInformation("💾 Donors cached successfully. TTL: 5 minutes. Key: {CacheKey}", cacheKey);
            Response.Headers.Add("X-Cache", "MISS");
            
            return Ok(donors);
        }

        // GET api/<DonorController>/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<DonorDTO?>> Get(int id)
        {
            _logger.LogInformation($"Fetching donor with id: {id}");
            var donor = await _donorService.GetDonorById(id);
            return Ok(donor);
        }



        // POST api/<DonorController>
        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult> Post([FromBody] DonorDTO donorDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _logger.LogInformation($"Adding new donor: {donorDTO.FirstName} {donorDTO.LastName}");
            _logger.LogDebug($"debug - Donor details :{donorDTO.FirstName} - {donorDTO.LastName} ");
            await _donorService.Post(donorDTO);
            
            // Invalidate donor caches
            await InvalidateDonorCaches();
            
            return CreatedAtAction(nameof(Get), new { id = donorDTO.Id }, donorDTO);
        }

        // PUT api/<DonorController>/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult> Put(int id, [FromBody] DonorDTO donorDTO)
        {
            _logger.LogInformation($"Updating donor id: {id}");
            _logger.LogDebug($"put Donor: {donorDTO.FirstName} {donorDTO.LastName}");
            var updated = await _donorService.Put(id, donorDTO);
            
            // Invalidate donor caches
            await InvalidateDonorCaches();
            
            return Ok(updated);
        }

        // DELETE api/<DonorController>/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation($"Deleting donor id: {id}");
            await _donorService.Delete(id);
            
            // Invalidate donor caches
            await InvalidateDonorCaches();
            
            return Ok();
        }
        
        /// <summary>
        /// Helper method to invalidate donor-related caches
        /// </summary>
        private async Task InvalidateDonorCaches()
        {
            try
            {
                var commonKeys = new[]
                {
                    "donors-all-name:null-email:null-gift:null",  // No filters
                };

                foreach (var key in commonKeys)
                {
                    await _cache.RemoveAsync(key);
                }
                
                _logger.LogInformation("🗑️ Cache invalidated: Cleared {Count} donor cache entries", commonKeys.Length);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "⚠️ Failed to invalidate cache, but continuing request");
            }
        }
    }
    
}
