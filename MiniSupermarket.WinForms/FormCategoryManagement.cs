using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        public FormCategoryManagement()
        {
            InitializeComponent();
        }

        // Cấu hình HttpClient có gắn kèm Token bảo mật theo chuẩn Bearer Authentication
        private HttpClient GetAuthenticatedClient() => ApiClientService.CreateAuthenticatedClient();

        // Sự kiện Form vừa mở: Phân quyền giao diện 3 vai trò (Admin / Cashier / Warehouse) & tải danh sách
        private async void FormCategoryManagement_Load(object? sender, EventArgs e)
        {
            // Khi được nhúng động vào FormMainShell, ẩn các nút điều hướng/đăng xuất trùng với Sidebar
            if (!this.TopLevel)
            {
                btnLogout.Visible = false;
                btnOpenRoles.Visible = false;
                btnOpenCustomers.Visible = false;
            }

            // Phân quyền giao diện theo Role
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
                btnOpenRoles.Enabled = false;
                btnOpenRoles.Text = "Vai trò (Admin)";
            }

            if (SessionManager.CurrentRole == "Warehouse")
            {
                // Thủ kho chỉ được Xem & Tìm kiếm danh mục, không được Thêm/Sửa/Xóa hoặc mở Khách hàng
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnOpenCustomers.Enabled = false;
                btnOpenCustomers.Text = "KH (Admin/Cashier)";
            }

            this.Text = $"Quản lý Nhóm hàng - Tài khoản: {SessionManager.CurrentUsername} ({SessionManager.CurrentRole})";
            await LoadDataAsync();
        }

        private void HandleSessionExpired()
        {
            MessageBox.Show("Phiên đăng nhập đã hết hạn hoặc chưa hợp lệ. Vui lòng đăng nhập lại!", "Hết phiên",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            SessionManager.Clear();
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        // Gọi GET /api/categories và đổ dữ liệu lên DataGridView
        private async Task LoadDataAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.GetAsync("categories");
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    HandleSessionExpired();
                    return;
                }
                response.EnsureSuccessStatusCode();
                var categories = await response.Content.ReadFromJsonAsync<List<CategoryDto>>();
                dgvCategories.DataSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Tải lại dữ liệu
        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Khi click vào một dòng trên bảng: đưa dữ liệu lên các TextBox
        private void dgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                txtId.Text = row.Cells["CategoryId"].Value?.ToString() ?? string.Empty;
                txtCategoryName.Text = row.Cells["CategoryName"].Value?.ToString() ?? string.Empty;
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? string.Empty;
            }
        }

        // Nút THÊM MỚI (POST /api/categories)
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newCat = new
            {
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("categories", newCat);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    var err = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Thêm mới thất bại ({(int)response.StatusCode}): {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút CẬP NHẬT (PUT /api/categories/{id})
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Tên nhóm hàng không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var updateCat = new
            {
                CategoryId = id,
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"categories/{id}", updateCat);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    var err = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Cập nhật thất bại ({(int)response.StatusCode}): {err}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút XÓA (DELETE /api/categories/{id})
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa nhóm hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"categories/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show($"Xóa thất bại ({(int)response.StatusCode} {response.ReasonPhrase})!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Nút TÌM KIẾM (GET /api/categories/search?keyword=...)
        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<CategoryDto>>($"categories/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCategories.DataSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mở form Quản lý Vai trò (Chỉ Admin)
        private void btnOpenRoles_Click(object? sender, EventArgs e)
        {
            var frm = new FormRoleManagement();
            frm.Show();
        }

        // Mở form Quản lý Khách hàng (Admin & Cashier)
        private void btnOpenCustomers_Click(object? sender, EventArgs e)
        {
            var frm = new FormCustomerManagement();
            frm.Show();
        }

        // Nút Đăng xuất: Xóa JWT Token & quay lại FormLogin
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            SessionManager.Clear();
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        // Xóa trắng ô nhập liệu
        private void ClearInputs()
        {
            txtId.Text = string.Empty;
            txtCategoryName.Text = string.Empty;
            txtDescription.Text = string.Empty;
        }
    }

    // DTO trung gian hứng dữ liệu JSON trả về từ Backend
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
