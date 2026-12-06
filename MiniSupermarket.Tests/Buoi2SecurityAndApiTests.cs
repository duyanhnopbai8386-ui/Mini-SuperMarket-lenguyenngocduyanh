using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MiniSupermarket.Tests
{
    public class Buoi2SecurityAndApiTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public Buoi2SecurityAndApiTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        private async Task<(HttpStatusCode Status, string Token, string Role)> LoginAsync(HttpClient client, string username, string password)
        {
            var response = await client.PostAsJsonAsync("/api/auth/login", new { Username = username, Password = password });
            if (!response.IsSuccessStatusCode)
            {
                return (response.StatusCode, string.Empty, string.Empty);
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var token = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
            var role = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
            return (response.StatusCode, token, role);
        }

        private async Task<HttpClient> CreateAuthenticatedClientAsync(string username, string password)
        {
            var client = _factory.CreateClient();
            var (status, token, _) = await LoginAsync(client, username, password);
            Assert.Equal(HttpStatusCode.OK, status);
            Assert.False(string.IsNullOrWhiteSpace(token));
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        [Fact]
        public async Task TC01_Auth_Login_WrongCredentials_Returns401()
        {
            var client = _factory.CreateClient();
            var (status, token, _) = await LoginAsync(client, "admin", "wrongpass");
            Assert.Equal(HttpStatusCode.Unauthorized, status);
            Assert.Empty(token);
        }

        [Fact]
        public async Task TC02_Auth_Login_Admin_Returns200WithJwtAndAdminRole()
        {
            var client = _factory.CreateClient();
            var (status, token, role) = await LoginAsync(client, "admin", "123456");
            Assert.Equal(HttpStatusCode.OK, status);
            Assert.Equal("Admin", role);
            Assert.Equal(3, token.Split('.').Length);
        }

        [Fact]
        public async Task TC03_Auth_Login_Cashier_Returns200WithJwtAndCashierRole()
        {
            var client = _factory.CreateClient();
            var (status, token, role) = await LoginAsync(client, "cashier", "123456");
            Assert.Equal(HttpStatusCode.OK, status);
            Assert.Equal("Cashier", role);
            Assert.Equal(3, token.Split('.').Length);
        }

        [Fact]
        public async Task TC04_Categories_GetAll_WithoutToken_Returns401()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/api/categories");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task TC05_Customers_GetAll_WithoutToken_Returns401()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/api/customers");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task TC06_Categories_InvalidToken_Returns401()
        {
            var client = _factory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalid.jwt.token");
            var response = await client.GetAsync("/api/categories");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task TC07_Categories_StaffPos_Cashier_Returns200()
        {
            var client = await CreateAuthenticatedClientAsync("cashier", "123456");
            var response = await client.GetAsync("/api/categories/staff-pos");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var body = await response.Content.ReadAsStringAsync();
            Assert.Contains("POS", body);
        }

        [Fact]
        public async Task TC08_Categories_AdminDashboard_Cashier_Returns403()
        {
            var client = await CreateAuthenticatedClientAsync("cashier", "123456");
            var response = await client.GetAsync("/api/categories/admin-dashboard");
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task TC09_Categories_AdminDashboard_Admin_Returns200()
        {
            var client = await CreateAuthenticatedClientAsync("admin", "123456");
            var response = await client.GetAsync("/api/categories/admin-dashboard");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var body = await response.Content.ReadAsStringAsync();
            Assert.Contains("Admin", body);
        }

        [Fact]
        public async Task TC10_Categories_Crud_And_AdminOnlyDelete()
        {
            var cashier = await CreateAuthenticatedClientAsync("cashier", "123456");
            var admin = await CreateAuthenticatedClientAsync("admin", "123456");

            var createResp = await cashier.PostAsJsonAsync("/api/categories", new
            {
                CategoryName = "Hóa mỹ phẩm Test",
                Description = "Dầu gội, sữa tắm"
            });
            Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);

            using var createdDoc = JsonDocument.Parse(await createResp.Content.ReadAsStringAsync());
            int createdId = createdDoc.RootElement.GetProperty("categoryId").GetInt32();

            var searchResp = await cashier.GetAsync("/api/categories/search?keyword=m%E1%BB%B9%20ph%E1%BA%A9m");
            Assert.Equal(HttpStatusCode.OK, searchResp.StatusCode);

            var updateResp = await cashier.PutAsJsonAsync($"/api/categories/{createdId}", new
            {
                CategoryName = "Hóa mỹ phẩm Updated",
                Description = "Cập nhật mô tả"
            });
            Assert.Equal(HttpStatusCode.NoContent, updateResp.StatusCode);

            var cashierDelResp = await cashier.DeleteAsync($"/api/categories/{createdId}");
            Assert.Equal(HttpStatusCode.Forbidden, cashierDelResp.StatusCode);

            var adminDelResp = await admin.DeleteAsync($"/api/categories/{createdId}");
            Assert.Equal(HttpStatusCode.NoContent, adminDelResp.StatusCode);
        }

        [Fact]
        public async Task TC11_Customers_Validation_InvalidPhoneAndNegativePoints_Returns400()
        {
            var cashier = await CreateAuthenticatedClientAsync("cashier", "123456");
            var response = await cashier.PostAsJsonAsync("/api/customers", new
            {
                CustomerName = "A",
                PhoneNumber = "12345",
                Address = "TP.HCM",
                RewardPoints = -10
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var body = await response.Content.ReadAsStringAsync();
            Assert.Contains("CustomerName", body);
            Assert.Contains("PhoneNumber", body);
            Assert.Contains("RewardPoints", body);
        }

        [Fact]
        public async Task TC12_Customers_Validation_EmptyRequiredFields_Returns400()
        {
            var cashier = await CreateAuthenticatedClientAsync("cashier", "123456");
            var response = await cashier.PostAsJsonAsync("/api/customers", new
            {
                CustomerName = "",
                PhoneNumber = "",
                RewardPoints = 0
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task TC13_Customers_CashierCanCrudExceptDelete_Returns403OnDelete()
        {
            var cashier = await CreateAuthenticatedClientAsync("cashier", "123456");
            var admin = await CreateAuthenticatedClientAsync("admin", "123456");

            var listResp = await cashier.GetAsync("/api/customers");
            Assert.Equal(HttpStatusCode.OK, listResp.StatusCode);

            var createResp = await cashier.PostAsJsonAsync("/api/customers", new
            {
                CustomerName = "Phạm Minh Đức",
                PhoneNumber = "0909888777",
                Address = "Thủ Đức, TP.HCM",
                RewardPoints = 500,
                MembershipRank = "Bạc"
            });
            Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);

            using var createdDoc = JsonDocument.Parse(await createResp.Content.ReadAsStringAsync());
            int createdId = createdDoc.RootElement.GetProperty("customerId").GetInt32();

            var searchResp = await cashier.GetAsync("/api/customers/search?keyword=0909888777");
            Assert.Equal(HttpStatusCode.OK, searchResp.StatusCode);

            var updateResp = await cashier.PutAsJsonAsync($"/api/customers/{createdId}", new
            {
                CustomerName = "Phạm Minh Đức VIP",
                PhoneNumber = "0909888777",
                Address = "Quận 9, TP.HCM",
                RewardPoints = 1200,
                MembershipRank = "Vàng"
            });
            Assert.Equal(HttpStatusCode.NoContent, updateResp.StatusCode);

            var cashierDelResp = await cashier.DeleteAsync($"/api/customers/{createdId}");
            Assert.Equal(HttpStatusCode.Forbidden, cashierDelResp.StatusCode);

            var adminDelResp = await admin.DeleteAsync($"/api/customers/{createdId}");
            Assert.Equal(HttpStatusCode.NoContent, adminDelResp.StatusCode);
        }

        [Fact]
        public async Task TC14_Customers_Delete_Admin_Returns204AndThen404()
        {
            var admin = await CreateAuthenticatedClientAsync("admin", "123456");

            var createResp = await admin.PostAsJsonAsync("/api/customers", new
            {
                CustomerName = "Khách Hàng Xóa Test",
                PhoneNumber = "0988111222",
                Address = "Quận 1, TP.HCM",
                RewardPoints = 50,
                MembershipRank = "Chuẩn"
            });
            Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);

            using var createdDoc = JsonDocument.Parse(await createResp.Content.ReadAsStringAsync());
            int id = createdDoc.RootElement.GetProperty("customerId").GetInt32();

            var delResp = await admin.DeleteAsync($"/api/customers/{id}");
            Assert.Equal(HttpStatusCode.NoContent, delResp.StatusCode);

            var getAfterDel = await admin.GetAsync($"/api/customers/{id}");
            Assert.Equal(HttpStatusCode.NotFound, getAfterDel.StatusCode);
        }

        [Fact]
        public async Task TC15_Roles_AdminOnly_CashierReturns403_AdminReturns200()
        {
            var cashier = await CreateAuthenticatedClientAsync("cashier", "123456");
            var admin = await CreateAuthenticatedClientAsync("admin", "123456");

            var cashierResp = await cashier.GetAsync("/api/roles");
            Assert.Equal(HttpStatusCode.Forbidden, cashierResp.StatusCode);

            var adminResp = await admin.GetAsync("/api/roles");
            Assert.Equal(HttpStatusCode.OK, adminResp.StatusCode);
        }

        [Fact]
        public async Task TC16_Swagger_Document_HasBearerSecurityScheme()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/swagger/v1/swagger.json");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await response.Content.ReadAsStringAsync();
            Assert.Contains("\"Bearer\"", json);
            Assert.Contains("\"Authorization\"", json);
        }
    }
}
