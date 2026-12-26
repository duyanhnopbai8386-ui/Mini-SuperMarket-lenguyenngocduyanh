namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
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
            lblPickDate = new Label();
            dtpReportDate = new DateTimePicker();
            chkAllDates = new CheckBox();
            btnRunReport = new Button();
            btnCashierSpReport = new Button();
            btnTop5SpReport = new Button();
            panelCards = new TableLayoutPanel();
            cardOrders = new Panel();
            lblOrdersCaption = new Label();
            lblTotalOrders = new Label();
            cardRevenue = new Panel();
            lblRevenueCaption = new Label();
            lblTotalRevenue = new Label();
            cardBestSeller = new Panel();
            lblBestCaption = new Label();
            lblBestSeller = new Label();
            dgvReportOrders = new DataGridView();

            panelTop.SuspendLayout();
            panelCards.SuspendLayout();
            cardOrders.SuspendLayout();
            cardRevenue.SuspendLayout();
            cardBestSeller.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportOrders).BeginInit();
            SuspendLayout();

            // panelTop
            panelTop.BackColor = Color.White;
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 62;
            panelTop.Padding = new Padding(14);

            lblPickDate.AutoSize = true;
            lblPickDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPickDate.Location = new Point(14, 20);
            lblPickDate.Text = "Ngày báo cáo:";

            dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Location = new Point(125, 18);
            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Size = new Size(140, 23);

            chkAllDates.AutoSize = true;
            chkAllDates.Font = new Font("Segoe UI", 9.5F);
            chkAllDates.Location = new Point(282, 20);
            chkAllDates.Name = "chkAllDates";
            chkAllDates.Text = "Xem toàn bộ các ngày";

            btnRunReport.BackColor = Color.FromArgb(41, 100, 180);
            btnRunReport.Cursor = Cursors.Hand;
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.Location = new Point(455, 13);
            btnRunReport.Name = "btnRunReport";
            btnRunReport.Size = new Size(165, 34);
            btnRunReport.Text = "📊 Xem hóa đơn";
            btnRunReport.UseVisualStyleBackColor = false;
            btnRunReport.Click += btnRunReport_Click;

            btnCashierSpReport.BackColor = Color.FromArgb(22, 160, 133);
            btnCashierSpReport.Cursor = Cursors.Hand;
            btnCashierSpReport.FlatAppearance.BorderSize = 0;
            btnCashierSpReport.FlatStyle = FlatStyle.Flat;
            btnCashierSpReport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCashierSpReport.ForeColor = Color.White;
            btnCashierSpReport.Location = new Point(630, 13);
            btnCashierSpReport.Name = "btnCashierSpReport";
            btnCashierSpReport.Size = new Size(185, 34);
            btnCashierSpReport.Text = "👤 Theo Thu ngân (SP)";
            btnCashierSpReport.UseVisualStyleBackColor = false;
            btnCashierSpReport.Click += btnCashierSpReport_Click;

            btnTop5SpReport.BackColor = Color.FromArgb(211, 84, 0);
            btnTop5SpReport.Cursor = Cursors.Hand;
            btnTop5SpReport.FlatAppearance.BorderSize = 0;
            btnTop5SpReport.FlatStyle = FlatStyle.Flat;
            btnTop5SpReport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTop5SpReport.ForeColor = Color.White;
            btnTop5SpReport.Location = new Point(825, 13);
            btnTop5SpReport.Name = "btnTop5SpReport";
            btnTop5SpReport.Size = new Size(175, 34);
            btnTop5SpReport.Text = "🔥 Top 5 Bán chạy (SP)";
            btnTop5SpReport.UseVisualStyleBackColor = false;
            btnTop5SpReport.Click += btnTop5SpReport_Click;

            panelTop.Controls.Add(btnTop5SpReport);
            panelTop.Controls.Add(btnCashierSpReport);
            panelTop.Controls.Add(btnRunReport);
            panelTop.Controls.Add(chkAllDates);
            panelTop.Controls.Add(dtpReportDate);
            panelTop.Controls.Add(lblPickDate);

            // 3 thẻ KPI tóm tắt (panelCards)
            panelCards.ColumnCount = 3;
            panelCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            panelCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            panelCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            panelCards.Dock = DockStyle.Top;
            panelCards.Height = 128;
            panelCards.Padding = new Padding(0, 12, 0, 12);
            panelCards.RowCount = 1;
            panelCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Thẻ 1: Tổng số hóa đơn
            cardOrders.BackColor = Color.FromArgb(41, 128, 185);
            cardOrders.Dock = DockStyle.Fill;
            cardOrders.Margin = new Padding(0, 0, 10, 0);
            cardOrders.Padding = new Padding(16);
            lblOrdersCaption.AutoSize = true;
            lblOrdersCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOrdersCaption.ForeColor = Color.WhiteSmoke;
            lblOrdersCaption.Location = new Point(16, 14);
            lblOrdersCaption.Text = "TỔNG SỐ HÓA ĐƠN";
            lblTotalOrders.AutoSize = false;
            lblTotalOrders.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalOrders.ForeColor = Color.White;
            lblTotalOrders.Location = new Point(16, 44);
            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Size = new Size(260, 44);
            lblTotalOrders.Text = "0 hóa đơn";
            cardOrders.Controls.Add(lblTotalOrders);
            cardOrders.Controls.Add(lblOrdersCaption);

            // Thẻ 2: Tổng doanh thu
            cardRevenue.BackColor = Color.FromArgb(39, 174, 96);
            cardRevenue.Dock = DockStyle.Fill;
            cardRevenue.Margin = new Padding(5, 0, 5, 0);
            cardRevenue.Padding = new Padding(16);
            lblRevenueCaption.AutoSize = true;
            lblRevenueCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRevenueCaption.ForeColor = Color.WhiteSmoke;
            lblRevenueCaption.Location = new Point(16, 14);
            lblRevenueCaption.Text = "TỔNG DOANH THU";
            lblTotalRevenue.AutoSize = false;
            lblTotalRevenue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.White;
            lblTotalRevenue.Location = new Point(16, 44);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(310, 44);
            lblTotalRevenue.Text = "0 đ";
            cardRevenue.Controls.Add(lblTotalRevenue);
            cardRevenue.Controls.Add(lblRevenueCaption);

            // Thẻ 3: Mặt hàng bán chạy nhất
            cardBestSeller.BackColor = Color.FromArgb(230, 126, 34);
            cardBestSeller.Dock = DockStyle.Fill;
            cardBestSeller.Margin = new Padding(10, 0, 0, 0);
            cardBestSeller.Padding = new Padding(16);
            lblBestCaption.AutoSize = true;
            lblBestCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBestCaption.ForeColor = Color.WhiteSmoke;
            lblBestCaption.Location = new Point(16, 14);
            lblBestCaption.Text = "MẶT HÀNG BÁN CHẠY NHẤT";
            lblBestSeller.AutoSize = false;
            lblBestSeller.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBestSeller.ForeColor = Color.White;
            lblBestSeller.Location = new Point(16, 42);
            lblBestSeller.Name = "lblBestSeller";
            lblBestSeller.Size = new Size(310, 52);
            lblBestSeller.Text = "Chưa có dữ liệu";
            cardBestSeller.Controls.Add(lblBestSeller);
            cardBestSeller.Controls.Add(lblBestCaption);

            panelCards.Controls.Add(cardOrders, 0, 0);
            panelCards.Controls.Add(cardRevenue, 1, 0);
            panelCards.Controls.Add(cardBestSeller, 2, 0);

            // dgvReportOrders
            dgvReportOrders.AllowUserToAddRows = false;
            dgvReportOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportOrders.BackgroundColor = Color.White;
            dgvReportOrders.Dock = DockStyle.Fill;
            dgvReportOrders.Name = "dgvReportOrders";
            dgvReportOrders.ReadOnly = true;
            dgvReportOrders.RowHeadersVisible = false;
            dgvReportOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // FormQuickReport
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1020, 620);
            Controls.Add(dgvReportOrders);
            Controls.Add(panelCards);
            Controls.Add(panelTop);
            Name = "FormQuickReport";
            Text = "Báo cáo Doanh thu Nhanh - Circle K Express";
            Load += FormQuickReport_Load;

            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelCards.ResumeLayout(false);
            cardOrders.ResumeLayout(false);
            cardOrders.PerformLayout();
            cardRevenue.ResumeLayout(false);
            cardRevenue.PerformLayout();
            cardBestSeller.ResumeLayout(false);
            cardBestSeller.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportOrders).EndInit();
            ResumeLayout(false);
        }

        private Panel panelTop = null!;
        private Label lblPickDate = null!;
        private DateTimePicker dtpReportDate = null!;
        private CheckBox chkAllDates = null!;
        private Button btnRunReport = null!;
        private Button btnCashierSpReport = null!;
        private Button btnTop5SpReport = null!;
        private TableLayoutPanel panelCards = null!;
        private Panel cardOrders = null!;
        private Label lblOrdersCaption = null!;
        private Label lblTotalOrders = null!;
        private Panel cardRevenue = null!;
        private Label lblRevenueCaption = null!;
        private Label lblTotalRevenue = null!;
        private Panel cardBestSeller = null!;
        private Label lblBestCaption = null!;
        private Label lblBestSeller = null!;
        private DataGridView dgvReportOrders = null!;
    }
}
