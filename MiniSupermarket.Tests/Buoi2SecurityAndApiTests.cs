using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using Xunit;

namespace MiniSupermarket.Tests
{
    public class SupermarketApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _dbName = $"MiniSupermarketTestDb_{Guid.NewGuid():N}";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                services.RemoveAll(typeof(DbContextOptions<SupermarketDbContext>));
                services.RemoveAll(typeof(SupermarketDbContext));

                services.AddDbContext<SupermarketDbContext>(options =>
                    options.UseInMemoryDatabase(_dbName));

                using var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<SupermarketDbContext>();
                db.Database.EnsureCreated();
            });
        }
    }

    public class Buoi2SecurityAndApiTests : IClassFixture<SupermarketApiFactory>
    {
        private readonly SupermarketApiFactory _factory;

        public Buoi2SecurityAndApiTests(SupermarketApiFactory factory)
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
        public async Task TC10_Categories_Crud_AdminOnlyWrite_CashierReadOnly()
        {
            var cashier = await CreateAuthenticatedClientAsync("cashier", "123456");
            var admin = await CreateAuthenticatedClientAsync("admin", "123456");

            // Cashier chỉ được GET (xem & tìm kiếm), bị chặn 403 khi Thêm / Sửa / Xóa Nhóm hàng (Slide 68)
            Assert.Equal(HttpStatusCode.OK, (await cashier.GetAsync("/api/categories")).StatusCode);
            var cashierCreate = await cashier.PostAsJsonAsync("/api/categories", new
            {
                CategoryName = "Cashier Blocked Cat",
                Description = "Không được phép"
            });
            Assert.Equal(HttpStatusCode.Forbidden, cashierCreate.StatusCode);

            // Admin thực hiện đủ Thêm -> Tìm -> Sửa -> Xóa
            var createResp = await admin.PostAsJsonAsync("/api/categories", new
            {
                CategoryName = "Hóa mỹ phẩm Test",
                Description = "Dầu gội, sữa tắm"
            });
            Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);

            using var createdDoc = JsonDocument.Parse(await createResp.Content.ReadAsStringAsync());
            int createdId = createdDoc.RootElement.GetProperty("categoryId").GetInt32();

            var searchResp = await cashier.GetAsync("/api/categories/search?keyword=m%E1%BB%B9%20ph%E1%BA%A9m");
            Assert.Equal(HttpStatusCode.OK, searchResp.StatusCode);

            var cashierUpdate = await cashier.PutAsJsonAsync($"/api/categories/{createdId}", new
            {
                CategoryName = "Cashier Update Blocked",
                Description = "Không được phép"
            });
            Assert.Equal(HttpStatusCode.Forbidden, cashierUpdate.StatusCode);

            var updateResp = await admin.PutAsJsonAsync($"/api/categories/{createdId}", new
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

        [Fact]
        public async Task TC17_Auth_Login_WarehouseAndSampleAccounts_ReturnExpectedRoles()
        {
            var client = _factory.CreateClient();

            var (s1, t1, r1) = await LoginAsync(client, "kho01", "123456");
            Assert.Equal(HttpStatusCode.OK, s1);
            Assert.Equal("Warehouse", r1);
            Assert.Equal(3, t1.Split('.').Length);

            var (s2, _, r2) = await LoginAsync(client, "admin01", "123456");
            Assert.Equal(HttpStatusCode.OK, s2);
            Assert.Equal("Admin", r2);

            var (s3, _, r3) = await LoginAsync(client, "cashier01", "123456");
            Assert.Equal(HttpStatusCode.OK, s3);
            Assert.Equal("Cashier", r3);
        }

        [Fact]
        public async Task TC18_Warehouse_CanReadCategoriesAndWarehouseInventory_ButForbiddenOnPosAdminCustomersRoles()
        {
            var warehouse = await CreateAuthenticatedClientAsync("kho01", "123456");

            Assert.Equal(HttpStatusCode.OK, (await warehouse.GetAsync("/api/categories")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await warehouse.GetAsync("/api/categories/warehouse-inventory")).StatusCode);

            var postCat = await warehouse.PostAsJsonAsync("/api/categories", new { CategoryName = "Kho Test", Description = "Test" });
            Assert.Equal(HttpStatusCode.Forbidden, postCat.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await warehouse.DeleteAsync("/api/categories/1")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await warehouse.GetAsync("/api/categories/staff-pos")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await warehouse.GetAsync("/api/categories/admin-dashboard")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await warehouse.GetAsync("/api/customers")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await warehouse.GetAsync("/api/roles")).StatusCode);
        }

        [Fact]
        public async Task TC19_Cashier_ForbiddenOnWarehouseInventory_AdminAllowed()
        {
            var cashier = await CreateAuthenticatedClientAsync("cashier01", "123456");
            var admin = await CreateAuthenticatedClientAsync("admin01", "123456");

            Assert.Equal(HttpStatusCode.Forbidden, (await cashier.GetAsync("/api/categories/warehouse-inventory")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/api/categories/warehouse-inventory")).StatusCode);
        }

        [Fact]
        public async Task TC20_Categories_Validation_TooShortName_Returns400()
        {
            var admin = await CreateAuthenticatedClientAsync("admin", "123456");
            var response = await admin.PostAsJsonAsync("/api/categories", new
            {
                CategoryName = "A",
                Description = "Quá ngắn"
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var body = await response.Content.ReadAsStringAsync();
            Assert.Contains("CategoryName", body);
        }

        [Fact]
        public async Task TC21_Roles_Validation_EmptyName_Returns400()
        {
            var admin = await CreateAuthenticatedClientAsync("admin", "123456");
            var response = await admin.PostAsJsonAsync("/api/roles", new
            {
                RoleName = "",
                Description = "Trống"
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task TC22_ExecutionTimeFilter_AddsPerformanceHeader()
        {
            var admin = await CreateAuthenticatedClientAsync("admin", "123456");
            var response = await admin.GetAsync("/api/categories");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.True(response.Headers.Contains("X-Execution-Time-Ms"));
        }

        [Fact]
        public async Task TC23_Buoi3_EfCore_All6TablesSeededWithAtLeast15Rows_CircleKExpress()
        {
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<SupermarketDbContext>();
                Assert.True(await db.Users.CountAsync() >= 15);
                Assert.True(await db.Categories.CountAsync() >= 15);
                Assert.True(await db.Products.CountAsync() >= 20);
                Assert.True(await db.Customers.CountAsync() >= 15);
                Assert.True(await db.Orders.CountAsync() >= 15);
                Assert.True(await db.OrderDetails.CountAsync() >= 20);
            }

            var admin = await CreateAuthenticatedClientAsync("admin", "123456");

            var catList = await admin.GetFromJsonAsync<List<Category>>("/api/categories");
            Assert.NotNull(catList);
            Assert.True(catList.Count >= 15);
            Assert.Contains(catList, c => c.CategoryId == 1 && c.CategoryName.Contains("Thức ăn nhanh"));

            var custList = await admin.GetFromJsonAsync<List<Customer>>("/api/customers");
            Assert.NotNull(custList);
            Assert.True(custList.Count >= 15);
            Assert.Contains(custList, c => c.CustomerId == 1 && c.PhoneNumber == "0901122334");
        }

        [Fact]
        public async Task TC26_Buoi3_LockedUser_CannotLogin_Returns401()
        {
            var client = _factory.CreateClient();
            var (status, token, _) = await LoginAsync(client, "staff_lock", "lock@123");
            Assert.Equal(HttpStatusCode.Unauthorized, status);
            Assert.Empty(token);
        }

        [Fact]
        public async Task TC27_Buoi3_Products_WithCategoryAndLowStockAutoAlert()
        {
            var warehouse = await CreateAuthenticatedClientAsync("kho01", "123456");
            var cashier = await CreateAuthenticatedClientAsync("cashier", "123456");

            var withCatResp = await warehouse.GetAsync("/api/products/with-category");
            Assert.Equal(HttpStatusCode.OK, withCatResp.StatusCode);
            var withCatJson = await withCatResp.Content.ReadAsStringAsync();
            Assert.Contains("categoryName", withCatJson);
            Assert.Contains("Circle K", withCatJson);

            // Kiểm soát tồn kho tự động: Warehouse & Admin được xem (4 SP tồn kho thấp), Cashier bị 403
            var lowStockWh = await warehouse.GetAsync("/api/products/low-stock");
            Assert.Equal(HttpStatusCode.OK, lowStockWh.StatusCode);
            using var lowDoc = JsonDocument.Parse(await lowStockWh.Content.ReadAsStringAsync());
            Assert.True(lowDoc.RootElement.GetArrayLength() >= 4);

            var lowStockCashier = await cashier.GetAsync("/api/products/low-stock");
            Assert.Equal(HttpStatusCode.Forbidden, lowStockCashier.StatusCode);
        }

        [Fact]
        public async Task TC24_Buoi3_EfCore_Customers_DuplicatePhone_Returns409Conflict()
        {
            var cashier = await CreateAuthenticatedClientAsync("cashier", "123456");
            var response = await cashier.PostAsJsonAsync("/api/customers", new
            {
                CustomerName = "Khách Trùng SĐT",
                PhoneNumber = "0901122334",
                Address = "TP.HCM",
                RewardPoints = 10,
                MembershipRank = "Chuẩn"
            });

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task TC25_Buoi3_EfCore_CategoryWithProducts_CannotBeDeleted_Returns409Conflict()
        {
            var admin = await CreateAuthenticatedClientAsync("admin", "123456");

            var createCatResp = await admin.PostAsJsonAsync("/api/categories", new
            {
                CategoryName = "Danh mục có SP",
                Description = "Kiểm tra ràng buộc khóa ngoại"
            });
            Assert.Equal(HttpStatusCode.Created, createCatResp.StatusCode);
            using var catDoc = JsonDocument.Parse(await createCatResp.Content.ReadAsStringAsync());
            int catId = catDoc.RootElement.GetProperty("categoryId").GetInt32();

            // Thêm 1 Product trực thuộc Category này qua DbContext
            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<SupermarketDbContext>();
                db.Products.Add(new Product
                {
                    Barcode = "893000000001",
                    ProductName = "Sản phẩm Test FK",
                    Price = 15000,
                    StockQuantity = 10,
                    CategoryId = catId
                });
                await db.SaveChangesAsync();
            }

            var delResp = await admin.DeleteAsync($"/api/categories/{catId}");
            Assert.Equal(HttpStatusCode.Conflict, delResp.StatusCode);
        }

        [Fact]
        public async Task TC28_Buoi4_Auth_Ware01AndSupervisorAccounts_Work()
        {
            var client = _factory.CreateClient();

            var (s1, _, r1) = await LoginAsync(client, "ware01", "123456");
            Assert.Equal(HttpStatusCode.OK, s1);
            Assert.Equal("Warehouse", r1);

            var (s2, _, r2) = await LoginAsync(client, "supervisor", "123456");
            Assert.Equal(HttpStatusCode.OK, s2);
            Assert.Equal("Admin", r2);
        }

        [Fact]
        public async Task TC29_Buoi4_Products_LookupByBarcode_Returns200And404()
        {
            var cashier = await CreateAuthenticatedClientAsync("cashier01", "123456");

            var okResp = await cashier.GetAsync("/api/products/barcode/893600100001");
            Assert.Equal(HttpStatusCode.OK, okResp.StatusCode);
            var okBody = await okResp.Content.ReadAsStringAsync();
            Assert.Contains("Circle K", okBody);

            var notFoundResp = await cashier.GetAsync("/api/products/barcode/000000000000");
            Assert.Equal(HttpStatusCode.NotFound, notFoundResp.StatusCode);
        }

        [Fact]
        public async Task TC30_Buoi4_Products_CrudRbac_WarehouseAllowed_CashierForbidden()
        {
            var warehouse = await CreateAuthenticatedClientAsync("ware01", "123456");
            var cashier = await CreateAuthenticatedClientAsync("cashier01", "123456");

            // Cashier bị chặn thêm sản phẩm (403)
            var cashierCreate = await cashier.PostAsJsonAsync("/api/products", new
            {
                Barcode = "893699900001",
                ProductName = "Cashier Blocked SP",
                CostPrice = 5000m,
                Price = 10000m,
                StockQuantity = 50,
                MinStockLevel = 10,
                Unit = "Cái",
                CategoryId = 1
            });
            Assert.Equal(HttpStatusCode.Forbidden, cashierCreate.StatusCode);

            // Warehouse tạo -> sửa -> xóa thành công
            var whCreate = await warehouse.PostAsJsonAsync("/api/products", new
            {
                Barcode = "893699900002",
                ProductName = "Bánh Quy Circle K Test",
                CostPrice = 10000m,
                Price = 18000m,
                StockQuantity = 30,
                MinStockLevel = 10,
                Unit = "Gói",
                CategoryId = 7
            });
            Assert.Equal(HttpStatusCode.Created, whCreate.StatusCode);
            using var doc = JsonDocument.Parse(await whCreate.Content.ReadAsStringAsync());
            int newId = doc.RootElement.GetProperty("productId").GetInt32();

            var whUpdate = await warehouse.PutAsJsonAsync($"/api/products/{newId}", new
            {
                ProductId = newId,
                Barcode = "893699900002",
                ProductName = "Bánh Quy Circle K Updated",
                CostPrice = 11000m,
                Price = 20000m,
                StockQuantity = 40,
                MinStockLevel = 10,
                Unit = "Gói",
                CategoryId = 7
            });
            Assert.Equal(HttpStatusCode.NoContent, whUpdate.StatusCode);

            var whDel = await warehouse.DeleteAsync($"/api/products/{newId}");
            Assert.Equal(HttpStatusCode.NoContent, whDel.StatusCode);
        }

        [Fact]
        public async Task TC31_Buoi4_Orders_PosCheckout_DecrementsStockAndBlocksWarehouse()
        {
            var warehouse = await CreateAuthenticatedClientAsync("ware01", "123456");
            var cashier = await CreateAuthenticatedClientAsync("cashier01", "123456");

            var checkoutPayload = new
            {
                CashierUsername = "cashier01",
                CustomerPhone = "0901122334",
                Items = new[] { new { ProductId = 8, Quantity = 2, UnitPrice = 11000m } }
            };

            // Thủ kho không được bán hàng POS (403)
            var whResp = await warehouse.PostAsJsonAsync("/api/orders/checkout", checkoutPayload);
            Assert.Equal(HttpStatusCode.Forbidden, whResp.StatusCode);

            // Đọc tồn kho trước khi bán
            var beforeProd = await cashier.GetFromJsonAsync<Product>("/api/products/8");
            Assert.NotNull(beforeProd);
            int stockBefore = beforeProd.StockQuantity;

            var posResp = await cashier.PostAsJsonAsync("/api/orders/checkout", checkoutPayload);
            Assert.Equal(HttpStatusCode.Created, posResp.StatusCode);

            var afterProd = await cashier.GetFromJsonAsync<Product>("/api/products/8");
            Assert.NotNull(afterProd);
            Assert.Equal(stockBefore - 2, afterProd.StockQuantity);
        }

        [Fact]
        public async Task TC32_Buoi4_Orders_QuickReport_AdminOnly_CashierAndWarehouseForbidden()
        {
            var admin = await CreateAuthenticatedClientAsync("admin01", "123456");
            var cashier = await CreateAuthenticatedClientAsync("cashier01", "123456");
            var warehouse = await CreateAuthenticatedClientAsync("ware01", "123456");

            Assert.Equal(HttpStatusCode.Forbidden, (await cashier.GetAsync("/api/orders/quick-report?all=true")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await warehouse.GetAsync("/api/orders/quick-report?all=true")).StatusCode);

            var okResp = await admin.GetAsync("/api/orders/quick-report?all=true");
            Assert.Equal(HttpStatusCode.OK, okResp.StatusCode);
            var body = await okResp.Content.ReadAsStringAsync();
            Assert.Contains("totalOrders", body);
            Assert.Contains("totalRevenue", body);
            Assert.Contains("bestSellerName", body);
        }

        [Fact]
        public async Task TC33_Buoi4_UsersManagement_AdminOnly_CreateResetAndToggleLock()
        {
            var admin = await CreateAuthenticatedClientAsync("admin", "123456");
            var cashier = await CreateAuthenticatedClientAsync("cashier01", "123456");
            var warehouse = await CreateAuthenticatedClientAsync("ware01", "123456");

            Assert.Equal(HttpStatusCode.Forbidden, (await cashier.GetAsync("/api/users")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await warehouse.GetAsync("/api/users")).StatusCode);

            var listResp = await admin.GetAsync("/api/users");
            Assert.Equal(HttpStatusCode.OK, listResp.StatusCode);

            var createResp = await admin.PostAsJsonAsync("/api/users", new
            {
                Username = "new_staff_b4",
                Password = "password123",
                FullName = "Nhân Viên Mới Buổi 4",
                Role = "Cashier"
            });
            Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
            using var doc = JsonDocument.Parse(await createResp.Content.ReadAsStringAsync());
            int userId = doc.RootElement.GetProperty("id").GetInt32();

            var resetResp = await admin.PutAsJsonAsync($"/api/users/{userId}/reset-password", new { NewPassword = "123456" });
            Assert.Equal(HttpStatusCode.OK, resetResp.StatusCode);

            var lockResp = await admin.PutAsync($"/api/users/{userId}/toggle-lock", null);
            Assert.Equal(HttpStatusCode.OK, lockResp.StatusCode);

            // Sau khi khóa, user không thể đăng nhập được nữa (401)
            var anon = _factory.CreateClient();
            var (loginStatus, _, _) = await LoginAsync(anon, "new_staff_b4", "123456");
            Assert.Equal(HttpStatusCode.Unauthorized, loginStatus);
        }

        [Fact]
        public async Task TC38_Orders_GetAll_GetByIdWithDetails_Search_AndWarehouseForbidden()
        {
            var cashier = await CreateAuthenticatedClientAsync("cashier01", "123456");
            var warehouse = await CreateAuthenticatedClientAsync("ware01", "123456");

            // Warehouse bị chặn xem đơn hàng (403)
            Assert.Equal(HttpStatusCode.Forbidden, (await warehouse.GetAsync("/api/orders")).StatusCode);

            // Cashier xem danh sách 15 đơn hàng + chi tiết đơn #1 + tìm kiếm
            var listResp = await cashier.GetAsync("/api/orders");
            Assert.Equal(HttpStatusCode.OK, listResp.StatusCode);
            using var listDoc = JsonDocument.Parse(await listResp.Content.ReadAsStringAsync());
            Assert.True(listDoc.RootElement.GetArrayLength() >= 15);

            var detailResp = await cashier.GetAsync("/api/orders/1");
            Assert.Equal(HttpStatusCode.OK, detailResp.StatusCode);
            var detailBody = await detailResp.Content.ReadAsStringAsync();
            Assert.Contains("CK20261201-001", detailBody);
            Assert.Contains("orderDetails", detailBody);

            var searchResp = await cashier.GetAsync("/api/orders/search?keyword=CK20261201");
            Assert.Equal(HttpStatusCode.OK, searchResp.StatusCode);
        }
    }
}
