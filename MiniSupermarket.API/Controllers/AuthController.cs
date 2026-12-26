using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly SupermarketDbContext _context;

        // Tài khoản dự phòng cho kịch bản kiểm thử nhanh Buổi 2 & Buổi 4 (15 tài khoản phân quyền)
        private static readonly Dictionary<string, (string Password, string Role, string FullName)> _fallbackUsers =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["admin01"] = ("123456", "Admin", "Nguyễn Quản Trị"),
                ["admin02"] = ("123456", "Admin", "Trần Giám Đốc"),
                ["admin_backup"] = ("123456", "Admin", "Đặng Hỗ Trợ"),
                ["supervisor"] = ("123456", "Admin", "Mai Giám Sát"),
                ["cashier"] = ("123456", "Cashier", "Thu Ngân Circle K"),
                ["warehouse"] = ("123456", "Warehouse", "Thủ Kho Circle K"),
                ["ware01"] = ("123456", "Warehouse", "Ngô Quản Kho"),
                ["ware02"] = ("123456", "Warehouse", "Bùi Kiểm Kê"),
                ["ware03"] = ("123456", "Warehouse", "Dương Thủ Kho"),
                ["ware04"] = ("123456", "Warehouse", "Lý Nhập Hàng"),
                ["ware05"] = ("123456", "Warehouse", "Trương Vận Chuyển")
            };

        public AuthController(IConfiguration configuration, SupermarketDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        // Endpoint Đăng nhập: POST /api/auth/login (Tra cứu trực tiếp bảng dbo.Users trên SQL Server)
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var username = request.Username.Trim();

            var dbUser = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);

            if (dbUser != null)
            {
                if (!dbUser.IsActive)
                {
                    return Unauthorized(new { success = false, message = "Tài khoản đã bị khóa!" });
                }

                if (dbUser.PasswordHash == request.Password)
                {
                    var token = GenerateJwtToken(dbUser.Username, dbUser.Role);
                    return Ok(new { success = true, token, role = dbUser.Role, username = dbUser.Username, fullName = dbUser.FullName });
                }

                return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
            }

            if (_fallbackUsers.TryGetValue(username, out var account) && account.Password == request.Password)
            {
                var token = GenerateJwtToken(username, account.Role);
                return Ok(new { success = true, token, role = account.Role, username, fullName = account.FullName });
            }

            return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
        }

        // Hàm phụ trợ: Sinh chuỗi JWT Token có chữ ký bảo mật HS256
        private string GenerateJwtToken(string username, string role)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:Secret"]
                ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, role)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    public class LoginRequestDto
    {
        [Required(ErrorMessage = "Tài khoản không được để trống!")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        public string Password { get; set; } = string.Empty;
    }
}
