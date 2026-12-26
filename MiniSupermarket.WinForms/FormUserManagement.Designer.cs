namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelInput = new Panel();
            lblHeader = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            btnAddUser = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();
            btnRefresh = new Button();
            dgvUsers = new DataGridView();

            panelInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // panelInput
            panelInput.BackColor = Color.White;
            panelInput.Dock = DockStyle.Top;
            panelInput.Height = 152;
            panelInput.Padding = new Padding(14);

            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblHeader.Location = new Point(14, 12);
            lblHeader.Text = "QUẢN TRỊ TÀI KHOẢN NHÂN VIÊN (CHỈ ADMIN)";

            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(14, 50);
            lblUsername.Text = "Tên đăng nhập:";
            txtUsername.Location = new Point(118, 47);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(190, 23);

            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(328, 50);
            lblFullName.Text = "Họ và tên:";
            txtFullName.Location = new Point(405, 47);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(220, 23);

            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(14, 86);
            lblPassword.Text = "Mật khẩu:";
            txtPassword.Location = new Point(118, 83);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(190, 23);
            txtPassword.UseSystemPasswordChar = true;

            lblRole.AutoSize = true;
            lblRole.Location = new Point(328, 86);
            lblRole.Text = "Vai trò:";
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(405, 83);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(220, 23);

            btnAddUser.BackColor = Color.FromArgb(39, 174, 96);
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(650, 44);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(165, 32);
            btnAddUser.Text = "+ Tạo tài khoản";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;

            btnResetPassword.BackColor = Color.FromArgb(41, 100, 180);
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(828, 44);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(165, 32);
            btnResetPassword.Text = "🔑 Reset MK (123456)";
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.Click += btnResetPassword_Click;

            btnToggleLock.BackColor = Color.FromArgb(230, 126, 34);
            btnToggleLock.FlatAppearance.BorderSize = 0;
            btnToggleLock.FlatStyle = FlatStyle.Flat;
            btnToggleLock.ForeColor = Color.White;
            btnToggleLock.Location = new Point(650, 86);
            btnToggleLock.Name = "btnToggleLock";
            btnToggleLock.Size = new Size(165, 32);
            btnToggleLock.Text = "🔒 Khóa / Mở khóa";
            btnToggleLock.UseVisualStyleBackColor = false;
            btnToggleLock.Click += btnToggleLock_Click;

            btnRefresh.Location = new Point(828, 86);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(165, 32);
            btnRefresh.Text = "🔄 Tải lại danh sách";
            btnRefresh.Click += btnRefresh_Click;

            panelInput.Controls.Add(btnRefresh);
            panelInput.Controls.Add(btnToggleLock);
            panelInput.Controls.Add(btnResetPassword);
            panelInput.Controls.Add(btnAddUser);
            panelInput.Controls.Add(cboRole);
            panelInput.Controls.Add(lblRole);
            panelInput.Controls.Add(txtPassword);
            panelInput.Controls.Add(lblPassword);
            panelInput.Controls.Add(txtFullName);
            panelInput.Controls.Add(lblFullName);
            panelInput.Controls.Add(txtUsername);
            panelInput.Controls.Add(lblUsername);
            panelInput.Controls.Add(lblHeader);

            // dgvUsers
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.CellClick += dgvUsers_CellClick;

            // FormUserManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1020, 620);
            Controls.Add(dgvUsers);
            Controls.Add(panelInput);
            Name = "FormUserManagement";
            Text = "Quản trị Tài khoản - Circle K Express";
            Load += FormUserManagement_Load;

            panelInput.ResumeLayout(false);
            panelInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        private Panel panelInput = null!;
        private Label lblHeader = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblRole = null!;
        private ComboBox cboRole = null!;
        private Button btnAddUser = null!;
        private Button btnResetPassword = null!;
        private Button btnToggleLock = null!;
        private Button btnRefresh = null!;
        private DataGridView dgvUsers = null!;
    }
}
