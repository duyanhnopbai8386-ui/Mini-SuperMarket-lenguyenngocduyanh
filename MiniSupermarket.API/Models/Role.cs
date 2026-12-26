using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Vai trò nhân sự trong siêu thị mini
    public class Role
    {
        // Mã định danh vai trò (Khóa chính)
        public int Id { get; set; }

        // Tên vai trò (Admin, Cashier, Warehouse...)
        [Required(ErrorMessage = "Tên vai trò không được để trống!")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Tên vai trò phải từ 2 đến 50 ký tự!")]
        public string RoleName { get; set; } = string.Empty;

        // Mô tả quyền hạn của vai trò
        [StringLength(250, ErrorMessage = "Mô tả vai trò không được vượt quá 250 ký tự!")]
        public string? Description { get; set; }
    }
}
