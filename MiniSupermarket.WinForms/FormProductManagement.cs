using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        public FormProductManagement()
        {
            InitializeComponent();
        }

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin" && SessionManager.CurrentRole != "Warehouse")
            {
                MessageBox.Show("Chỉ Admin hoặc Thủ kho mới được quản lý Sản phẩm & Tồn kho!", "Từ chối truy cập (403)",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            await LoadCategoriesToComboAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesToComboAsync()
        {
            try
            {
                var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? new();

                // ComboBox nhập liệu bên phải
                cboCategory.DataSource = categories.ToList();
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";

                // ComboBox lọc ở thanh trên (thêm mục "Tất cả nhóm hàng")
                var filterList = new List<CategoryDto> { new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" } };
                filterList.AddRange(categories);
                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync(string? keyword = null, int? categoryId = null)
        {
            try
            {
                var queryParts = new List<string>();
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    queryParts.Add($"keyword={Uri.EscapeDataString(keyword.Trim())}");
                }
                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    queryParts.Add($"categoryId={categoryId.Value}");
                }

                string url = queryParts.Count > 0 ? $"products?{string.Join("&", queryParts)}" : "products";
                var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>(url) ?? new();
                BindProductsGrid(products);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindProductsGrid(List<ProductDto> products)
        {
            dgvProducts.DataSource = products;

            int lowCount = products.Count(p => p.IsLowStock || p.StockQuantity <= p.MinStockLevel);
            lblLowStockStatus.Text = $"Tổng SP: {products.Count}  |  ⚠ Cảnh báo sắp hết hàng: {lowCount} SP";
            lblLowStockStatus.ForeColor = lowCount > 0 ? Color.FromArgb(192, 57, 43) : Color.FromArgb(39, 174, 96);
        }

        private void dgvProducts_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvProducts.Rows.Count) return;
            if (dgvProducts.Rows[e.RowIndex].DataBoundItem is ProductDto item && (item.IsLowStock || item.StockQuantity <= item.MinStockLevel))
            {
                dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                dgvProducts.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(160, 20, 20);
            }
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells["ProductId"].Value?.ToString() ?? string.Empty;
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? string.Empty;
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? string.Empty;

            if (decimal.TryParse(row.Cells["CostPrice"].Value?.ToString(), out decimal cost))
                nudCostPrice.Value = Math.Min(nudCostPrice.Maximum, Math.Max(0, cost));
            if (decimal.TryParse(row.Cells["Price"].Value?.ToString(), out decimal price))
                nudPrice.Value = Math.Min(nudPrice.Maximum, Math.Max(0, price));
            if (int.TryParse(row.Cells["StockQuantity"].Value?.ToString(), out int stock))
                nudStock.Value = Math.Min(nudStock.Maximum, Math.Max(0, stock));
            if (int.TryParse(row.Cells["MinStockLevel"].Value?.ToString(), out int minStock))
                nudMinStock.Value = Math.Min(nudMinStock.Maximum, Math.Max(0, minStock));

            txtUnit.Text = row.Cells["Unit"].Value?.ToString() ?? "Cái";
            if (int.TryParse(row.Cells["CategoryId"].Value?.ToString(), out int catId))
            {
                cboCategory.SelectedValue = catId;
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            int? selectedCatId = cboFilterCategory.SelectedValue is int id && id > 0 ? id : null;
            await LoadProductsAsync(txtSearchBarcode.Text, selectedCatId);
        }

        private async void btnLowStock_Click(object? sender, EventArgs e)
        {
            try
            {
                var lowItems = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products/low-stock") ?? new();
                BindProductsGrid(lowItems);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc hàng sắp hết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtSearchBarcode.Clear();
            if (cboFilterCategory.Items.Count > 0) cboFilterCategory.SelectedIndex = 0;
            await LoadProductsAsync();
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã vạch và Tên sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboCategory.SelectedValue is not int catId)
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newProd = new
            {
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                CostPrice = nudCostPrice.Value,
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                MinStockLevel = (int)nudMinStock.Value,
                Unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "Cái" : txtUnit.Text.Trim(),
                CategoryId = catId
            };

            var res = await ApiClientService.Client.PostAsJsonAsync("products", newProd);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
                ClearInputs();
            }
            else
            {
                var err = await res.Content.ReadAsStringAsync();
                MessageBox.Show($"Thêm mới thất bại ({(int)res.StatusCode}):\n{err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboCategory.SelectedValue is not int catId) return;

            var updateProd = new
            {
                ProductId = id,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                CostPrice = nudCostPrice.Value,
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                MinStockLevel = (int)nudMinStock.Value,
                Unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "Cái" : txtUnit.Text.Trim(),
                CategoryId = catId
            };

            var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", updateProd);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
            }
            else
            {
                var err = await res.Content.ReadAsStringAsync();
                MessageBox.Show($"Cập nhật thất bại ({(int)res.StatusCode}):\n{err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    var err = await res.Content.ReadAsStringAsync();
                    MessageBox.Show($"Không thể xóa ({(int)res.StatusCode}):\n{err}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            nudCostPrice.Value = 0;
            nudPrice.Value = 0;
            nudStock.Value = 0;
            nudMinStock.Value = 20;
            txtUnit.Text = "Cái";
        }
    }
}
