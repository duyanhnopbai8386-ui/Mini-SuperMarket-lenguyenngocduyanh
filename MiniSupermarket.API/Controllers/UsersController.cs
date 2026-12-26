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
    [Authorize(Roles = "Admin")] // CHỈ ADMIN được quản trị tài khoản nhân viên
    public class UsersController : ControllerBase
    {
        private static readonly HashSet<string> AllowedRoles = new(StringComparer.OrdinalIgnoreCase)
        {
            "Admin", "Cashier", "Warehouse"
        };

        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. GET /api/users - Danh sách nhân viên (không lộ PasswordHash)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new
                {
                    Id = u.UserId,
                    u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        // 2. POST /api/users - Tạo mới tài khoản nhân viên
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var username = request.Username.Trim();
            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });
            }

            if (!AllowedRoles.Contains(request.Role.Trim()))
            {
                return BadRequest(new { message = "Vai trò chỉ chấp nhận: Admin, Cashier hoặc Warehouse!" });
            }

            var normalizedRole = AllowedRoles.First(r => r.Equals(request.Role.Trim(), StringComparison.OrdinalIgnoreCase));

            var newUser = new User
            {
                Username = username,
                PasswordHash = request.Password.Trim(),
                FullName = string.IsNullOrWhiteSpace(request.FullName) ? username : request.FullName.Trim(),
                Role = normalizedRole,
                IsActive = true
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Created(string.Empty, new
            {
                Id = newUser.UserId,
                newUser.UserId,
                newUser.Username,
                newUser.FullName,
                newUser.Role,
                newUser.IsActive
            });
        }

        // 3. PUT /api/users/{id}/reset-password - Đặt lại mật khẩu về mặc định (123456)
        [HttpPut("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto? body = null)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            user.PasswordHash = string.IsNullOrWhiteSpace(body?.NewPassword) ? "123456" : body.NewPassword.Trim();
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = $"Đã đặt lại mật khẩu cho '{user.Username}' thành công!" });
        }

        // 4. PUT /api/users/{id}/toggle-lock - Khóa / Mở khóa tài khoản nhân viên
        [HttpPut("{id:int}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            var currentUsername = User.Identity?.Name;
            if (!string.IsNullOrEmpty(currentUsername) &&
                user.Username.Equals(currentUsername, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập!" });
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                user.UserId,
                user.Username,
                user.IsActive,
                message = user.IsActive ? $"Đã mở khóa tài khoản '{user.Username}'!" : $"Đã khóa tài khoản '{user.Username}'!"
            });
        }
    }

    public class CreateUserRequestDto
    {
        [Required(ErrorMessage = "Tên đăng nhập không được để trống!")]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        [StringLength(100, MinimumLength = 4)]
        public string Password { get; set; } = string.Empty;

        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordDto
    {
        public string? NewPassword { get; set; }
    }
}
