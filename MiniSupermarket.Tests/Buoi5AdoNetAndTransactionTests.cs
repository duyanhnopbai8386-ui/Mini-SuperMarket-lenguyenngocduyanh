using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Xunit;

namespace MiniSupermarket.Tests
{
    /// <summary>
    /// Bộ test tích hợp Buổi 5 chạy trực tiếp với SQL Server thật (CircleKExpressDb):
    /// - Tiết 1 & 2: ADO.NET ExecuteScalar, ExecuteNonQuery, SqlDataReader, DataTable/SqlDataAdapter
    /// - Tiết 3: Stored Procedures (sp_GetRevenueByCashier, sp_GetRevenueByDateRange, sp_GetTop5SellingProducts)
    /// - Tiết 4 & 5: SqlTransaction ACID (Commit, Rollback khi vượt tồn kho, CancelOrder hoàn kho)
    /// </summary>
    public class Buoi5AdoNetAndTransactionTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public Buoi5AdoNetAndTransactionTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        private async Task<HttpClient> CreateClientWithRoleAsync(string username, string password)
        {
            var client = _factory.CreateClient();
            var resp = await client.PostAsJsonAsync("/api/auth/login", new { Username = username, Password = password });
            Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            var token = doc.RootElement.GetProperty("token").GetString()!;
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        [Fact]
        public async Task TC34_Buoi5_AdoProduct_BarcodeReader_DisconnectedCache_FilterStock_AndCount()
        {
            var client = await CreateClientWithRoleAsync("cashier01", "123456");

            // 1. ExecuteScalar total-count
            var countResp = await client.GetAsync("/api/ado-products/total-count");
            Assert.Equal(HttpStatusCode.OK, countResp.StatusCode);
            using var countDoc = JsonDocument.Parse(await countResp.Content.ReadAsStringAsync());
            Assert.True(countDoc.RootElement.GetProperty("totalProducts").GetInt32() >= 20);

            // 2. Connected SqlDataReader lookup by barcode (200 OK & 404 NotFound)
            var okBarcode = await client.GetAsync("/api/ado-products/barcode/893600100001");
            Assert.Equal(HttpStatusCode.OK, okBarcode.StatusCode);
            Assert.Contains("Circle K", await okBarcode.Content.ReadAsStringAsync());

            var badBarcode = await client.GetAsync("/api/ado-products/barcode/999999999999");
            Assert.Equal(HttpStatusCode.NotFound, badBarcode.StatusCode);

            // 3. Disconnected DataTable cache
            var cacheResp = await client.GetAsync("/api/ado-products/disconnected-cache");
            Assert.Equal(HttpStatusCode.OK, cacheResp.StatusCode);
            using var cacheDoc = JsonDocument.Parse(await cacheResp.Content.ReadAsStringAsync());
            Assert.True(cacheDoc.RootElement.GetProperty("totalLoaded").GetInt32() >= 20);

            // 4. Filter low stock (Bài tập 2.1) & Count by category DataTable (Bài tập 2.2)
            var filterResp = await client.GetAsync("/api/ado-products/filter-stock?minStock=20");
            Assert.Equal(HttpStatusCode.OK, filterResp.StatusCode);
            using var filterDoc = JsonDocument.Parse(await filterResp.Content.ReadAsStringAsync());
            Assert.True(filterDoc.RootElement.GetProperty("totalMatched").GetInt32() >= 4);

            var catCountResp = await client.GetAsync("/api/ado-products/count-by-category");
            Assert.Equal(HttpStatusCode.OK, catCountResp.StatusCode);
        }

        [Fact]
        public async Task TC35_Buoi5_Reports_StoredProcedures_AdminOnly()
        {
            var admin = await CreateClientWithRoleAsync("admin", "123456");
            var cashier = await CreateClientWithRoleAsync("cashier01", "123456");

            // Cashier bị chặn 403
            Assert.Equal(HttpStatusCode.Forbidden, (await cashier.GetAsync("/api/reports/revenue-by-cashier")).StatusCode);

            // Admin gọi sp_GetRevenueByCashier
            var revResp = await admin.GetAsync("/api/reports/revenue-by-cashier");
            Assert.Equal(HttpStatusCode.OK, revResp.StatusCode);
            using var revDoc = JsonDocument.Parse(await revResp.Content.ReadAsStringAsync());
            Assert.True(revDoc.RootElement.GetProperty("success").GetBoolean());
            Assert.True(revDoc.RootElement.GetProperty("totalCashiers").GetInt32() >= 5);
            Assert.True(revDoc.RootElement.GetProperty("grandTotalRevenue").GetDecimal() > 0);

            // Admin gọi sp_GetRevenueByDateRange
            var rangeResp = await admin.GetAsync("/api/reports/revenue-by-date-range?fromDate=2026-12-01&toDate=2026-12-31");
            Assert.Equal(HttpStatusCode.OK, rangeResp.StatusCode);

            // Admin gọi sp_GetTop5SellingProducts
            var top5Resp = await admin.GetAsync("/api/reports/top-5-selling-products");
            Assert.Equal(HttpStatusCode.OK, top5Resp.StatusCode);
            using var top5Doc = JsonDocument.Parse(await top5Resp.Content.ReadAsStringAsync());
            Assert.Equal(5, top5Doc.RootElement.GetProperty("data").GetArrayLength());
        }

        [Fact]
        public async Task TC36_Buoi5_Checkout_OversellTriggersAcidRollback_NoDirtyOrderOrStockLoss()
        {
            var cashier = await CreateClientWithRoleAsync("cashier01", "123456");

            // Đọc tồn kho SP 1 trước khi test
            var beforeResp = await cashier.GetAsync("/api/ado-products/barcode/893600100001");
            using var beforeDoc = JsonDocument.Parse(await beforeResp.Content.ReadAsStringAsync());
            int stockBefore = beforeDoc.RootElement.GetProperty("stockQuantity").GetInt32();

            // Giỏ hàng có SP 1 hợp lệ (SL = 1) nhưng SP 2 vượt tồn kho (SL = 999)
            var badCheckout = await cashier.PostAsJsonAsync("/api/checkout", new
            {
                CashierUsername = "cashier01",
                CustomerId = 1,
                Items = new[]
                {
                    new { ProductId = 1, Quantity = 1, UnitPrice = 29000m },
                    new { ProductId = 2, Quantity = 999, UnitPrice = 15000m }
                }
            });

            Assert.Equal(HttpStatusCode.BadRequest, badCheckout.StatusCode);
            var errJson = await badCheckout.Content.ReadAsStringAsync();
            Assert.Contains("Rollback", errJson);

            // Kiểm chứng ACID: SP 1 KHÔNG hề bị trừ 1 đơn vị nào!
            var afterResp = await cashier.GetAsync("/api/ado-products/barcode/893600100001");
            using var afterDoc = JsonDocument.Parse(await afterResp.Content.ReadAsStringAsync());
            int stockAfter = afterDoc.RootElement.GetProperty("stockQuantity").GetInt32();
            Assert.Equal(stockBefore, stockAfter);
        }

        [Fact]
        public async Task TC37_Buoi5_CheckoutCommit_And_CancelOrderRestoresStockAndPoints()
        {
            var admin = await CreateClientWithRoleAsync("admin", "123456");
            var cashier = await CreateClientWithRoleAsync("cashier01", "123456");

            // Đọc tồn kho SP 1 & điểm thưởng Khách 1 trước khi giao dịch
            using var pBeforeDoc = JsonDocument.Parse(await (await cashier.GetAsync("/api/ado-products/barcode/893600100001")).Content.ReadAsStringAsync());
            int stockBefore = pBeforeDoc.RootElement.GetProperty("stockQuantity").GetInt32();

            using var cBeforeDoc = JsonDocument.Parse(await (await cashier.GetAsync("/api/customers/1")).Content.ReadAsStringAsync());
            int pointsBefore = cBeforeDoc.RootElement.GetProperty("rewardPoints").GetInt32();

            // 1. Thanh toán hợp lệ (Commit Transaction): 2 x 29,000 = 58,000 => +5 điểm thưởng
            var okCheckout = await cashier.PostAsJsonAsync("/api/checkout", new
            {
                CashierUsername = "cashier01",
                CustomerId = 1,
                Items = new[]
                {
                    new { ProductId = 1, Quantity = 2, UnitPrice = 29000m }
                }
            });
            Assert.Equal(HttpStatusCode.OK, okCheckout.StatusCode);
            using var orderDoc = JsonDocument.Parse(await okCheckout.Content.ReadAsStringAsync());
            int createdOrderId = orderDoc.RootElement.GetProperty("orderId").GetInt32();
            Assert.Equal(5, orderDoc.RootElement.GetProperty("rewardPointsAdded").GetInt32());

            // Kiểm chứng tồn kho đã giảm 2 & điểm đã tăng 5
            using var pMidDoc = JsonDocument.Parse(await (await cashier.GetAsync("/api/ado-products/barcode/893600100001")).Content.ReadAsStringAsync());
            Assert.Equal(stockBefore - 2, pMidDoc.RootElement.GetProperty("stockQuantity").GetInt32());

            using var cMidDoc = JsonDocument.Parse(await (await cashier.GetAsync("/api/customers/1")).Content.ReadAsStringAsync());
            Assert.Equal(pointsBefore + 5, cMidDoc.RootElement.GetProperty("rewardPoints").GetInt32());

            // 2. Cashier không được hủy hóa đơn (403); Admin hủy thành công và hoàn trả tồn kho + điểm
            Assert.Equal(HttpStatusCode.Forbidden, (await cashier.DeleteAsync($"/api/checkout/cancel/{createdOrderId}")).StatusCode);

            var cancelResp = await admin.DeleteAsync($"/api/checkout/cancel/{createdOrderId}");
            Assert.Equal(HttpStatusCode.OK, cancelResp.StatusCode);

            // Kiểm chứng tồn kho & điểm trở về đúng 100% giá trị ban đầu!
            using var pAfterDoc = JsonDocument.Parse(await (await cashier.GetAsync("/api/ado-products/barcode/893600100001")).Content.ReadAsStringAsync());
            Assert.Equal(stockBefore, pAfterDoc.RootElement.GetProperty("stockQuantity").GetInt32());

            using var cAfterDoc = JsonDocument.Parse(await (await cashier.GetAsync("/api/customers/1")).Content.ReadAsStringAsync());
            Assert.Equal(pointsBefore, cAfterDoc.RootElement.GetProperty("rewardPoints").GetInt32());
        }
    }
}
