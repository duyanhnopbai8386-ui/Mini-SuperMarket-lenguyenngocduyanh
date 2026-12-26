/*
 * Họ tên sinh viên: Lê Nguyễn Ngọc Duy Anh
 * Mã sinh viên: 2124110340
 * Mô tả: DTO hứng dữ liệu kết quả thống kê từ Stored Procedure (Buổi 5 - ADO.NET)
 */
namespace MiniSupermarket.API.Models
{
    public class CashierRevenueDto
    {
        // Tên đăng nhập của thu ngân chịu trách nhiệm ca bán
        public string CashierUsername { get; set; } = string.Empty;

        // Tổng số lượng hóa đơn thu ngân đã xử lý thành công
        public int TotalOrders { get; set; }

        // Tổng doanh thu thu về cho cửa hàng Circle K Express (VNĐ)
        public decimal TotalRevenue { get; set; }

        // Tổng điểm thưởng đã tích lũy cho khách hàng
        public int TotalPointsAwarded { get; set; }
    }

    public class TopSellingProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
