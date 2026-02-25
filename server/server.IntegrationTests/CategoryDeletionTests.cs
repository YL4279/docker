using FluentAssertions;
using server.IntegrationTests;
using server.Models;
using server.Models.DTO;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace server.IntegrationTests
{
    public class CategoryDeletionTests : IClassFixture<CustomWebAppFactory>
    {
        private readonly CustomWebAppFactory _factory;
        private readonly HttpClient _client;

        public CategoryDeletionTests(CustomWebAppFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        private async Task<string> GetAdminToken()
        {
            var login = new { email = "admin@admin.com", password = "12345678" };
            var resp = await _client.PostAsJsonAsync("/api/user/login", login);
            resp.EnsureSuccessStatusCode();
            var json = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            return json.RootElement.GetProperty("token").GetString()!;
        }

        [Fact]
        public async Task DeleteCategory_WithAssignedGifts_ReturnsConflict()
        {
            var token = await GetAdminToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Ensure there is a category
            int categoryId;
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<server.DAL.ChineseSaleContext>();
                var cat = db.Categories.First();
                categoryId = cat.Id;

                // Create a gift assigned to this category if none exists
                if (!db.Gifts.Any(g => g.CategoryId == categoryId))
                {
                    var donor = db.Donors.First();
                    var gift = new Gift { Name = "TestGift", Description = "D", Image = "i.png", DonorId = donor.Id, Price = 10, TicketPrice = 1, CategoryId = categoryId };
                    db.Gifts.Add(gift);
                    db.SaveChanges();
                }
            }

            var delResp = await _client.DeleteAsync($"/api/category/{categoryId}");
            delResp.StatusCode.Should().Be(System.Net.HttpStatusCode.Conflict);

            var body = await delResp.Content.ReadAsStringAsync();
            body.Should().Contain("לא ניתן למחוק קטגוריה שיש לה מתנות משוייכות");
        }

        [Fact]
        public async Task DeleteCategory_WithoutAssignedGifts_Succeeds()
        {
            var token = await GetAdminToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            int newCatId;
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<server.DAL.ChineseSaleContext>();
                var cat = new Category { Name = "ToDelete" };
                db.Categories.Add(cat);
                db.SaveChanges();
                newCatId = cat.Id;
            }

            var delResp = await _client.DeleteAsync($"/api/category/{newCatId}");
            delResp.EnsureSuccessStatusCode();

            // verify removed
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<server.DAL.ChineseSaleContext>();
                db.Categories.Find(newCatId).Should().BeNull();
            }
        }
    }
}
