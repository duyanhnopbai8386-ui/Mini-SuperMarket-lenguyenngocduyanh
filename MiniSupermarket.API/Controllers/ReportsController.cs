/*
 * Họ tên sinh viên: Lê Nguyễn Ngọc Duy Anh
 * Mã sinh viên: 2124110340
 * Mô tả: Controller ADO.NET thực thi Stored Procedure xuất báo cáo doanh thu ca bán (Tiết 3 - Buổi 5)
 */
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin được phép xem báo cáo doanh thu cửa hàng
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // GET: api/reports/revenue-by-cashier
        // Gọi Stored Procedure sp_GetRevenueByCashier qua SqlDataReader
        // =========================================================================
        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.sp_GetRevenueByCashier", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        reportList.Add(new CashierRevenueDto
                        {
                            CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                            TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                            TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                ? Convert.ToDecimal(reader["TotalRevenue"])
                                : 0m,
                            TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                ? Convert.ToInt32(reader["TotalPointsAwarded"])
                                : 0
                        });
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi Stored Procedure sp_GetRevenueByCashier: " + ex.Message
                    });
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // BÀI TẬP 3.1: GET api/reports/revenue-by-date-range?fromDate=...&toDate=...
        // Gọi Stored Procedure sp_GetRevenueByDateRange có tham số @FromDate, @ToDate
        // =========================================================================
        [HttpGet("revenue-by-date-range")]
        public IActionResult GetRevenueByDateRange([FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null)
        {
            var start = fromDate ?? new DateTime(2026, 12, 1);
            var end = toDate ?? DateTime.Now.Date.AddDays(1).AddSeconds(-1);

            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.sp_GetRevenueByDateRange", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromDate", start);
                command.Parameters.AddWithValue("@ToDate", end);

                try
                {
                    connection.Open();
                    using var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        reportList.Add(new CashierRevenueDto
                        {
                            CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                            TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                            TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                ? Convert.ToDecimal(reader["TotalRevenue"])
                                : 0m,
                            TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                                ? Convert.ToInt32(reader["TotalPointsAwarded"])
                                : 0
                        });
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi Stored Procedure sp_GetRevenueByDateRange: " + ex.Message
                    });
                }
            }

            return Ok(new
            {
                success = true,
                fromDate = start.ToString("yyyy-MM-dd HH:mm:ss"),
                toDate = end.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // BÀI TẬP 3.2: GET api/reports/top-5-selling-products
        // Gọi Stored Procedure sp_GetTop5SellingProducts phục vụ Dashboard Admin
        // =========================================================================
        [HttpGet("top-5-selling-products")]
        public IActionResult GetTop5SellingProducts()
        {
            var topList = new List<TopSellingProductDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.sp_GetTop5SellingProducts", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using var reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        topList.Add(new TopSellingProductDto
                        {
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            Barcode = reader["Barcode"].ToString() ?? string.Empty,
                            ProductName = reader["ProductName"].ToString() ?? string.Empty,
                            TotalQuantitySold = Convert.ToInt32(reader["TotalQuantitySold"]),
                            TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                                ? Convert.ToDecimal(reader["TotalRevenue"])
                                : 0m
                        });
                    }
                }
                catch (SqlException ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi thực thi Stored Procedure sp_GetTop5SellingProducts: " + ex.Message
                    });
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = topList
            });
        }
    }
}
