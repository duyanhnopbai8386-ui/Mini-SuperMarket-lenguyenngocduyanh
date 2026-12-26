using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    /// <summary>
    /// Thực thể phân loại nhóm ngành hàng tại Cửa hàng Tiện lợi Circle K Express
    /// Ánh xạ bảng [Categories] trong SQL Server
    /// </summary>
    [Table("Categories")]
    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên nhóm hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên nhóm hàng phải từ 2 đến 100 ký tự!")]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Mô tả nhóm hàng không được vượt quá 255 ký tự!")]
        public string? Description { get; set; }

        // Quan hệ 1 - N: Một nhóm hàng chứa nhiều sản phẩm
        [JsonIgnore]
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
