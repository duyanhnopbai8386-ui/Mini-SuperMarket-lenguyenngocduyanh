using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderManagement : Form
    {
        private int _selectedOrderId = 0;

        public FormOrderManagement()
        {
            InitializeComponent();
        }

        private async void FormOrderManagement_Load(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin" && SessionManager.CurrentRole != "Cashier")
            {
                MessageBox.Show("Chỉ Admin hoặc Thu ngân mới được xem Quản lý Đơn hàng!", "Từ chối truy cập (403)",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            // Chỉ Admin được phép Hủy đơn & Hoàn trả tồn kho
            if (SessionManager.CurrentRole != "Admin")
            {
                btnCancelOrder.Enabled = false;
                btnCancelOrder.Text = "🗑 Hủy đơn (Chỉ Admin)";
            }

            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync(string? keyword = null)
        {
            try
            {
                string endpoint = string.IsNullOrWhiteSpace(keyword)
                    ? "orders"
                    : $"orders/search?keyword={Uri.EscapeDataString(keyword.Trim())}";

                var orders = await ApiClientService.Client.GetFromJsonAsync<List<OrderListRowDto>>(endpoint) ?? new();
                dgvOrders.DataSource = orders;
                lblOrdersCount.Text = $"Tổng số đơn hàng: {orders.Count}";

                if (orders.Count > 0)
                {
                    await LoadOrderDetailsAsync(orders[0].OrderId, orders[0].OrderCode);
                }
                else
                {
                    dgvOrderDetails.DataSource = null;
                    lblDetailTitle.Text = "Chi tiết đơn hàng (chưa chọn)";
                    _selectedOrderId = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadOrderDetailsAsync(int orderId, string orderCode)
        {
            _selectedOrderId = orderId;
            lblDetailTitle.Text = $"Chi tiết mặt hàng của đơn #{orderId} ({orderCode}):";
            try
            {
                var response = await ApiClientService.Client.GetAsync($"orders/{orderId}");
                if (!response.IsSuccessStatusCode) return;

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var details = JsonSerializer.Deserialize<List<OrderDetailRowDto>>(
                    doc.RootElement.GetProperty("orderDetails").GetRawText(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

                dgvOrderDetails.DataSource = details;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void dgvOrders_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvOrders.Rows[e.RowIndex];
            if (int.TryParse(row.Cells["OrderId"].Value?.ToString(), out int orderId))
            {
                string orderCode = row.Cells["OrderCode"].Value?.ToString() ?? string.Empty;
                await LoadOrderDetailsAsync(orderId, orderCode);
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            await LoadOrdersAsync(txtKeyword.Text);
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            await LoadOrdersAsync();
        }

        private async void btnCancelOrder_Click(object? sender, EventArgs e)
        {
            if (_selectedOrderId <= 0)
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng cần hủy!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Xác nhận HỦY đơn hàng #{_selectedOrderId}?\nHệ thống sẽ tự động hoàn trả tồn kho & trừ điểm thưởng trong 1 SqlTransaction (ACID).",
                "Xác nhận hủy đơn hàng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                var res = await ApiClientService.Client.DeleteAsync($"checkout/cancel/{_selectedOrderId}");
                var body = await res.Content.ReadAsStringAsync();
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Đã hủy đơn hàng #{_selectedOrderId} và hoàn trả tồn kho thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadOrdersAsync(txtKeyword.Text);
                }
                else
                {
                    MessageBox.Show($"Hủy đơn thất bại ({(int)res.StatusCode}):\n{body}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class OrderListRowDto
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

    public class OrderDetailRowDto
    {
        public int OrderDetailId { get; set; }
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
