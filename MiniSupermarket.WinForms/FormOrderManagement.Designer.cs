namespace MiniSupermarket.WinForms
{
    partial class FormOrderManagement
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
            panelTop = new Panel();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            btnCancelOrder = new Button();
            lblOrdersCount = new Label();
            splitOrders = new SplitContainer();
            dgvOrders = new DataGridView();
            panelDetailHeader = new Panel();
            lblDetailTitle = new Label();
            dgvOrderDetails = new DataGridView();

            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitOrders).BeginInit();
            splitOrders.Panel1.SuspendLayout();
            splitOrders.Panel2.SuspendLayout();
            splitOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            panelDetailHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();

            // panelTop
            panelTop.BackColor = Color.White;
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 64;
            panelTop.Padding = new Padding(12);

            txtKeyword.Location = new Point(12, 16);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Tìm theo Mã đơn (CK2026...), Thu ngân hoặc Khách hàng...";
            txtKeyword.Size = new Size(340, 23);

            btnSearch.BackColor = Color.FromArgb(41, 100, 180);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(362, 14);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 28);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            btnLoad.Location = new Point(466, 14);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(95, 28);
            btnLoad.Text = "Tải lại";
            btnLoad.Click += btnLoad_Click;

            btnCancelOrder.BackColor = Color.FromArgb(192, 57, 43);
            btnCancelOrder.FlatAppearance.BorderSize = 0;
            btnCancelOrder.FlatStyle = FlatStyle.Flat;
            btnCancelOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelOrder.ForeColor = Color.White;
            btnCancelOrder.Location = new Point(575, 14);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(195, 28);
            btnCancelOrder.Text = "🗑 Hủy đơn & Hoàn kho";
            btnCancelOrder.UseVisualStyleBackColor = false;
            btnCancelOrder.Click += btnCancelOrder_Click;

            lblOrdersCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblOrdersCount.AutoSize = false;
            lblOrdersCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOrdersCount.ForeColor = Color.FromArgb(24, 30, 48);
            lblOrdersCount.Location = new Point(790, 18);
            lblOrdersCount.Name = "lblOrdersCount";
            lblOrdersCount.Size = new Size(215, 22);
            lblOrdersCount.Text = "Tổng số đơn hàng: 0";
            lblOrdersCount.TextAlign = ContentAlignment.MiddleRight;

            panelTop.Controls.Add(lblOrdersCount);
            panelTop.Controls.Add(btnCancelOrder);
            panelTop.Controls.Add(btnLoad);
            panelTop.Controls.Add(btnSearch);
            panelTop.Controls.Add(txtKeyword);

            // splitOrders (Trên: Danh sách đơn hàng | Dưới: Chi tiết mặt hàng)
            splitOrders.Dock = DockStyle.Fill;
            splitOrders.Orientation = Orientation.Horizontal;
            splitOrders.SplitterDistance = 320;
            splitOrders.SplitterWidth = 8;

            // dgvOrders
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.CellClick += dgvOrders_CellClick;
            splitOrders.Panel1.Controls.Add(dgvOrders);

            // panelDetailHeader
            panelDetailHeader.BackColor = Color.White;
            panelDetailHeader.Dock = DockStyle.Top;
            panelDetailHeader.Height = 36;
            lblDetailTitle.AutoSize = true;
            lblDetailTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.FromArgb(41, 100, 180);
            lblDetailTitle.Location = new Point(10, 8);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Text = "Chi tiết mặt hàng trong đơn:";
            panelDetailHeader.Controls.Add(lblDetailTitle);

            // dgvOrderDetails
            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.BackgroundColor = Color.White;
            dgvOrderDetails.Dock = DockStyle.Fill;
            dgvOrderDetails.MultiSelect = false;
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.RowHeadersVisible = false;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            splitOrders.Panel2.Controls.Add(dgvOrderDetails);
            splitOrders.Panel2.Controls.Add(panelDetailHeader);

            // FormOrderManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1020, 620);
            Controls.Add(splitOrders);
            Controls.Add(panelTop);
            Name = "FormOrderManagement";
            Text = "Quản lý Đơn hàng - Circle K Express";
            Load += FormOrderManagement_Load;

            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            splitOrders.Panel1.ResumeLayout(false);
            splitOrders.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitOrders).EndInit();
            splitOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            panelDetailHeader.ResumeLayout(false);
            panelDetailHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
        }

        private Panel panelTop = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private Button btnCancelOrder = null!;
        private Label lblOrdersCount = null!;
        private SplitContainer splitOrders = null!;
        private DataGridView dgvOrders = null!;
        private Panel panelDetailHeader = null!;
        private Label lblDetailTitle = null!;
        private DataGridView dgvOrderDetails = null!;
    }
}
