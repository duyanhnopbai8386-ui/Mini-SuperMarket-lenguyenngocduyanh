namespace MiniSupermarket.WinForms
{
    partial class FormPOS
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
            splitMain = new SplitContainer();
            panelBarcodeBar = new Panel();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            btnAddByBarcode = new Button();
            lblHintBarcode = new Label();
            dgvCart = new DataGridView();
            panelCheckout = new Panel();
            lblCheckoutHeader = new Label();
            lblPhone = new Label();
            txtCustomerPhone = new TextBox();
            btnFindCustomer = new Button();
            lblCustomerName = new Label();
            lblTotalCaption = new Label();
            lblTotalAmount = new Label();
            lblCashCaption = new Label();
            txtCashReceived = new TextBox();
            lblChangeCaption = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();

            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            panelBarcodeBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            panelCheckout.SuspendLayout();
            SuspendLayout();

            // splitMain (Trái 65% Giỏ hàng | Phải 35% Thanh toán)
            splitMain.Dock = DockStyle.Fill;
            splitMain.Name = "splitMain";
            splitMain.Size = new Size(1020, 620);
            splitMain.SplitterDistance = 655;
            splitMain.SplitterWidth = 8;

            // panelBarcodeBar
            panelBarcodeBar.BackColor = Color.White;
            panelBarcodeBar.Controls.Add(lblHintBarcode);
            panelBarcodeBar.Controls.Add(btnAddByBarcode);
            panelBarcodeBar.Controls.Add(txtBarcode);
            panelBarcodeBar.Controls.Add(lblBarcode);
            panelBarcodeBar.Dock = DockStyle.Top;
            panelBarcodeBar.Height = 82;
            panelBarcodeBar.Padding = new Padding(12);

            lblBarcode.AutoSize = true;
            lblBarcode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBarcode.Location = new Point(12, 12);
            lblBarcode.Text = "Quét / Nhập mã vạch (Enter):";

            txtBarcode.Font = new Font("Segoe UI", 11F);
            txtBarcode.Location = new Point(12, 38);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "VD: 893600100001 (Mì Trộn Circle K)...";
            txtBarcode.Size = new Size(460, 27);
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            btnAddByBarcode.BackColor = Color.FromArgb(41, 100, 180);
            btnAddByBarcode.FlatAppearance.BorderSize = 0;
            btnAddByBarcode.FlatStyle = FlatStyle.Flat;
            btnAddByBarcode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddByBarcode.ForeColor = Color.White;
            btnAddByBarcode.Location = new Point(482, 37);
            btnAddByBarcode.Name = "btnAddByBarcode";
            btnAddByBarcode.Size = new Size(145, 29);
            btnAddByBarcode.Text = "+ Thêm vào giỏ";
            btnAddByBarcode.UseVisualStyleBackColor = false;
            btnAddByBarcode.Click += btnAddByBarcode_Click;

            lblHintBarcode.AutoSize = true;
            lblHintBarcode.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblHintBarcode.ForeColor = Color.DimGray;
            lblHintBarcode.Location = new Point(230, 14);
            lblHintBarcode.Text = "(Mã mẫu: 893600100001 → 893600100020)";

            // dgvCart
            dgvCart.AllowUserToAddRows = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            splitMain.Panel1.Controls.Add(dgvCart);
            splitMain.Panel1.Controls.Add(panelBarcodeBar);

            // panelCheckout (Khu vực phải 35%)
            panelCheckout.BackColor = Color.White;
            panelCheckout.Dock = DockStyle.Fill;
            panelCheckout.Padding = new Padding(16);

            lblCheckoutHeader.AutoSize = true;
            lblCheckoutHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblCheckoutHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblCheckoutHeader.Location = new Point(16, 16);
            lblCheckoutHeader.Text = "THÔNG TIN THANH TOÁN";

            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhone.Location = new Point(16, 58);
            lblPhone.Text = "SĐT Khách hàng thành viên (CK Club):";

            txtCustomerPhone.Font = new Font("Segoe UI", 10F);
            txtCustomerPhone.Location = new Point(16, 82);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.PlaceholderText = "VD: 0901122334";
            txtCustomerPhone.Size = new Size(215, 25);

            btnFindCustomer.Location = new Point(238, 81);
            btnFindCustomer.Name = "btnFindCustomer";
            btnFindCustomer.Size = new Size(92, 27);
            btnFindCustomer.Text = "Tra cứu";
            btnFindCustomer.Click += btnFindCustomer_Click;

            lblCustomerName.AutoSize = false;
            lblCustomerName.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblCustomerName.ForeColor = Color.DimGray;
            lblCustomerName.Location = new Point(16, 114);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(315, 36);
            lblCustomerName.Text = "Khách vãng lai";

            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTotalCaption.Location = new Point(16, 170);
            lblTotalCaption.Text = "TỔNG TIỀN THANH TOÁN:";

            lblTotalAmount.AutoSize = false;
            lblTotalAmount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(211, 47, 47);
            lblTotalAmount.Location = new Point(16, 198);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(315, 45);
            lblTotalAmount.Text = "0 đ";

            lblCashCaption.AutoSize = true;
            lblCashCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCashCaption.Location = new Point(16, 260);
            lblCashCaption.Text = "Tiền khách đưa (VNĐ):";

            txtCashReceived.Font = new Font("Segoe UI", 12F);
            txtCashReceived.Location = new Point(16, 286);
            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.Size = new Size(315, 29);
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            lblChangeCaption.AutoSize = true;
            lblChangeCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChangeCaption.Location = new Point(16, 330);
            lblChangeCaption.Text = "Tiền thừa trả khách:";

            lblChange.AutoSize = false;
            lblChange.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblChange.ForeColor = Color.FromArgb(22, 160, 133);
            lblChange.Location = new Point(16, 355);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(315, 34);
            lblChange.Text = "0 đ";

            btnCheckout.BackColor = Color.FromArgb(39, 174, 96);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(16, 415);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(315, 52);
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.BackColor = Color.FromArgb(231, 76, 60);
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Location = new Point(16, 480);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(315, 42);
            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;

            panelCheckout.Controls.Add(btnClearCart);
            panelCheckout.Controls.Add(btnCheckout);
            panelCheckout.Controls.Add(lblChange);
            panelCheckout.Controls.Add(lblChangeCaption);
            panelCheckout.Controls.Add(txtCashReceived);
            panelCheckout.Controls.Add(lblCashCaption);
            panelCheckout.Controls.Add(lblTotalAmount);
            panelCheckout.Controls.Add(lblTotalCaption);
            panelCheckout.Controls.Add(lblCustomerName);
            panelCheckout.Controls.Add(btnFindCustomer);
            panelCheckout.Controls.Add(txtCustomerPhone);
            panelCheckout.Controls.Add(lblPhone);
            panelCheckout.Controls.Add(lblCheckoutHeader);

            splitMain.Panel2.Controls.Add(panelCheckout);

            // FormPOS
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1020, 620);
            Controls.Add(splitMain);
            Name = "FormPOS";
            Text = "Bán hàng Quầy POS - Circle K Express";
            Load += FormPOS_Load;
            KeyDown += FormPOS_KeyDown;

            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            panelBarcodeBar.ResumeLayout(false);
            panelBarcodeBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            panelCheckout.ResumeLayout(false);
            panelCheckout.PerformLayout();
            ResumeLayout(false);
        }

        private SplitContainer splitMain = null!;
        private Panel panelBarcodeBar = null!;
        private Label lblBarcode = null!;
        private TextBox txtBarcode = null!;
        private Button btnAddByBarcode = null!;
        private Label lblHintBarcode = null!;
        private DataGridView dgvCart = null!;
        private Panel panelCheckout = null!;
        private Label lblCheckoutHeader = null!;
        private Label lblPhone = null!;
        private TextBox txtCustomerPhone = null!;
        private Button btnFindCustomer = null!;
        private Label lblCustomerName = null!;
        private Label lblTotalCaption = null!;
        private Label lblTotalAmount = null!;
        private Label lblCashCaption = null!;
        private TextBox txtCashReceived = null!;
        private Label lblChangeCaption = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
        private Button btnClearCart = null!;
    }
}
