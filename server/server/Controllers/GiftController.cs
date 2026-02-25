using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using server.BLL;
using server.BLL.Interface;
using server.Models;
using server.Models.DTO;
using System.Text.Json;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GiftController : ControllerBase
    {
        private readonly IGiftService _giftService;
        private readonly ILogger<GiftController> _logger;
        private readonly IDistributedCache _cache;
        //private readonly IEmailService _emailService;
        public GiftController(IGiftService giftService, ILogger<GiftController> logger, IEmailService emailService, IDistributedCache cache)
        {
            _giftService = giftService;
            _logger = logger;
            _cache = cache;
            //_emailService = emailService;
        }


        // GET: api/<GiftController>
        [HttpGet]
        public async Task<ActionResult<List<GiftDTO>>> GetAll([FromQuery] string? category, [FromQuery] int? ticketPrice)
        {
            // Create a unique cache key based on filters
            var cacheKey = $"gifts-all-category:{category ?? "null"}-price:{ticketPrice?.ToString() ?? "null"}";
            
            // Try to get data from cache
            var cachedData = await _cache.GetStringAsync(cacheKey);
            
            if (!string.IsNullOrEmpty(cachedData))
            {
                // Cache HIT - return data from cache
                _logger.LogInformation("✅ CACHE HIT: Returning gifts from Redis cache. Key: {CacheKey}", cacheKey);
                var cachedGifts = JsonSerializer.Deserialize<List<GiftDTO>>(cachedData);
                Response.Headers.Add("X-Cache", "HIT");
                return Ok(cachedGifts);
            }
            
            // Cache MISS - fetch from database
            _logger.LogWarning("❌ CACHE MISS: Fetching gifts from database. Key: {CacheKey}", cacheKey);
            _logger.LogInformation("Fetching all gifts with filters: category={category}, ticketPrice={ticketPrice}", category, ticketPrice);
            
            var gifts = await _giftService.GetAll(category, ticketPrice);
            
            // Save to cache with 5 minutes expiration (300 seconds)
            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            };
            
            var serializedData = JsonSerializer.Serialize(gifts);
            await _cache.SetStringAsync(cacheKey, serializedData, cacheOptions);
            
            _logger.LogInformation("💾 Data cached successfully. TTL: 5 minutes. Key: {CacheKey}", cacheKey);
            Response.Headers.Add("X-Cache", "MISS");
            
            return Ok(gifts);
        }
        [HttpGet("Manager")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult<List<GiftDTO>>> GetAdmin([FromQuery] string? name, [FromQuery] string? donor, [FromQuery] int? minPurchases)
        {
            _logger.LogInformation("Fetching all gifts with filters: Name={Name}, Donor={Donor}, MinPurchases={MinPurchases}", name, donor, minPurchases);
            var gifts = await _giftService.GetAdmin(name, donor, minPurchases);
            return Ok(gifts);
        }

        // GET api/<GiftController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GiftDTO>> Get(int id)
        {
            _logger.LogInformation("Fetching gift with ID: {Id}", id);
            var gift = await _giftService.GetById(id);
            return Ok(gift);
        }

        // POST api/<GiftController>
        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult> Add([FromBody] GiftDTO giftDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Manager adding new gift: {GiftName}", giftDto.Name);
            var newId = await _giftService.Post(giftDto);
            
            // Invalidate all gift caches
            await InvalidateGiftCaches();
            
            return CreatedAtAction(nameof(Get), new { id = newId }, giftDto);
        }

        // PUT api/<GiftController>/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult> Put(int id, [FromBody] GiftDTO giftDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _logger.LogInformation("Manager updating gift {Id}", id);
            var updatedGift = await _giftService.Put(id, giftDto);
            
            // Invalidate all gift caches
            await InvalidateGiftCaches();
            
            return Ok(updatedGift);
        }
        // DELETE api/<GiftController>/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult> Delete(int id)
        {
            _logger.LogInformation("Manager deleting gift {Id}", id);
            await _giftService.Delete(id);
            
            // Invalidate all gift caches
            await InvalidateGiftCaches();
            
            return Ok(new { message = "Gift deleted successfully" });
        }


        // ביצוע הגרלה למתנה
        // POST api/gift/draw/5
        [HttpPost("raffle/{id}")]
        [Authorize(Roles = "Manager")] 
        public async Task<ActionResult<GiftDTO>> PerformRaffle(int id)
        {
            // 1. לוג תיעוד - מי המנהל שניסה לבצע הגרלה
            _logger.LogInformation("Manager initiating draw for Gift ID: {Id}", id);

            // קריאה לשירות שמבצע את האלגוריתם
            var giftWithWinner = await _giftService.PerformRaffle(id);

            _logger.LogInformation("Draw completed successfully. Winner: {WinnerName}", giftWithWinner.WinnerName);
            
            // Invalidate all gift caches (gift status changed)
            await InvalidateGiftCaches();
            
            return Ok(giftWithWinner);
        }

        //יצירת דוחות
        [HttpGet("report")]
        [Authorize(Roles = "Manager")] // רק מנהל יכול להפיק דוחות
        public async Task<ActionResult> GenerateReport()
        {
            _logger.LogInformation("Manager generating Excel report");
            
            var fileBytes = await _giftService.GenerateReport();
            
            return File(
                fileBytes, 
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Winners_Report_{DateTime.Now:yyyy-MM-dd}.xlsx"
            );
        }

        // בדיקת מערכת המיילים
        //[HttpPost("test-email")]
        //[Authorize(Roles = "Manager")] // כדאי להשאיר כדי שרק את תוכלי לבדוק
        //public async Task<ActionResult> TestEmailSystem(string targetEmail)
        //{
        //    // בדיקה פשוטה שהמייל לא ריק
        //    if (string.IsNullOrEmpty(targetEmail))
        //        return BadRequest("נא להזין כתובת מייל לבדיקה");

        //    var subject = "בדיקת מערכת - מכירה סינית 🛠️";
        //    var body = @"
        //    <div style='direction: rtl; text-align: right; font-family: Arial;'>
        //        <h1>זהו מייל בדיקה</h1>
        //        <p>אם אתם רואים את ההודעה הזו - <b>הגדרות ה-SMTP תקינות!</b> ✅</p>
        //        <p>אפשר להמשיך להגרלה בראש שקט.</p>
        //    </div>";

        //    // קריאה ישירה לשירות המייל
        //    await _emailService.SendEmail(targetEmail, subject, body);

        //    return Ok($"המייל נשלח בהצלחה לכתובת: {targetEmail}");
        //}

        /// <summary>
        /// Helper method to invalidate all gift-related caches
        /// This should be called whenever gifts data is modified (POST, PUT, DELETE, raffle)
        /// </summary>
        private async Task InvalidateGiftCaches()
        {
            try
            {
                // Since we don't know all possible filter combinations,
                // we'll clear common cache patterns
                // In production, consider using Redis key patterns or cache tags
                
                var commonKeys = new[]
                {
                    "gifts-all-category:null-price:null",  // No filters
                    // Add more common patterns as needed
                };

                foreach (var key in commonKeys)
                {
                    await _cache.RemoveAsync(key);
                }
                
                _logger.LogInformation("🗑️ Cache invalidated: Cleared {Count} gift cache entries", commonKeys.Length);
            }
            catch (Exception ex)
            {
                // Don't fail the request if cache invalidation fails
                _logger.LogWarning(ex, "⚠️ Failed to invalidate cache, but continuing request");
            }
        }

    }
}
