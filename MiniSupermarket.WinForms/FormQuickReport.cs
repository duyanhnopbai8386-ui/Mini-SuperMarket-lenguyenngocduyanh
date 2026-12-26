using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            // Kiểm soát phân quyền lớp 2 ngay trên Form con: Chỉ Admin được xem doanh thu
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của cửa hàng!", "Từ chối (403)",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                btnRunReport.Enabled = false;
                this.Close();
                return;
            }

            // Mặc định bật "Toàn bộ thời gian" để hiển thị ngay doanh thu 15 hóa đơn Circle K Express
            chkAllDates.Checked = true;
            await LoadReportAsync();
        }

        private async void btnRunReport_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Chỉ tài khoản Admin mới được phép bấm nút Xem doanh thu!", "Từ chối",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            await LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            btnRunReport.Enabled = false;
            try
            {
                string endpoint = chkAllDates.Checked
                    ? "orders/quick-report?all=true"
                    : $"orders/quick-report?date={dtpReportDate.Value:yyyy-MM-dd}";

                var response = await ApiClientService.Client.GetAsync(endpoint);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Không thể tải báo cáo ({(int)response.StatusCode} {response.ReasonPhrase})!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                int totalOrders = root.GetProperty("totalOrders").GetInt32();
                decimal totalRevenue = root.GetProperty("totalRevenue").GetDecimal();
                string bestSeller = root.GetProperty("bestSellerName").GetString() ?? "Chưa có dữ liệu";
                int bestQty = root.GetProperty("bestSellerQuantity").GetInt32();

                lblTotalOrders.Text = $"{totalOrders} hóa đơn";
                lblTotalRevenue.Text = $"{totalRevenue:N0} đ";
                lblBestSeller.Text = bestQty > 0 ? $"{bestSeller} ({bestQty})" : bestSeller;

                var orders = JsonSerializer.Deserialize<List<ReportOrderRowDto>>(
                    root.GetProperty("orders").GetRawText(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

                dgvReportOrders.DataSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRunReport.Enabled = true;
            }
        }

        // Gọi ADO.NET Stored Procedure sp_GetRevenueByCashier (Buổi 5)
        private async void btnCashierSpReport_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin") return;
            try
            {
                var response = await ApiClientService.Client.GetAsync("reports/revenue-by-cashier");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var data = JsonSerializer.Deserialize<List<CashierRevenueRowDto>>(
                    doc.RootElement.GetProperty("data").GetRawText(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

                dgvReportOrders.DataSource = data;
                lblTotalRevenue.Text = $"{doc.RootElement.GetProperty("grandTotalRevenue").GetDecimal():N0} đ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gọi Stored Procedure doanh thu thu ngân: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Gọi ADO.NET Stored Procedure sp_GetTop5SellingProducts (Buổi 5)
        private async void btnTop5SpReport_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin") return;
            try
            {
                var response = await ApiClientService.Client.GetAsync("reports/top-5-selling-products");
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var data = JsonSerializer.Deserialize<List<TopSellingProductRowDto>>(
                    doc.RootElement.GetProperty("data").GetRawText(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

                dgvReportOrders.DataSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gọi Stored Procedure Top 5 bán chạy: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class CashierRevenueRowDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPointsAwarded { get; set; }
    }

    public class TopSellingProductRowDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class ReportOrderRowDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string CashierUsername { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }
}
