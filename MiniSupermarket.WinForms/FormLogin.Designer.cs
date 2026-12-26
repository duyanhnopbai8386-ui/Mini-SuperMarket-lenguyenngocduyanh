namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null!;
        private Label lblTitle = null!;
        private Label lblUser = null!;
        private Label lblPass = null!;
        private Label lblHint = null!;
        private TextBox txtUser = null!;
        private TextBox txtPass = null!;
        private Button btnLogin = null!;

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
            lblTitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            lblHint = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();

            lblTitle.AutoSize = false;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(25, 118, 210);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 35);
            lblTitle.Text = "ĐĂNG NHẬP CIRCLE K EXPRESS";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F);
            lblUser.Location = new Point(35, 75);
            lblUser.Name = "lblUser";
            lblUser.Text = "Tài khoản:";

            txtUser.Font = new Font("Segoe UI", 10F);
            txtUser.Location = new Point(35, 100);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(310, 25);

            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI", 10F);
            lblPass.Location = new Point(35, 138);
            lblPass.Name = "lblPass";
            lblPass.Text = "Mật khẩu:";

            txtPass.Font = new Font("Segoe UI", 10F);
            txtPass.Location = new Point(35, 163);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(310, 25);
            txtPass.UseSystemPasswordChar = true;

            btnLogin.BackColor = Color.FromArgb(25, 118, 210);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(35, 208);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(310, 38);
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;

            lblHint.AutoSize = false;
            lblHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblHint.ForeColor = Color.DimGray;
            lblHint.Location = new Point(20, 254);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(344, 48);
            lblHint.Text = "Tài khoản mẫu (mật khẩu 123456):\r\nadmin01 (Admin) | cashier01 (Cashier) | ware01 (Warehouse)";
            lblHint.TextAlign = ContentAlignment.MiddleCenter;

            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 311);
            Controls.Add(lblHint);
            Controls.Add(btnLogin);
            Controls.Add(txtPass);
            Controls.Add(lblPass);
            Controls.Add(txtUser);
            Controls.Add(lblUser);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Circle K Express - Đăng nhập JWT";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
