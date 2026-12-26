using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitFullDatabaseCircleKExpress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    MinStockLevel = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Thức ăn nhanh & Nấu tại chỗ", "Mì trộn Circle K, bánh mì que, bánh bao nóng, xúc xích nướng" },
                    { 2, "Mì ly & Thực phẩm ăn liền", "Mì ly ăn liền, mì trộn gói, miến ly, cháo tươi tiện lợi" },
                    { 3, "Đồ uống pha chế & Froster", "Froster đá xay, trà đào cam sả, trà sữa trân châu pha tại quầy" },
                    { 4, "Nước giải khát & Trà đóng chai", "Nước ngọt lon, nước khoáng thiên nhiên, nước tăng lực, trà đóng chai" },
                    { 5, "Cà phê & Đồ uống năng lượng", "Cà phê sữa đá Circle K Express, cà phê lon uống liền, espresso" },
                    { 6, "Bánh mì tươi & Sandwich", "Sandwich gà phô mai, bánh mì ngọt đóng gói, cơm nắm Onigiri" },
                    { 7, "Bánh kẹo & Snack ăn vặt", "Snack khoai tây, bánh quy, kẹo dẻo, kẹo cao su quầy thu ngân" },
                    { 8, "Kem & Thực phẩm mát lạnh", "Kem cây, kem ốc quế, tráng miệng lạnh bảo quản tủ đông" },
                    { 9, "Sữa & Sản phẩm từ sữa", "Sữa tươi tiệt trùng, sữa chua uống, phô mai, sữa hạt" },
                    { 10, "Xúc xích & Đồ hộp tiện lợi", "Xúc xích tiệt trùng, cá hộp, pate đóng hộp, chà bông ăn liền" },
                    { 11, "Chăm sóc cá nhân du lịch", "Bộ bàn chải kem đánh răng mini, dầu gội gói, sữa rửa mặt, khẩu trang" },
                    { 12, "Khăn giấy & Gia dụng tiện ích", "Khăn giấy ướt, khăn giấy rút, áo mưa tiện lợi, pin tiểu" },
                    { 13, "Phụ kiện điện thoại & Văn phòng phẩm", "Cáp sạc nhanh USB-C, củ sạc, bút bi, sổ tay mini" },
                    { 14, "Thực phẩm đông lạnh & Đồ nhắm", "Há cảo, dimsum đông lạnh, khô gà lá chanh, đậu phộng rang" },
                    { 15, "Vật tư đóng gói & Quầy POS", "Ly nhựa Froster, ống hút giấy, túi sinh học Circle K, giấy in bill K80" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "123 Lê Lợi, Quận 1, TP. HCM", "Nguyễn Văn An", "Vàng", "0901122334", 150 },
                    { 2, "45 Điện Biên Phủ, Bình Thạnh, TP. HCM", "Trần Thị Kim Loan", "Vàng", "0918234567", 350 },
                    { 3, "88 Nam Kỳ Khởi Nghĩa, Quận 3, TP. HCM", "Lê Minh Trí", "Chuẩn", "0977345678", 45 },
                    { 4, "102 Quang Trung, Gò Vấp, TP. HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "15 Phan Xích Long, Phú Nhuận, TP. HCM", "Võ Thành Nam", "Chuẩn", "0909567890", 80 },
                    { 6, "234 Hoàng Văn Thụ, Tân Bình, TP. HCM", "Đỗ Thị Mỹ Duyên", "Bạc", "0933678901", 210 },
                    { 7, "312 Ba Tháng Hai, Quận 10, TP. HCM", "Hoàng Quốc Bảo", "Chuẩn", "0944789012", 25 },
                    { 8, "56 Nguyễn Thị Thập, Quận 7, TP. HCM", "Bùi Lan Hương", "Vàng", "0966890123", 410 },
                    { 9, "79 Kinh Dương Vương, Bình Tân, TP. HCM", "Đặng Tuấn Kiệt", "Chuẩn", "0922901234", 95 },
                    { 10, "18 Hoàng Diệu, Quận 4, TP. HCM", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 },
                    { 11, "405 Lê Văn Khương, Quận 12, TP. HCM", "Trương Đình Trọng", "Chuẩn", "0982123456", 60 },
                    { 12, "123 Đỗ Xuân Hợp, TP. Thủ Đức, TP. HCM", "Lý Mỹ Lệ", "Bạc", "0904234567", 180 },
                    { 13, "67 Lũy Bán Bích, Tân Phú, TP. HCM", "Vũ Đức Thịnh", "Bạc", "0915345678", 290 },
                    { 14, "142 Phạm Thế Hiển, Quận 8, TP. HCM", "Phan Bích Thủy", "Vàng", "0936456789", 480 },
                    { 15, "89 An Dương Vương, Quận 5, TP. HCM", "Dương Gia Huy", "Chuẩn", "0977567890", 40 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Lê Nguyễn Ngọc Duy Anh (Quản trị)", true, "123456", "Admin", "admin" },
                    { 2, "Trần Minh Quân (Cửa hàng trưởng CK)", true, "123456", "Admin", "manager01" },
                    { 3, "Nguyễn Ngọc Hân (Thu ngân Ca Sáng)", true, "123456", "Cashier", "cashier01" },
                    { 4, "Phạm Gia Khánh (Thu ngân Ca Sáng)", true, "123456", "Cashier", "cashier02" },
                    { 5, "Hoàng Thị Thanh Trúc (Thu ngân Ca Chiều)", true, "123456", "Cashier", "cashier03" },
                    { 6, "Vũ Quốc Huy (Thu ngân Ca Chiều)", true, "123456", "Cashier", "cashier04" },
                    { 7, "Đỗ Mỹ Linh (Thu ngân Ca Tối)", true, "123456", "Cashier", "cashier05" },
                    { 8, "Ngô Bảo Long (Thu ngân Ca Tối)", true, "123456", "Cashier", "cashier06" },
                    { 9, "Bùi Thảo Vy (Thu ngân Ca Đêm 24/7)", true, "123456", "Cashier", "cashier07" },
                    { 10, "Mai Hoàng Phúc (Thu ngân Ca Đêm 24/7)", true, "123456", "Cashier", "cashier08" },
                    { 11, "Dương Nhật Hạ (Thu ngân Part-time)", true, "123456", "Cashier", "cashier09" },
                    { 12, "Đặng Thanh Tùng (Thủ kho Nhập hàng)", true, "123456", "Warehouse", "kho01" },
                    { 13, "Trương Hữu Nghĩa (Thủ kho Kiểm kê)", true, "123456", "Warehouse", "kho02" },
                    { 14, "Lý Minh Khoa (Kiểm soát Tồn kho)", true, "123456", "Warehouse", "kho03" },
                    { 15, "Hồ Minh Tâm (Nhân viên đã nghỉ)", false, "lock@123", "Cashier", "staff_lock" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 12, 1, 7, 30, 0, 0, DateTimeKind.Unspecified), 1, 47000m, "CK20261201-001", 4, 2 },
                    { 2, "cashier01", new DateTime(2026, 12, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 68000m, "CK20261201-002", 6, 3 },
                    { 3, "cashier02", new DateTime(2026, 12, 1, 12, 5, 0, 0, DateTimeKind.Unspecified), 3, 60000m, "CK20261201-003", 6, 5 },
                    { 4, "cashier02", new DateTime(2026, 12, 2, 8, 45, 0, 0, DateTimeKind.Unspecified), 4, 100000m, "CK20261202-001", 10, 4 },
                    { 5, "cashier03", new DateTime(2026, 12, 2, 14, 20, 0, 0, DateTimeKind.Unspecified), 5, 50000m, "CK20261202-002", 5, 2 },
                    { 6, "cashier03", new DateTime(2026, 12, 3, 15, 10, 0, 0, DateTimeKind.Unspecified), 6, 52000m, "CK20261203-001", 5, 4 },
                    { 7, "cashier04", new DateTime(2026, 12, 3, 17, 40, 0, 0, DateTimeKind.Unspecified), 7, 28000m, "CK20261203-002", 2, 4 },
                    { 8, "cashier04", new DateTime(2026, 12, 4, 19, 5, 0, 0, DateTimeKind.Unspecified), 8, 111000m, "CK20261204-001", 11, 3 },
                    { 9, "cashier05", new DateTime(2026, 12, 4, 21, 30, 0, 0, DateTimeKind.Unspecified), 9, 57000m, "CK20261204-002", 5, 3 },
                    { 10, "cashier05", new DateTime(2026, 12, 5, 22, 50, 0, 0, DateTimeKind.Unspecified), 10, 44000m, "CK20261205-001", 4, 2 },
                    { 11, "cashier06", new DateTime(2026, 12, 5, 23, 15, 0, 0, DateTimeKind.Unspecified), 11, 54000m, "CK20261205-002", 5, 6 },
                    { 12, "cashier07", new DateTime(2026, 12, 6, 1, 20, 0, 0, DateTimeKind.Unspecified), 12, 52000m, "CK20261206-001", 5, 2 },
                    { 13, "cashier08", new DateTime(2026, 12, 6, 3, 10, 0, 0, DateTimeKind.Unspecified), 13, 32000m, "CK20261206-002", 3, 1 },
                    { 14, "cashier08", new DateTime(2026, 12, 7, 11, 10, 0, 0, DateTimeKind.Unspecified), 14, 72000m, "CK20261207-001", 7, 3 },
                    { 15, "cashier09", new DateTime(2026, 12, 8, 18, 45, 0, 0, DateTimeKind.Unspecified), 15, 48000m, "CK20261208-001", 4, 4 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "MinStockLevel", "Price", "ProductName", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 1, "893600100001", 1, 16000m, 20, 29000m, "Mì Trộn Xúc Xích Trứng Ốp La Circle K", 45, "Phần" },
                    { 2, "893600100002", 1, 8000m, 25, 15000m, "Bánh Mì Que Pate Hải Phòng Circle K", 18, "Ổ" },
                    { 3, "893600100003", 1, 12500m, 20, 22000m, "Bánh Bao Nhân Thịt Trứng Cút Nóng", 60, "Cái" },
                    { 4, "893600100004", 2, 8200m, 30, 12000m, "Mì Ly Modern Lẩu Thái Tôm 65g", 180, "Ly" },
                    { 5, "893600100005", 2, 6000m, 40, 9000m, "Mì Trộn Indomie Mi Goreng Gói 85g", 210, "Gói" },
                    { 6, "893600100006", 3, 7500m, 25, 18000m, "Froster Coca-Cola Đá Xay Ly Lớn", 95, "Ly" },
                    { 7, "893600100007", 3, 11000m, 20, 25000m, "Trà Đào Cam Sả Circle K Ly 500ml", 12, "Ly" },
                    { 8, "893600100008", 4, 7800m, 50, 11000m, "Nước Ngọt Coca-Cola Lon 320ml", 300, "Lon" },
                    { 9, "893600100009", 4, 4200m, 50, 7000m, "Nước Khoáng Thiên Nhiên Lavie Chai 500ml", 250, "Chai" },
                    { 10, "893600100010", 4, 8500m, 30, 12000m, "Trà Xanh Không Độ Chai 455ml", 160, "Chai" },
                    { 11, "893600100011", 5, 9000m, 25, 20000m, "Cà Phê Sữa Đá Circle K Express Ly", 80, "Ly" },
                    { 12, "893600100012", 5, 11500m, 30, 16000m, "Cà Phê Lon Highlands Sữa Đá 235ml", 140, "Lon" },
                    { 13, "893600100013", 6, 17500m, 20, 28000m, "Bánh Mì Sandwich Gà Xé Phô Mai", 15, "Gói" },
                    { 14, "893600100014", 7, 9800m, 30, 14000m, "Snack Khoai Tây O'Star Tảo Biển 56g", 130, "Gói" },
                    { 15, "893600100015", 8, 13000m, 20, 19000m, "Kem Ốc Quế Cornetto Sôcôla 66g", 75, "Cây" },
                    { 16, "893600100016", 9, 28500m, 25, 36000m, "Sữa Tươi Vinamilk Ít Đường Hộp 1L", 90, "Hộp" },
                    { 17, "893600100017", 10, 19000m, 25, 26000m, "Xúc Xích Tiệt Trùng Vissan Heo 5 Cây", 110, "Gói" },
                    { 18, "893600100018", 11, 22000m, 15, 32000m, "Bộ Bàn Chải & Kem Đánh Răng P/S Mini", 55, "Bộ" },
                    { 19, "893600100019", 12, 16500m, 20, 24000m, "Khăn Giấy Ướt Bobby Không Mùi 30 Tờ", 10, "Gói" },
                    { 20, "893600100020", 13, 45000m, 10, 79000m, "Cáp Sạc Nhanh USB-C Express 1m", 35, "Sợi" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 29000m, 1, 1, 1, 29000m },
                    { 2, 18000m, 1, 6, 1, 18000m },
                    { 3, 40000m, 2, 11, 2, 20000m },
                    { 4, 28000m, 2, 13, 1, 28000m },
                    { 5, 60000m, 3, 4, 5, 12000m },
                    { 6, 72000m, 4, 16, 2, 36000m },
                    { 7, 28000m, 4, 14, 2, 14000m },
                    { 8, 50000m, 5, 7, 2, 25000m },
                    { 9, 30000m, 6, 2, 2, 15000m },
                    { 10, 22000m, 6, 8, 2, 11000m },
                    { 11, 28000m, 7, 9, 4, 7000m },
                    { 12, 79000m, 8, 20, 1, 79000m },
                    { 13, 32000m, 8, 12, 2, 16000m },
                    { 14, 57000m, 9, 15, 3, 19000m },
                    { 15, 44000m, 10, 3, 2, 22000m },
                    { 16, 54000m, 11, 5, 6, 9000m },
                    { 17, 52000m, 12, 17, 2, 26000m },
                    { 18, 32000m, 13, 18, 1, 32000m },
                    { 19, 72000m, 14, 19, 3, 24000m },
                    { 20, 48000m, 15, 10, 4, 12000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
