namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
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
            panelSidebar = new Panel();
            panelMenu = new FlowLayoutPanel();
            panelLogo = new Panel();
            lblLogo = new Label();
            panelUserFooter = new Panel();
            btnLogout = new Button();
            btnPOS = new Button();
            btnOrders = new Button();
            btnCategory = new Button();
            btnProduct = new Button();
            btnCustomer = new Button();
            btnReports = new Button();
            btnUserManage = new Button();
            panelTopHeader = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            panelMainContent = new Panel();
            panelSidebar.SuspendLayout();
            panelLogo.SuspendLayout();
            panelMenu.SuspendLayout();
            panelUserFooter.SuspendLayout();
            panelTopHeader.SuspendLayout();
            SuspendLayout();

            // panelLogo
            panelLogo.BackColor = Color.FromArgb(18, 23, 38);
            panelLogo.Controls.Add(lblLogo);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(230, 60);

            // lblLogo
            lblLogo.Dock = DockStyle.Fill;
            lblLogo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Name = "lblLogo";
            lblLogo.Text = "🛒 Circle K Express";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // Sidebar Menu Buttons helper layout
            ConfigureSidebarButton(btnPOS, "btnPOS", "   🛒 Bán hàng (POS)");
            btnPOS.Click += btnPOS_Click;

            ConfigureSidebarButton(btnOrders, "btnOrders", "   🧾 Quản lý Đơn hàng");
            btnOrders.Click += btnOrders_Click;

            ConfigureSidebarButton(btnCategory, "btnCategory", "   📁 Quản lý Danh mục");
            btnCategory.Click += btnCategory_Click;

            ConfigureSidebarButton(btnProduct, "btnProduct", "   📦 Quản lý Sản phẩm");
            btnProduct.Click += btnProduct_Click;

            ConfigureSidebarButton(btnCustomer, "btnCustomer", "   👥 Quản lý Khách hàng");
            btnCustomer.Click += btnCustomer_Click;

            ConfigureSidebarButton(btnReports, "btnReports", "   📊 Báo cáo Doanh thu");
            btnReports.Click += btnReports_Click;

            ConfigureSidebarButton(btnUserManage, "btnUserManage", "   🛡 Quản trị Tài khoản");
            btnUserManage.Click += btnUserManage_Click;

            // panelMenu (tự xếp gọn không bị khoảng trống khi ẩn nút theo phân quyền)
            panelMenu.BackColor = Color.FromArgb(24, 30, 48);
            panelMenu.Controls.Add(btnPOS);
            panelMenu.Controls.Add(btnOrders);
            panelMenu.Controls.Add(btnCategory);
            panelMenu.Controls.Add(btnProduct);
            panelMenu.Controls.Add(btnCustomer);
            panelMenu.Controls.Add(btnReports);
            panelMenu.Controls.Add(btnUserManage);
            panelMenu.Dock = DockStyle.Fill;
            panelMenu.FlowDirection = FlowDirection.TopDown;
            panelMenu.Name = "panelMenu";
            panelMenu.Padding = new Padding(0, 12, 0, 0);
            panelMenu.WrapContents = false;

            // panelUserFooter
            panelUserFooter.BackColor = Color.FromArgb(18, 23, 38);
            panelUserFooter.Controls.Add(btnLogout);
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Padding = new Padding(12, 10, 12, 10);
            panelUserFooter.Size = new Size(230, 60);

            // btnLogout
            btnLogout.BackColor = Color.FromArgb(192, 57, 43);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Name = "btnLogout";
            btnLogout.Text = "🚪 Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // panelSidebar
            panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            panelSidebar.Controls.Add(panelMenu);
            panelSidebar.Controls.Add(panelUserFooter);
            panelSidebar.Controls.Add(panelLogo);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(230, 720);

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";

            // lblUserInfo
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.AutoSize = false;
            lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblUserInfo.ForeColor = Color.FromArgb(60, 72, 88);
            lblUserInfo.Location = new Point(620, 18);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(410, 26);
            lblUserInfo.Text = "Xin chào: ...";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;

            // panelTopHeader
            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Name = "panelTopHeader";
            panelTopHeader.Size = new Size(1050, 60);

            // panelMainContent
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Padding = new Padding(10);

            // FormMainShell
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            MinimumSize = new Size(1100, 640);
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Circle K Express - Hệ thống Quản lý Bán lẻ & Kiểm soát Hàng tồn kho tự động";
            Load += FormMainShell_Load;

            panelSidebar.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            panelMenu.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            panelTopHeader.PerformLayout();
            ResumeLayout(false);
        }

        private static void ConfigureSidebarButton(Button btn, string name, string text)
        {
            btn.BackColor = Color.FromArgb(24, 30, 48);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 52, 86);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            btn.ForeColor = Color.White;
            btn.Margin = new Padding(0, 2, 0, 2);
            btn.Name = name;
            btn.Size = new Size(230, 46);
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseVisualStyleBackColor = false;
        }

        private Panel panelSidebar = null!;
        private Panel panelLogo = null!;
        private Label lblLogo = null!;
        private FlowLayoutPanel panelMenu = null!;
        private Panel panelUserFooter = null!;
        private Button btnPOS = null!;
        private Button btnOrders = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnCustomer = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
        private Button btnLogout = null!;
        private Panel panelTopHeader = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;
        private Panel panelMainContent = null!;
    }
}
