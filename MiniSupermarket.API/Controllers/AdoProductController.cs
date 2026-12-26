/*
 * Họ tên sinh viên: Lê Nguyễn Ngọc Duy Anh
 * Mã sinh viên: 2124110340
 * Mô tả: Controller ADO.NET thuần - Tra cứu mã vạch siêu tốc (SqlDataReader),
 *        tải bộ đệm ngắt kết nối (DataTable/SqlDataAdapter), ExecuteScalar & ExecuteNonQuery
 */
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers
{
    public class ProductLookupDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }

    public class CategoryProductCountDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int TotalProducts { get; set; }
    }

    public class StockUpdateRequestDto
    {
        public int StockQuantity { get; set; }
    }

    [Route("api/ado-products")]
    [ApiController]
    [Authorize]
    public class AdoProductController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AdoProductController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // TIẾT 1 (ExecuteScalar): Đếm tổng số mặt hàng trong kho Circle K Express
        // GET: api/ado-products/total-count
        // =========================================================================
        [HttpGet("total-count")]
        public IActionResult GetTotalProductCount()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using var connection = new SqlConnection(connectionString);
            using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.Products", connection);
            try
            {
                connection.Open();
                int totalCount = Convert.ToInt32(command.ExecuteScalar());
                return Ok(new { totalProducts = totalCount });
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
            }
        }

        // =========================================================================
        // TIẾT 1 (ExecuteNonQuery + SqlParameter): Cập nhật tồn kho an toàn chống SQL Injection
        // PUT: api/ado-products/{id}/stock
        // =========================================================================
        [HttpPut("{id:int}/stock")]
        [Authorize(Roles = "Admin,Warehouse")]
        public IActionResult UpdateStockSafe(int id, [FromBody] StockUpdateRequestDto request)
        {
            if (request.StockQuantity < 0)
            {
                return BadRequest(new { message = "Số lượng tồn kho không được âm!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            using var connection = new SqlConnection(connectionString);
            const string updateSql = "UPDATE dbo.Products SET StockQuantity = @Stock WHERE ProductId = @Id";

            using var command = new SqlCommand(updateSql, connection);
            command.Parameters.AddWithValue("@Stock", request.StockQuantity);
            command.Parameters.AddWithValue("@Id", id);

            try
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected == 0)
                {
                    return NotFound(new { message = $"Không tìm thấy sản phẩm ID = {id}!" });
                }

                return Ok(new
                {
                    success = true,
                    productId = id,
                    newStockQuantity = request.StockQuantity,
                    rowsAffected
                });
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi cập nhật SQL: " + ex.Message });
            }
        }

        // =========================================================================
        // TIẾT 2 - THAO TÁC 1: TRA CỨU MÃ VẠCH SIÊU TỐC (CONNECTED MODE - SQLDATAREADER)
        // GET: api/ado-products/barcode/893600100001
        // =========================================================================
        [HttpGet("barcode/{barcode}")]
        public IActionResult GetProductByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new { message = "Mã vạch không được để trống!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using var connection = new SqlConnection(connectionString);
            const string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                   FROM dbo.Products
                                   WHERE Barcode = @Barcode";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Barcode", barcode.Trim());

            try
            {
                connection.Open();
                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    var productDto = new ProductLookupDto
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        Barcode = reader["Barcode"].ToString() ?? string.Empty,
                        ProductName = reader["ProductName"].ToString() ?? string.Empty,
                        Price = Convert.ToDecimal(reader["Price"]),
                        StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                    };

                    return Ok(productDto);
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
            }

            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
        }

        // =========================================================================
        // TIẾT 2 - THAO TÁC 2: TẢI DANH SÁCH LƯU ĐỆM (DISCONNECTED MODE - DATATABLE & ADAPTER)
        // GET: api/ado-products/disconnected-cache
        // =========================================================================
        [HttpGet("disconnected-cache")]
        public IActionResult GetProductsDisconnected()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            var productTable = new DataTable("CachedProducts");

            using (var connection = new SqlConnection(connectionString))
            {
                const string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                       FROM dbo.Products
                                       ORDER BY ProductId ASC";
                using var command = new SqlCommand(query, connection);
                using var adapter = new SqlDataAdapter(command);
                // Fill() tự động Open -> Đổ DataTable -> Close kết nối
                adapter.Fill(productTable);
            }

            // Đọc dữ liệu hoàn toàn trên RAM (kết nối CSDL đã đóng)
            var resultList = new List<ProductLookupDto>();
            foreach (DataRow row in productTable.Rows)
            {
                resultList.Add(new ProductLookupDto
                {
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    Barcode = row["Barcode"].ToString() ?? string.Empty,
                    ProductName = row["ProductName"].ToString() ?? string.Empty,
                    Price = Convert.ToDecimal(row["Price"]),
                    StockQuantity = Convert.ToInt32(row["StockQuantity"])
                });
            }

            return Ok(new
            {
                totalLoaded = productTable.Rows.Count,
                cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = resultList
            });
        }

        // =========================================================================
        // BÀI TẬP 2.1: Lọc sản phẩm theo ngưỡng tồn kho bằng SqlDataReader & SqlParameter
        // GET: api/ado-products/filter-stock?minStock=50
        // =========================================================================
        [HttpGet("filter-stock")]
        public IActionResult FilterByStock([FromQuery] int minStock = 50)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            var resultList = new List<ProductLookupDto>();

            using var connection = new SqlConnection(connectionString);
            const string query = @"SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                                   FROM dbo.Products
                                   WHERE StockQuantity <= @MinStock
                                   ORDER BY StockQuantity ASC";

            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@MinStock", minStock);

            try
            {
                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    resultList.Add(new ProductLookupDto
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        Barcode = reader["Barcode"].ToString() ?? string.Empty,
                        ProductName = reader["ProductName"].ToString() ?? string.Empty,
                        Price = Convert.ToDecimal(reader["Price"]),
                        StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                    });
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn SQL: " + ex.Message });
            }

            return Ok(new
            {
                threshold = minStock,
                totalMatched = resultList.Count,
                data = resultList
            });
        }

        // =========================================================================
        // BÀI TẬP 2.2: Đếm số lượng sản phẩm theo từng nhóm danh mục bằng DataTable
        // GET: api/ado-products/count-by-category
        // =========================================================================
        [HttpGet("count-by-category")]
        public IActionResult CountByCategoryDisconnected()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            var table = new DataTable("CategoryCounts");

            using (var connection = new SqlConnection(connectionString))
            {
                const string query = @"SELECT c.CategoryId, c.CategoryName, COUNT(p.ProductId) AS TotalProducts
                                       FROM dbo.Categories c
                                       LEFT JOIN dbo.Products p ON c.CategoryId = p.CategoryId
                                       GROUP BY c.CategoryId, c.CategoryName
                                       ORDER BY c.CategoryId ASC";
                using var command = new SqlCommand(query, connection);
                using var adapter = new SqlDataAdapter(command);
                adapter.Fill(table);
            }

            var result = new List<CategoryProductCountDto>();
            foreach (DataRow row in table.Rows)
            {
                result.Add(new CategoryProductCountDto
                {
                    CategoryId = Convert.ToInt32(row["CategoryId"]),
                    CategoryName = row["CategoryName"].ToString() ?? string.Empty,
                    TotalProducts = Convert.ToInt32(row["TotalProducts"])
                });
            }

            return Ok(result);
        }
    }
}
