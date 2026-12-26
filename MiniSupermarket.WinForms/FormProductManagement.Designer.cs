namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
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
            panelFilter = new Panel();
            txtSearchBarcode = new TextBox();
            cboFilterCategory = new ComboBox();
            btnSearch = new Button();
            btnLowStock = new Button();
            lblLowStockStatus = new Label();
            splitBody = new SplitContainer();
            dgvProducts = new DataGridView();
            panelDetails = new Panel();
            lblDetailHeader = new Label();
            lblId = new Label();
            txtId = new TextBox();
            lblBarcode = new Label();
            txtBarcode = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblCostPrice = new Label();
            nudCostPrice = new NumericUpDown();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            lblMinStock = new Label();
            nudMinStock = new NumericUpDown();
            lblUnit = new Label();
            txtUnit = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();

            panelFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitBody).BeginInit();
            splitBody.Panel1.SuspendLayout();
            splitBody.Panel2.SuspendLayout();
            splitBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCostPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMinStock).BeginInit();
            SuspendLayout();

            // panelFilter (Thanh lọc trên cùng)
            panelFilter.BackColor = Color.White;
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Height = 68;
            panelFilter.Padding = new Padding(10);

            txtSearchBarcode.Location = new Point(12, 12);
            txtSearchBarcode.Name = "txtSearchBarcode";
            txtSearchBarcode.PlaceholderText = "Tìm theo Mã vạch hoặc Tên sản phẩm...";
            txtSearchBarcode.Size = new Size(250, 23);

            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Location = new Point(272, 12);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(220, 23);

            btnSearch.BackColor = Color.FromArgb(41, 100, 180);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(502, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 27);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            btnLowStock.BackColor = Color.FromArgb(230, 126, 34);
            btnLowStock.FlatAppearance.BorderSize = 0;
            btnLowStock.FlatStyle = FlatStyle.Flat;
            btnLowStock.ForeColor = Color.White;
            btnLowStock.Location = new Point(608, 10);
            btnLowStock.Name = "btnLowStock";
            btnLowStock.Size = new Size(165, 27);
            btnLowStock.Text = "⚠ Lọc hàng sắp hết";
            btnLowStock.UseVisualStyleBackColor = false;
            btnLowStock.Click += btnLowStock_Click;

            lblLowStockStatus.AutoSize = true;
            lblLowStockStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLowStockStatus.Location = new Point(12, 43);
            lblLowStockStatus.Name = "lblLowStockStatus";
            lblLowStockStatus.Text = "Tổng SP: 0";

            panelFilter.Controls.Add(lblLowStockStatus);
            panelFilter.Controls.Add(btnLowStock);
            panelFilter.Controls.Add(btnSearch);
            panelFilter.Controls.Add(cboFilterCategory);
            panelFilter.Controls.Add(txtSearchBarcode);

            // splitBody (Trái 68% Bảng | Phải 32% Chi tiết)
            splitBody.Dock = DockStyle.Fill;
            splitBody.Name = "splitBody";
            splitBody.Size = new Size(1020, 552);
            splitBody.SplitterDistance = 685;
            splitBody.SplitterWidth = 6;

            // dgvProducts
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.CellClick += dgvProducts_CellClick;
            dgvProducts.RowPrePaint += dgvProducts_RowPrePaint;
            splitBody.Panel1.Controls.Add(dgvProducts);

            // panelDetails
            panelDetails.AutoScroll = true;
            panelDetails.BackColor = Color.White;
            panelDetails.Dock = DockStyle.Fill;
            panelDetails.Padding = new Padding(12);

            lblDetailHeader.AutoSize = true;
            lblDetailHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailHeader.Location = new Point(12, 12);
            lblDetailHeader.Text = "CHI TIẾT SẢN PHẨM & TỒN KHO";

            lblId.AutoSize = true;
            lblId.Location = new Point(12, 46);
            lblId.Text = "Mã SP:";
            txtId.Location = new Point(115, 43);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(195, 23);

            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(12, 80);
            lblBarcode.Text = "Mã vạch:";
            txtBarcode.Location = new Point(115, 77);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(195, 23);

            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(12, 114);
            lblProductName.Text = "Tên SP:";
            txtProductName.Location = new Point(115, 111);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(195, 23);

            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(12, 148);
            lblCategory.Text = "Nhóm hàng:";
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(115, 145);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(195, 23);

            lblCostPrice.AutoSize = true;
            lblCostPrice.Location = new Point(12, 182);
            lblCostPrice.Text = "Giá nhập:";
            nudCostPrice.Location = new Point(115, 179);
            nudCostPrice.Maximum = 100000000;
            nudCostPrice.Name = "nudCostPrice";
            nudCostPrice.Size = new Size(195, 23);
            nudCostPrice.ThousandsSeparator = true;

            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(12, 216);
            lblPrice.Text = "Giá bán lẻ:";
            nudPrice.Location = new Point(115, 213);
            nudPrice.Maximum = 100000000;
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(195, 23);
            nudPrice.ThousandsSeparator = true;

            lblStock.AutoSize = true;
            lblStock.Location = new Point(12, 250);
            lblStock.Text = "Tồn kho:";
            nudStock.Location = new Point(115, 247);
            nudStock.Maximum = 1000000;
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(195, 23);

            lblMinStock.AutoSize = true;
            lblMinStock.Location = new Point(12, 284);
            lblMinStock.Text = "Ngưỡng báo:";
            nudMinStock.Location = new Point(115, 281);
            nudMinStock.Maximum = 100000;
            nudMinStock.Name = "nudMinStock";
            nudMinStock.Size = new Size(195, 23);
            nudMinStock.Value = 20;

            lblUnit.AutoSize = true;
            lblUnit.Location = new Point(12, 318);
            lblUnit.Text = "Đơn vị tính:";
            txtUnit.Location = new Point(115, 315);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(195, 23);
            txtUnit.Text = "Cái";

            btnLoad.Location = new Point(12, 362);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(142, 34);
            btnLoad.Text = "Tải lại";
            btnLoad.Click += btnLoad_Click;

            btnAdd.BackColor = Color.FromArgb(39, 174, 96);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(168, 362);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(142, 34);
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.BackColor = Color.FromArgb(41, 100, 180);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(12, 408);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(142, 34);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(168, 408);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(142, 34);
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            panelDetails.Controls.Add(btnDelete);
            panelDetails.Controls.Add(btnUpdate);
            panelDetails.Controls.Add(btnAdd);
            panelDetails.Controls.Add(btnLoad);
            panelDetails.Controls.Add(txtUnit);
            panelDetails.Controls.Add(lblUnit);
            panelDetails.Controls.Add(nudMinStock);
            panelDetails.Controls.Add(lblMinStock);
            panelDetails.Controls.Add(nudStock);
            panelDetails.Controls.Add(lblStock);
            panelDetails.Controls.Add(nudPrice);
            panelDetails.Controls.Add(lblPrice);
            panelDetails.Controls.Add(nudCostPrice);
            panelDetails.Controls.Add(lblCostPrice);
            panelDetails.Controls.Add(cboCategory);
            panelDetails.Controls.Add(lblCategory);
            panelDetails.Controls.Add(txtProductName);
            panelDetails.Controls.Add(lblProductName);
            panelDetails.Controls.Add(txtBarcode);
            panelDetails.Controls.Add(lblBarcode);
            panelDetails.Controls.Add(txtId);
            panelDetails.Controls.Add(lblId);
            panelDetails.Controls.Add(lblDetailHeader);
            splitBody.Panel2.Controls.Add(panelDetails);

            // FormProductManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1020, 620);
            Controls.Add(splitBody);
            Controls.Add(panelFilter);
            Name = "FormProductManagement";
            Text = "Quản lý Sản phẩm & Kiểm soát Tồn kho - Circle K Express";
            Load += FormProductManagement_Load;

            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            splitBody.Panel1.ResumeLayout(false);
            splitBody.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitBody).EndInit();
            splitBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            panelDetails.ResumeLayout(false);
            panelDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCostPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMinStock).EndInit();
            ResumeLayout(false);
        }

        private Panel panelFilter = null!;
        private TextBox txtSearchBarcode = null!;
        private ComboBox cboFilterCategory = null!;
        private Button btnSearch = null!;
        private Button btnLowStock = null!;
        private Label lblLowStockStatus = null!;
        private SplitContainer splitBody = null!;
        private DataGridView dgvProducts = null!;
        private Panel panelDetails = null!;
        private Label lblDetailHeader = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblBarcode = null!;
        private TextBox txtBarcode = null!;
        private Label lblProductName = null!;
        private TextBox txtProductName = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;
        private Label lblCostPrice = null!;
        private NumericUpDown nudCostPrice = null!;
        private Label lblPrice = null!;
        private NumericUpDown nudPrice = null!;
        private Label lblStock = null!;
        private NumericUpDown nudStock = null!;
        private Label lblMinStock = null!;
        private NumericUpDown nudMinStock = null!;
        private Label lblUnit = null!;
        private TextBox txtUnit = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
    }
}
