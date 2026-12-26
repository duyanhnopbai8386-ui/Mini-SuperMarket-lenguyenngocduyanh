/*
 * Họ tên sinh viên: Lê Nguyễn Ngọc Duy Anh
 * Mã sinh viên: 2124110340
 * Mô tả: API Thanh toán POS đa bảng & Hủy đơn hoàn kho bọc SqlTransaction chuẩn ACID (Tiết 4-5 - Buổi 5)
 */
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CheckoutController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CheckoutController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // POST: api/checkout
        // Thanh toán hóa đơn, lưu chi tiết, trừ tồn kho & cộng điểm thưởng trong 1 SqlTransaction (ACID)
        // =========================================================================
        [HttpPost]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult ProcessCheckout([FromBody] MiniSupermarket.API.Models.CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { success = false, message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });
            }

            if (string.IsNullOrWhiteSpace(request.CashierUsername))
            {
                return BadRequest(new { success = false, message = "Thiếu thông tin tài khoản thu ngân lập hóa đơn!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using var connection = new SqlConnection(connectionString);
            connection.Open();

            // Khởi tạo SqlTransaction bảo vệ toàn bộ 4 thao tác đa bảng theo chuẩn ACID
            using var transaction = connection.BeginTransaction();

            try
            {
                foreach (var item in request.Items)
                {
                    if (item.Quantity <= 0)
                    {
                        throw new InvalidOperationException($"Số lượng mua của sản phẩm ID {item.ProductId} phải lớn hơn 0!");
                    }
                }

                decimal finalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice);
                int totalItems = request.Items.Sum(i => i.Quantity);
                int rewardPoints = (int)(finalAmount / 10000m);

                // Sinh mã hóa đơn Circle K Express: CK-YYYYMMDD-XXXX
                string orderCode = $"CK-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpper()}";

                // BƯỚC 1: TẠO HÓA ĐƠN TỔNG THỂ TRONG BẢNG Orders (lấy OrderId bằng OUTPUT INSERTED.OrderId)
                const string insertOrderSql = @"
                    INSERT INTO dbo.Orders (OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints)
                    OUTPUT INSERTED.OrderId
                    VALUES (@OrderCode, GETDATE(), @CashierUsername, @CustomerId, @TotalItems, @FinalAmount, @RewardPoints)";

                int orderId;
                using (var cmdOrder = new SqlCommand(insertOrderSql, connection, transaction))
                {
                    cmdOrder.Parameters.AddWithValue("@OrderCode", orderCode);
                    cmdOrder.Parameters.AddWithValue("@CashierUsername", request.CashierUsername.Trim());
                    cmdOrder.Parameters.AddWithValue("@CustomerId", request.CustomerId);
                    cmdOrder.Parameters.AddWithValue("@TotalItems", totalItems);
                    cmdOrder.Parameters.AddWithValue("@FinalAmount", finalAmount);
                    cmdOrder.Parameters.AddWithValue("@RewardPoints", rewardPoints);

                    orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                }

                // BƯỚC 2 & 3: KIỂM TRA TỒN KHO, LƯU OrderDetails VÀ TRỪ TỒN KHO TRONG Products
                foreach (var item in request.Items)
                {
                    const string checkStockSql = "SELECT StockQuantity, ProductName FROM dbo.Products WHERE ProductId = @ProductId";
                    int currentStock;
                    string productName;

                    using (var cmdCheck = new SqlCommand(checkStockSql, connection, transaction))
                    {
                        cmdCheck.Parameters.AddWithValue("@ProductId", item.ProductId);
                        using var reader = cmdCheck.ExecuteReader();
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException($"Không tìm thấy sản phẩm có ID: {item.ProductId}");
                        }

                        currentStock = Convert.ToInt32(reader["StockQuantity"]);
                        productName = reader["ProductName"].ToString() ?? string.Empty;
                    }

                    // ĐIỂM KIỂM SOÁT ACID: Vượt quá tồn kho -> ném ngoại lệ để Rollback toàn bộ giao dịch!
                    if (currentStock < item.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! " +
                            $"(Tồn kho thực tế: {currentStock}, Số lượng yêu cầu mua: {item.Quantity})");
                    }

                    const string insertDetailSql = @"
                        INSERT INTO dbo.OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                        VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal)";

                    using (var cmdDetail = new SqlCommand(insertDetailSql, connection, transaction))
                    {
                        cmdDetail.Parameters.AddWithValue("@OrderId", orderId);
                        cmdDetail.Parameters.AddWithValue("@ProductId", item.ProductId);
                        cmdDetail.Parameters.AddWithValue("@Quantity", item.Quantity);
                        cmdDetail.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                        cmdDetail.Parameters.AddWithValue("@LineTotal", item.Quantity * item.UnitPrice);
                        cmdDetail.ExecuteNonQuery();
                    }

                    const string updateStockSql = @"
                        UPDATE dbo.Products
                        SET StockQuantity = StockQuantity - @Qty
                        WHERE ProductId = @ProductId";

                    using (var cmdStock = new SqlCommand(updateStockSql, connection, transaction))
                    {
                        cmdStock.Parameters.AddWithValue("@Qty", item.Quantity);
                        cmdStock.Parameters.AddWithValue("@ProductId", item.ProductId);
                        cmdStock.ExecuteNonQuery();
                    }
                }

                // BƯỚC 4: CỘNG ĐIỂM TÍCH LŨY CHO KHÁCH HÀNG TRONG BẢNG Customers
                if (rewardPoints > 0)
                {
                    const string updatePointsSql = @"
                        UPDATE dbo.Customers
                        SET RewardPoints = RewardPoints + @Points
                        WHERE CustomerId = @CustomerId";

                    using var cmdCustomer = new SqlCommand(updatePointsSql, connection, transaction);
                    cmdCustomer.Parameters.AddWithValue("@Points", rewardPoints);
                    cmdCustomer.Parameters.AddWithValue("@CustomerId", request.CustomerId);
                    cmdCustomer.ExecuteNonQuery();
                }

                // BƯỚC 5: XÁC NHẬN GHI ĐĨA VĨNH VIỄN (COMMIT)
                transaction.Commit();

                return Ok(new
                {
                    success = true,
                    message = "Thanh toán hóa đơn POS thành công!",
                    orderId,
                    orderCode,
                    totalItems,
                    finalAmount,
                    rewardPointsAdded = rewardPoints
                });
            }
            catch (Exception ex)
            {
                // BƯỚC 6: HOÀN TÁC SẠCH SẼ TOÀN BỘ GIAO DỊCH KHI CÓ BẤT KỲ LỖI NÀO (ROLLBACK)
                try
                {
                    transaction.Rollback();
                }
                catch (Exception rollbackEx)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                    errorDetail = ex.Message
                });
            }
        }

        // =========================================================================
        // BÀI TẬP MỞ RỘNG TIẾT 5: HỦY ĐƠN HÀNG & HOÀN TRẢ TỒN KHO BẰNG SqlTransaction
        // DELETE: api/checkout/cancel/{orderId}
        // =========================================================================
        [HttpDelete("cancel/{orderId:int}")]
        [Authorize(Roles = "Admin")]
        public IActionResult CancelOrder(int orderId)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using var connection = new SqlConnection(connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                // 1. Kiểm tra hóa đơn và đọc CustomerId, RewardPoints
                const string getOrderSql = "SELECT CustomerId, RewardPoints FROM dbo.Orders WHERE OrderId = @OrderId";
                int customerId;
                int pointsToDeduct;

                using (var cmdGet = new SqlCommand(getOrderSql, connection, transaction))
                {
                    cmdGet.Parameters.AddWithValue("@OrderId", orderId);
                    using var reader = cmdGet.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException($"Không tìm thấy hóa đơn ID = {orderId} để hủy!");
                    }
                    customerId = Convert.ToInt32(reader["CustomerId"]);
                    pointsToDeduct = Convert.ToInt32(reader["RewardPoints"]);
                }

                // 2. Lấy toàn bộ mặt hàng trong hóa đơn để hoàn trả tồn kho
                var itemsToRestore = new List<(int ProductId, int Quantity)>();
                const string getDetailsSql = "SELECT ProductId, Quantity FROM dbo.OrderDetails WHERE OrderId = @OrderId";

                using (var cmdDetails = new SqlCommand(getDetailsSql, connection, transaction))
                {
                    cmdDetails.Parameters.AddWithValue("@OrderId", orderId);
                    using var reader = cmdDetails.ExecuteReader();
                    while (reader.Read())
                    {
                        itemsToRestore.Add((
                            Convert.ToInt32(reader["ProductId"]),
                            Convert.ToInt32(reader["Quantity"])
                        ));
                    }
                }

                // 3. Cộng trả lại số lượng tồn kho cho từng sản phẩm trong dbo.Products
                foreach (var item in itemsToRestore)
                {
                    const string restoreStockSql = @"
                        UPDATE dbo.Products
                        SET StockQuantity = StockQuantity + @Qty
                        WHERE ProductId = @ProductId";

                    using var cmdRestore = new SqlCommand(restoreStockSql, connection, transaction);
                    cmdRestore.Parameters.AddWithValue("@Qty", item.Quantity);
                    cmdRestore.Parameters.AddWithValue("@ProductId", item.ProductId);
                    cmdRestore.ExecuteNonQuery();
                }

                // 4. Khấu trừ lại số điểm thưởng đã tặng (đảm bảo không bị âm)
                if (pointsToDeduct > 0)
                {
                    const string deductPointsSql = @"
                        UPDATE dbo.Customers
                        SET RewardPoints = CASE
                            WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                            ELSE 0
                        END
                        WHERE CustomerId = @CustomerId";

                    using var cmdDeduct = new SqlCommand(deductPointsSql, connection, transaction);
                    cmdDeduct.Parameters.AddWithValue("@Pts", pointsToDeduct);
                    cmdDeduct.Parameters.AddWithValue("@CustomerId", customerId);
                    cmdDeduct.ExecuteNonQuery();
                }

                // 5. Xóa chi tiết hóa đơn trước để tránh vi phạm khóa ngoại
                using (var cmdDelDetails = new SqlCommand("DELETE FROM dbo.OrderDetails WHERE OrderId = @OrderId", connection, transaction))
                {
                    cmdDelDetails.Parameters.AddWithValue("@OrderId", orderId);
                    cmdDelDetails.ExecuteNonQuery();
                }

                // 6. Xóa hóa đơn tổng trong dbo.Orders
                using (var cmdDelOrder = new SqlCommand("DELETE FROM dbo.Orders WHERE OrderId = @OrderId", connection, transaction))
                {
                    cmdDelOrder.Parameters.AddWithValue("@OrderId", orderId);
                    cmdDelOrder.ExecuteNonQuery();
                }

                // 7. Xác nhận lưu vĩnh viễn (Commit)
                transaction.Commit();

                return Ok(new
                {
                    success = true,
                    orderId,
                    restoredItems = itemsToRestore.Count,
                    pointsDeducted = pointsToDeduct,
                    message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả toàn bộ tồn kho vào CSDL!"
                });
            }
            catch (Exception ex)
            {
                try
                {
                    transaction.Rollback();
                }
                catch { }

                return BadRequest(new
                {
                    success = false,
                    message = "Hủy hóa đơn thất bại, giao dịch đã được Rollback!",
                    errorDetail = ex.Message
                });
            }
        }
    }
}
