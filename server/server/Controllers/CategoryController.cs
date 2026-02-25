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
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoryController> _logger;
        private readonly IDistributedCache _cache;

        public CategoryController(ICategoryService categoryService, ILogger<CategoryController> logger, IDistributedCache cache)
        {
            _categoryService = categoryService;
            _logger = logger;
            _cache = cache;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoryDTO>>> GetAll()
        {
            const string cacheKey = "categories-all";
            
            // Try to get from cache
            var cachedData = await _cache.GetStringAsync(cacheKey);
            
            if (!string.IsNullOrEmpty(cachedData))
            {
                _logger.LogInformation("✅ CACHE HIT: Returning categories from Redis cache");
                var cachedCategories = JsonSerializer.Deserialize<List<CategoryDTO>>(cachedData);
                Response.Headers.Add("X-Cache", "HIT");
                return Ok(cachedCategories);
            }
            
            // Cache MISS - fetch from database
            _logger.LogWarning("❌ CACHE MISS: Fetching categories from database");
            _logger.LogInformation("Attempting to retrieve all categories.");
            var categories = await _categoryService.GetAllCategories();
            
            // Save to cache with 10 minutes expiration (categories change rarely)
            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
            };
            
            var serializedData = JsonSerializer.Serialize(categories);
            await _cache.SetStringAsync(cacheKey, serializedData, cacheOptions);
            
            _logger.LogInformation("💾 Categories cached successfully. TTL: 10 minutes");
            Response.Headers.Add("X-Cache", "MISS");
            
            return Ok(categories);
        }

        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult> Add(CategoryDTO categoryDto)
        {
            _logger.LogInformation("Manager is attempting to add a new category: {CategoryName}", categoryDto.Name);

            // Let the service throw business exceptions and let middleware handle them
            await _categoryService.Post(categoryDto);
            
            // Invalidate cache
            await _cache.RemoveAsync("categories-all");
            _logger.LogInformation("🗑️ Cache invalidated: categories-all");
            
            _logger.LogInformation("Category {CategoryName} added successfully.", categoryDto.Name);
            return Ok(new { message = "קטגוריה נוספה בהצלחה" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Manager")]
        public async Task<ActionResult> Delete(int id)
        {
            _logger.LogInformation("Manager is attempting to delete category with ID: {CategoryId}", id);

            await _categoryService.Delete(id);
            
            // Invalidate cache
            await _cache.RemoveAsync("categories-all");
            _logger.LogInformation("🗑️ Cache invalidated: categories-all");

            _logger.LogInformation("Category with ID {CategoryId} deleted successfully.", id);
            return Ok(new { message = "קטגוריה נמחקה בהצלחה" });
        }
    }
}
