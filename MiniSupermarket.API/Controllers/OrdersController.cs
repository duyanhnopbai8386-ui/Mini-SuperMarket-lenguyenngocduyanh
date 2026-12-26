using System.ComponentModel.DataAnnotations;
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
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 0.1. GET /api/orders - Danh sách toàn bộ hóa đơn bán lẻ (Admin & Cashier)
        [HttpGet]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderId)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.CreatedDate,
                    o.CashierUsername,
                    o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    o.TotalItems,
                    o.FinalAmount,
                    o.RewardPoints
                })
                .ToListAsync();

            return Ok(orders);
        }

        // 0.2. GET /api/orders/{id} - Chi tiết 1 hóa đơn kèm các dòng sản phẩm (Admin & Cashier)
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound(new { message = $"Không tìm thấy đơn hàng ID = {id}!" });
            }

            return Ok(new
            {
                order.OrderId,
                order.OrderCode,
                order.CreatedDate,
                order.CashierUsername,
                order.CustomerId,
                CustomerName = order.Customer?.CustomerName ?? "Khách vãng lai",
                order.TotalItems,
                order.FinalAmount,
                order.RewardPoints,
                OrderDetails = order.OrderDetails.Select(od => new
                {
                    od.OrderDetailId,
                    od.ProductId,
                    Barcode = od.Product?.Barcode ?? string.Empty,
                    ProductName = od.Product?.ProductName ?? $"SP #{od.ProductId}",
                    od.Quantity,
                    od.UnitPrice,
                    od.LineTotal
                }).ToList()
            });
        }

        // 0.3. GET /api/orders/search?keyword=... - Tìm kiếm đơn hàng theo Mã đơn, Thu ngân hoặc Khách hàng
        [HttpGet("search")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return await GetAll();
            }

            var kw = keyword.Trim();
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Where(o => o.OrderCode.Contains(kw)
                         || o.CashierUsername.Contains(kw)
                         || (o.Customer != null && o.Customer.CustomerName.Contains(kw)))
                .OrderByDescending(o => o.OrderId)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.CreatedDate,
                    o.CashierUsername,
                    o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    o.TotalItems,
                    o.FinalAmount,
                    o.RewardPoints
                })
                .ToListAsync();

            return Ok(orders);
        }

        // 1. POST /api/orders/checkout - Thanh toán quầy POS, tự động trừ tồn kho & tích điểm (Admin & Cashier)
        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] PosOrderCheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }

            var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToDictionaryAsync(p => p.ProductId);

            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                {
                    return BadRequest(new { message = "Số lượng sản phẩm phải lớn hơn 0!" });
                }
                if (!products.TryGetValue(item.ProductId, out var prod))
                {
                    return NotFound(new { message = $"Không tìm thấy sản phẩm ID = {item.ProductId}!" });
                }
                if (prod.StockQuantity < item.Quantity)
                {
                    return BadRequest(new { message = $"Sản phẩm '{prod.ProductName}' chỉ còn tồn {prod.StockQuantity} {prod.Unit}!" });
                }
            }

            Customer? customer = null;
            if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
            {
                var phone = request.CustomerPhone.Trim();
                customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
            }

            // Nếu khách vãng lai không có SĐT, gán khách mặc định đầu tiên để giữ toàn vẹn FK
            customer ??= await _context.Customers.OrderBy(c => c.CustomerId).FirstOrDefaultAsync();
            if (customer == null)
            {
                return BadRequest(new { message = "Chưa có dữ liệu khách hàng trong hệ thống!" });
            }

            var cashier = !string.IsNullOrWhiteSpace(request.CashierUsername)
                ? request.CashierUsername.Trim()
                : (User.Identity?.Name ?? "cashier");

            decimal finalAmount = 0;
            int totalItems = 0;
            var details = new List<OrderDetail>();

            foreach (var item in request.Items)
            {
                var prod = products[item.ProductId];
                var unitPrice = item.UnitPrice > 0 ? item.UnitPrice : prod.Price;
                var lineTotal = unitPrice * item.Quantity;

                finalAmount += lineTotal;
                totalItems += item.Quantity;

                // Tự động trừ tồn kho Circle K Express
                prod.StockQuantity -= item.Quantity;

                details.Add(new OrderDetail
                {
                    ProductId = prod.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice,
                    LineTotal = lineTotal
                });
            }

            int earnedPoints = (int)(finalAmount / 10000m);
            if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
            {
                customer.RewardPoints += earnedPoints;
                customer.MembershipRank = customer.RewardPoints switch
                {
                    >= 500 => "Bạch Kim",
                    >= 300 => "Vàng",
                    >= 100 => "Bạc",
                    _ => "Chuẩn"
                };
            }

            var order = new Order
            {
                OrderCode = $"CK{DateTime.Now:yyyyMMdd-HHmmss}-{Random.Shared.Next(100, 999)}",
                CreatedDate = DateTime.Now,
                CashierUsername = cashier,
                CustomerId = customer.CustomerId,
                TotalItems = totalItems,
                FinalAmount = finalAmount,
                RewardPoints = earnedPoints,
                OrderDetails = details
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Created(string.Empty, new
            {
                success = true,
                order.OrderId,
                order.OrderCode,
                order.CreatedDate,
                order.CashierUsername,
                CustomerName = customer.CustomerName,
                order.TotalItems,
                order.FinalAmount,
                order.RewardPoints
            });
        }

        // 2. GET /api/orders/quick-report - Báo cáo Doanh thu nhanh (CHỈ ADMIN)
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date = null, [FromQuery] bool all = false)
        {
            var ordersQuery = _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .AsQueryable();

            if (!all && date.HasValue)
            {
                var start = date.Value.Date;
                var end = start.AddDays(1);
                ordersQuery = ordersQuery.Where(o => o.CreatedDate >= start && o.CreatedDate < end);
            }

            var orders = await ordersQuery
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();

            var totalOrders = orders.Count;
            var totalRevenue = orders.Sum(o => o.FinalAmount);

            var bestSeller = orders
                .SelectMany(o => o.OrderDetails)
                .GroupBy(od => new { od.ProductId, Name = od.Product?.ProductName ?? $"SP #{od.ProductId}" })
                .Select(g => new
                {
                    ProductName = g.Key.Name,
                    TotalQty = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.LineTotal)
                })
                .OrderByDescending(x => x.TotalQty)
                .ThenByDescending(x => x.Revenue)
                .FirstOrDefault();

            return Ok(new
            {
                Date = all ? "Toàn bộ thời gian" : (date?.ToString("dd/MM/yyyy") ?? "Toàn bộ thời gian"),
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                BestSellerName = bestSeller?.ProductName ?? "Chưa có dữ liệu",
                BestSellerQuantity = bestSeller?.TotalQty ?? 0,
                Orders = orders.Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.CreatedDate,
                    o.CashierUsername,
                    CustomerName = o.Customer?.CustomerName ?? "Khách vãng lai",
                    o.TotalItems,
                    o.FinalAmount,
                    o.RewardPoints
                })
            });
        }
    }

    public class PosOrderCheckoutRequestDto
    {
        public string? CashierUsername { get; set; }
        public string? CustomerPhone { get; set; }
        [Required]
        public List<PosOrderCheckoutItemDto> Items { get; set; } = new();
    }

    public class PosOrderCheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
