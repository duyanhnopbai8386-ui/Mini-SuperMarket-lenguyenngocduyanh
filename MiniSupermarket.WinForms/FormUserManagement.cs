using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        private int _selectedUserId = 0;

        public FormUserManagement()
        {
            InitializeComponent();
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;
        }

        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Chỉ Quản trị viên (Admin) mới được phép quản trị tài khoản!", "Từ chối truy cập (403)",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users") ?? new();
                dgvUsers.DataSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvUsers.Rows[e.RowIndex];
            int.TryParse(row.Cells["Id"].Value?.ToString(), out _selectedUserId);
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? string.Empty;
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
            var role = row.Cells["Role"].Value?.ToString() ?? "Cashier";
            if (cboRole.Items.Contains(role))
            {
                cboRole.SelectedItem = role;
            }
        }

        private async void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };

            var res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
                txtUsername.Clear();
                txtPassword.Clear();
                txtFullName.Clear();
                _selectedUserId = 0;
            }
            else
            {
                var err = await res.Content.ReadAsStringAsync();
                MessageBox.Show($"Tạo tài khoản thất bại ({(int)res.StatusCode}):\n{err}", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản trên bảng trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Đặt lại mật khẩu của '{txtUsername.Text}' về mặc định (123456)?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = await ApiClientService.Client.PutAsJsonAsync($"users/{_selectedUserId}/reset-password", new { NewPassword = "123456" });
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã đặt lại mật khẩu thành 123456!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Đặt lại mật khẩu thất bại ({(int)res.StatusCode})!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản trên bảng trước!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = await ApiClientService.Client.PutAsync($"users/{_selectedUserId}/toggle-lock", null);
            var body = await res.Content.ReadAsStringAsync();
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Đã cập nhật trạng thái Khóa / Mở khóa tài khoản!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
            }
            else
            {
                MessageBox.Show($"Thao tác thất bại ({(int)res.StatusCode}):\n{body}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            await LoadUsersAsync();
        }
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
