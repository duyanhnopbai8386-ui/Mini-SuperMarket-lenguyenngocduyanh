using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. GET /api/products - Danh sách sản phẩm (hỗ trợ lọc theo từ khóa/mã vạch và nhóm hàng)
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? keyword = null, [FromQuery] int? categoryId = null)
        {
            var query = _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(p => p.Barcode.Contains(kw) || p.ProductName.Contains(kw));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var products = await query
                .OrderBy(p => p.ProductId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.CostPrice,
                    p.Price,
                    p.StockQuantity,
                    p.MinStockLevel,
                    IsLowStock = p.StockQuantity <= p.MinStockLevel,
                    p.Unit,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .ToListAsync();

            return Ok(products);
        }

        // 2. GET /api/products/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            }

            return Ok(product);
        }

        // 3. GET /api/products/barcode/{barcode} - Phục vụ quét mã vạch trên quầy FormPOS
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new { message = "Vui lòng nhập mã vạch!" });
            }

            var code = barcode.Trim();
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Barcode == code);

            if (product == null)
            {
                return NotFound(new { message = $"Không tìm thấy sản phẩm với mã vạch '{code}'!" });
            }

            return Ok(new
            {
                product.ProductId,
                product.Barcode,
                product.ProductName,
                product.CostPrice,
                product.Price,
                product.StockQuantity,
                product.MinStockLevel,
                IsLowStock = product.StockQuantity <= product.MinStockLevel,
                product.Unit,
                product.CategoryId,
                CategoryName = product.Category != null ? product.Category.CategoryName : string.Empty
            });
        }

        // 4. GET /api/products/with-category - Eager Loading (.Include)
        [HttpGet("with-category")]
        public async Task<IActionResult> GetWithCategory()
        {
            return await GetAll();
        }

        // 5. GET /api/products/low-stock - Cảnh báo tồn kho tự động Circle K Express (Admin & Warehouse)
        [HttpGet("low-stock")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> GetLowStock()
        {
            var lowStockProducts = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Where(p => p.StockQuantity <= p.MinStockLevel)
                .OrderBy(p => p.StockQuantity)
                .Select(p => new
                {
                    p.ProductId,
                    p.Barcode,
                    p.ProductName,
                    p.CostPrice,
                    p.Price,
                    p.StockQuantity,
                    p.MinStockLevel,
                    ShortageQuantity = p.MinStockLevel - p.StockQuantity,
                    IsLowStock = true,
                    p.Unit,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.CategoryName : string.Empty
                })
                .ToListAsync();

            return Ok(lowStockProducts);
        }

        // 6. POST /api/products - Thêm mới sản phẩm (Admin & Warehouse; Cashier bị 403)
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product newProd)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            newProd.Barcode = newProd.Barcode.Trim();
            newProd.ProductName = newProd.ProductName.Trim();
            if (string.IsNullOrWhiteSpace(newProd.Unit))
            {
                newProd.Unit = "Cái";
            }

            if (await _context.Products.AnyAsync(p => p.Barcode == newProd.Barcode))
            {
                return Conflict(new { message = "Mã vạch sản phẩm này đã tồn tại!" });
            }

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == newProd.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }

            newProd.ProductId = 0;
            _context.Products.Add(newProd);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newProd.ProductId }, newProd);
        }

        // 7. PUT /api/products/{id} - Cập nhật sản phẩm & tồn kho (Admin & Warehouse)
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product updateProd)
        {
            var prod = await _context.Products.FindAsync(id);
            if (prod == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
            }

            var trimmedBarcode = updateProd.Barcode.Trim();
            if (await _context.Products.AnyAsync(p => p.ProductId != id && p.Barcode == trimmedBarcode))
            {
                return Conflict(new { message = "Mã vạch đã thuộc về sản phẩm khác!" });
            }

            if (!await _context.Categories.AnyAsync(c => c.CategoryId == updateProd.CategoryId))
            {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }

            prod.Barcode = trimmedBarcode;
            prod.ProductName = updateProd.ProductName.Trim();
            prod.CostPrice = updateProd.CostPrice;
            prod.Price = updateProd.Price;
            prod.StockQuantity = updateProd.StockQuantity;
            prod.MinStockLevel = updateProd.MinStockLevel > 0 ? updateProd.MinStockLevel : prod.MinStockLevel;
            prod.Unit = string.IsNullOrWhiteSpace(updateProd.Unit) ? prod.Unit : updateProd.Unit.Trim();
            prod.CategoryId = updateProd.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 8. DELETE /api/products/{id} - Xóa sản phẩm (Admin & Warehouse)
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var prod = await _context.Products.FindAsync(id);
            if (prod == null)
            {
                return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            }

            if (await _context.OrderDetails.AnyAsync(od => od.ProductId == id))
            {
                return Conflict(new { message = "Không thể xóa sản phẩm đã phát sinh trong lịch sử hóa đơn!" });
            }

            _context.Products.Remove(prod);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
