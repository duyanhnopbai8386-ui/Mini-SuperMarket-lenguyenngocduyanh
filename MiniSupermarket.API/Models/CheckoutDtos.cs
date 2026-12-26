/*
 * Họ tên sinh viên: Lê Nguyễn Ngọc Duy Anh
 * Mã sinh viên: 2124110340
 * Mô tả: Các lớp DTO phục vụ nghiệp vụ thanh toán giỏ hàng POS bọc SqlTransaction (Buổi 5)
 */
namespace MiniSupermarket.API.Models
{
    // DTO biểu diễn từng dòng sản phẩm trong giỏ hàng POS
    public class CartItemCheckoutDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    // DTO nhận yêu cầu thanh toán tổng thể từ máy POS (POST /api/checkout)
    public class CheckoutRequestDto
    {
        // Tài khoản thu ngân đang đứng ca trực
        public string CashierUsername { get; set; } = string.Empty;

        // Mã định danh khách hàng (nếu là khách vãng lai, truyền CustomerId = 15)
        public int CustomerId { get; set; }

        // Danh sách các món hàng cần thanh toán
        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}
