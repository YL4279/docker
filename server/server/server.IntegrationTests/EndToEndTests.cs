using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using server.Models.DTO;
using Xunit;

namespace server.IntegrationTests
{
    public class EndToEndTests : IClassFixture<CustomWebAppFactory>
    {
        private readonly HttpClient _client;
        private readonly CustomWebAppFactory _factory;

        public EndToEndTests(CustomWebAppFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Register_Login_AccessProtectedEndpoint()
        {
            var email = $"it.user.{Guid.NewGuid()}@example.com";
            var reg = new
            {
                email = email,
                firstName = "IT",
                lastName = "Tester",
                phone = "0501234567",
                password = "Password123"
            };

            var regResp = await _client.PostAsJsonAsync("/api/user/register", reg);
            regResp.IsSuccessStatusCode.Should().BeTrue();

            var login = new { email = reg.email, password = reg.password };
            var loginResp = await _client.PostAsJsonAsync("/api/user/login", login);
            loginResp.IsSuccessStatusCode.Should().BeTrue();

            var loginJson = JsonDocument.Parse(await loginResp.Content.ReadAsStringAsync());
            loginJson.RootElement.TryGetProperty("token", out var tokenEl).Should().BeTrue();
            var token = tokenEl.GetString();
            token.Should().NotBeNullOrEmpty();

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var cartResp = await _client.GetAsync("/api/ticket/cart");
            cartResp.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        }

        [Fact]
        public async Task RaffleFlow_AdminCreatesGift_UserBuysTicket_AdminDrawsWinner()
        {
            // 1. Login admin
            var adminLogin = new { email = "admin@admin.com", password = "12345678" };
            var adminLoginResp = await _client.PostAsJsonAsync("/api/user/login", adminLogin);
            adminLoginResp.IsSuccessStatusCode.Should().BeTrue();
            var adminLoginJson = JsonDocument.Parse(await adminLoginResp.Content.ReadAsStringAsync());
            var adminToken = adminLoginJson.RootElement.GetProperty("token").GetString();
            adminToken.Should().NotBeNullOrEmpty();

            // Set admin auth header
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

            // 2. Ensure a seeded donor exists and get its id
            int donorId = _factory.EnsureSeededDonor();
            donorId.Should().BeGreaterThan(0);

            // 3. Admin creates a gift
            var gift = new
            {
                name = "Integration Test Gift",
                description = "Gift for integration test",
                image = "http://example.com/image.png",
                donorId = donorId,
                price = 100,
                ticketPrice = 10,
                categoryId = 1
            };

            var giftResp = await _client.PostAsJsonAsync("/api/gift", gift);
            if (!giftResp.IsSuccessStatusCode)
            {
                var body = await giftResp.Content.ReadAsStringAsync();
                giftResp.IsSuccessStatusCode.Should().BeTrue($"Gift creation failed: {giftResp.StatusCode} - {body}");
            }

            int giftId = 0;

            // If Created, Location header contains the new id (CreatedAtAction)
            if (giftResp.StatusCode == System.Net.HttpStatusCode.Created && giftResp.Headers.Location != null)
            {
                var segments = giftResp.Headers.Location.AbsolutePath.Trim('/').Split('/');
                if (int.TryParse(segments.Last(), out var parsedId))
                {
                    giftId = parsedId;
                }
            }

            if (giftId == 0)
            {
                var giftJson = JsonDocument.Parse(await giftResp.Content.ReadAsStringAsync());
                if (giftJson.RootElement.ValueKind == JsonValueKind.Object && giftJson.RootElement.TryGetProperty("id", out var idEl))
                {
                    giftId = idEl.GetInt32();
                }
            }

            if (giftId == 0)
            {
                var giftsResp = await _client.GetAsync("/api/gift/Manager");
                giftsResp.IsSuccessStatusCode.Should().BeTrue();
                var giftsBody = JsonDocument.Parse(await giftsResp.Content.ReadAsStringAsync());
                if (giftsBody.RootElement.ValueKind == JsonValueKind.Array && giftsBody.RootElement.GetArrayLength() > 0)
                    giftId = giftsBody.RootElement[0].GetProperty("id").GetInt32();
            }

            giftId.Should().BeGreaterThan(0, "Gift id must be obtained after creation");

            // 4. Register normal user and buy a ticket
            var userEmail = $"buyer.{Guid.NewGuid()}@example.com";
            var userReg = new { email = userEmail, firstName = "Buyer", lastName = "One", phone = "0501234568", password = "Password123" };
            var userRegResp = await _client.PostAsJsonAsync("/api/user/register", userReg);
            userRegResp.IsSuccessStatusCode.Should().BeTrue();

            var userLogin = new { email = userEmail, password = "Password123" };
            var userLoginResp = await _client.PostAsJsonAsync("/api/user/login", userLogin);
            userLoginResp.IsSuccessStatusCode.Should().BeTrue();
            var userLoginJson = JsonDocument.Parse(await userLoginResp.Content.ReadAsStringAsync());
            var userToken = userLoginJson.RootElement.GetProperty("token").GetString();
            userToken.Should().NotBeNullOrEmpty();

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", userToken);
            var addToCart = new { giftId = giftId, quantity = 1 };
            var addResp = await _client.PostAsJsonAsync("/api/ticket/add", addToCart);
            if (!addResp.IsSuccessStatusCode)
            {
                var body = await addResp.Content.ReadAsStringAsync();
                addResp.IsSuccessStatusCode.Should().BeTrue($"AddToCart failed: {addResp.StatusCode} - {body}");
            }

            // Checkout to mark ticket as purchased
            var checkoutResp = await _client.PostAsync("/api/ticket/checkout/", null);
            checkoutResp.IsSuccessStatusCode.Should().BeTrue();

            // 5. Admin triggers raffle
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
            var raffleResp = await _client.PostAsync($"/api/gift/draw/{giftId}", null);
            if (!raffleResp.IsSuccessStatusCode)
            {
                var body = await raffleResp.Content.ReadAsStringAsync();
                raffleResp.IsSuccessStatusCode.Should().BeTrue($"Raffle failed: {raffleResp.StatusCode} - {body}");
            }

            var raffleJson = JsonDocument.Parse(await raffleResp.Content.ReadAsStringAsync());
            raffleJson.RootElement.TryGetProperty("winnerName", out var winnerNameEl).Should().BeTrue();
            var winnerName = winnerNameEl.GetString();
            winnerName.Should().NotBeNullOrEmpty();
        }
    }
}
