using System;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    /// <summary>
    /// Ngữ cảnh cơ sở dữ liệu SQL Server cho đề tài:
    /// "Phát triển Giải pháp Phần mềm Bán lẻ và Kiểm soát Hàng tồn kho tự động -- Cửa hàng Tiện lợi Circle K Express"
    /// Quản lý đầy đủ 6 thực thể 3NF và Data Seeding toàn diện (>= 15 dòng/bảng)
    /// </summary>
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options)
            : base(options)
        {
        }

        // 6 bảng dữ liệu cốt lõi theo chuẩn 3NF
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================================================================
            // A. CẤU HÌNH RÀNG BUỘC KHÓA NGOẠI & CHỈ MỤC DUY NHẤT (UNIQUE INDEX)
            // =========================================================================
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================================================================
            // B. DATA SEEDING 6 BẢNG CHO CỬA HÀNG TIỆN LỢI CIRCLE K EXPRESS (>= 15 DÒNG/BẢNG)
            // =========================================================================

            // 1. BẢNG USERS (15 nhân viên Circle K Express: Admin, Cashier 24/7, Warehouse)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "123456", FullName = "Lê Nguyễn Ngọc Duy Anh (Quản trị)", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "manager01", PasswordHash = "123456", FullName = "Trần Minh Quân (Cửa hàng trưởng CK)", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier01", PasswordHash = "123456", FullName = "Nguyễn Ngọc Hân (Thu ngân Ca Sáng)", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier02", PasswordHash = "123456", FullName = "Phạm Gia Khánh (Thu ngân Ca Sáng)", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier03", PasswordHash = "123456", FullName = "Hoàng Thị Thanh Trúc (Thu ngân Ca Chiều)", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier04", PasswordHash = "123456", FullName = "Vũ Quốc Huy (Thu ngân Ca Chiều)", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier05", PasswordHash = "123456", FullName = "Đỗ Mỹ Linh (Thu ngân Ca Tối)", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier06", PasswordHash = "123456", FullName = "Ngô Bảo Long (Thu ngân Ca Tối)", Role = "Cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier07", PasswordHash = "123456", FullName = "Bùi Thảo Vy (Thu ngân Ca Đêm 24/7)", Role = "Cashier", IsActive = true },
                new User { UserId = 10, Username = "cashier08", PasswordHash = "123456", FullName = "Mai Hoàng Phúc (Thu ngân Ca Đêm 24/7)", Role = "Cashier", IsActive = true },
                new User { UserId = 11, Username = "cashier09", PasswordHash = "123456", FullName = "Dương Nhật Hạ (Thu ngân Part-time)", Role = "Cashier", IsActive = true },
                new User { UserId = 12, Username = "kho01", PasswordHash = "123456", FullName = "Đặng Thanh Tùng (Thủ kho Nhập hàng)", Role = "Warehouse", IsActive = true },
                new User { UserId = 13, Username = "kho02", PasswordHash = "123456", FullName = "Trương Hữu Nghĩa (Thủ kho Kiểm kê)", Role = "Warehouse", IsActive = true },
                new User { UserId = 14, Username = "kho03", PasswordHash = "123456", FullName = "Lý Minh Khoa (Kiểm soát Tồn kho)", Role = "Warehouse", IsActive = true },
                new User { UserId = 15, Username = "staff_lock", PasswordHash = "lock@123", FullName = "Hồ Minh Tâm (Nhân viên đã nghỉ)", Role = "Cashier", IsActive = false }
            );

            // 2. BẢNG CATEGORIES (15 nhóm hàng đặc trưng Cửa hàng Tiện lợi Circle K Express)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Thức ăn nhanh & Nấu tại chỗ", Description = "Mì trộn Circle K, bánh mì que, bánh bao nóng, xúc xích nướng" },
                new Category { CategoryId = 2, CategoryName = "Mì ly & Thực phẩm ăn liền", Description = "Mì ly ăn liền, mì trộn gói, miến ly, cháo tươi tiện lợi" },
                new Category { CategoryId = 3, CategoryName = "Đồ uống pha chế & Froster", Description = "Froster đá xay, trà đào cam sả, trà sữa trân châu pha tại quầy" },
                new Category { CategoryId = 4, CategoryName = "Nước giải khát & Trà đóng chai", Description = "Nước ngọt lon, nước khoáng thiên nhiên, nước tăng lực, trà đóng chai" },
                new Category { CategoryId = 5, CategoryName = "Cà phê & Đồ uống năng lượng", Description = "Cà phê sữa đá Circle K Express, cà phê lon uống liền, espresso" },
                new Category { CategoryId = 6, CategoryName = "Bánh mì tươi & Sandwich", Description = "Sandwich gà phô mai, bánh mì ngọt đóng gói, cơm nắm Onigiri" },
                new Category { CategoryId = 7, CategoryName = "Bánh kẹo & Snack ăn vặt", Description = "Snack khoai tây, bánh quy, kẹo dẻo, kẹo cao su quầy thu ngân" },
                new Category { CategoryId = 8, CategoryName = "Kem & Thực phẩm mát lạnh", Description = "Kem cây, kem ốc quế, tráng miệng lạnh bảo quản tủ đông" },
                new Category { CategoryId = 9, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi tiệt trùng, sữa chua uống, phô mai, sữa hạt" },
                new Category { CategoryId = 10, CategoryName = "Xúc xích & Đồ hộp tiện lợi", Description = "Xúc xích tiệt trùng, cá hộp, pate đóng hộp, chà bông ăn liền" },
                new Category { CategoryId = 11, CategoryName = "Chăm sóc cá nhân du lịch", Description = "Bộ bàn chải kem đánh răng mini, dầu gội gói, sữa rửa mặt, khẩu trang" },
                new Category { CategoryId = 12, CategoryName = "Khăn giấy & Gia dụng tiện ích", Description = "Khăn giấy ướt, khăn giấy rút, áo mưa tiện lợi, pin tiểu" },
                new Category { CategoryId = 13, CategoryName = "Phụ kiện điện thoại & Văn phòng phẩm", Description = "Cáp sạc nhanh USB-C, củ sạc, bút bi, sổ tay mini" },
                new Category { CategoryId = 14, CategoryName = "Thực phẩm đông lạnh & Đồ nhắm", Description = "Há cảo, dimsum đông lạnh, khô gà lá chanh, đậu phộng rang" },
                new Category { CategoryId = 15, CategoryName = "Vật tư đóng gói & Quầy POS", Description = "Ly nhựa Froster, ống hút giấy, túi sinh học Circle K, giấy in bill K80" }
            );

            // 3. BẢNG PRODUCTS (20 mặt hàng Circle K Express, gồm 4 mặt hàng tồn kho thấp <= MinStockLevel để cảnh báo tự động)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "893600100001", ProductName = "Mì Trộn Xúc Xích Trứng Ốp La Circle K", CostPrice = 16000m, Price = 29000m, StockQuantity = 45, MinStockLevel = 20, Unit = "Phần", CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "893600100002", ProductName = "Bánh Mì Que Pate Hải Phòng Circle K", CostPrice = 8000m, Price = 15000m, StockQuantity = 18, MinStockLevel = 25, Unit = "Ổ", CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "893600100003", ProductName = "Bánh Bao Nhân Thịt Trứng Cút Nóng", CostPrice = 12500m, Price = 22000m, StockQuantity = 60, MinStockLevel = 20, Unit = "Cái", CategoryId = 1 },
                new Product { ProductId = 4, Barcode = "893600100004", ProductName = "Mì Ly Modern Lẩu Thái Tôm 65g", CostPrice = 8200m, Price = 12000m, StockQuantity = 180, MinStockLevel = 30, Unit = "Ly", CategoryId = 2 },
                new Product { ProductId = 5, Barcode = "893600100005", ProductName = "Mì Trộn Indomie Mi Goreng Gói 85g", CostPrice = 6000m, Price = 9000m, StockQuantity = 210, MinStockLevel = 40, Unit = "Gói", CategoryId = 2 },
                new Product { ProductId = 6, Barcode = "893600100006", ProductName = "Froster Coca-Cola Đá Xay Ly Lớn", CostPrice = 7500m, Price = 18000m, StockQuantity = 95, MinStockLevel = 25, Unit = "Ly", CategoryId = 3 },
                new Product { ProductId = 7, Barcode = "893600100007", ProductName = "Trà Đào Cam Sả Circle K Ly 500ml", CostPrice = 11000m, Price = 25000m, StockQuantity = 12, MinStockLevel = 20, Unit = "Ly", CategoryId = 3 },
                new Product { ProductId = 8, Barcode = "893600100008", ProductName = "Nước Ngọt Coca-Cola Lon 320ml", CostPrice = 7800m, Price = 11000m, StockQuantity = 300, MinStockLevel = 50, Unit = "Lon", CategoryId = 4 },
                new Product { ProductId = 9, Barcode = "893600100009", ProductName = "Nước Khoáng Thiên Nhiên Lavie Chai 500ml", CostPrice = 4200m, Price = 7000m, StockQuantity = 250, MinStockLevel = 50, Unit = "Chai", CategoryId = 4 },
                new Product { ProductId = 10, Barcode = "893600100010", ProductName = "Trà Xanh Không Độ Chai 455ml", CostPrice = 8500m, Price = 12000m, StockQuantity = 160, MinStockLevel = 30, Unit = "Chai", CategoryId = 4 },
                new Product { ProductId = 11, Barcode = "893600100011", ProductName = "Cà Phê Sữa Đá Circle K Express Ly", CostPrice = 9000m, Price = 20000m, StockQuantity = 80, MinStockLevel = 25, Unit = "Ly", CategoryId = 5 },
                new Product { ProductId = 12, Barcode = "893600100012", ProductName = "Cà Phê Lon Highlands Sữa Đá 235ml", CostPrice = 11500m, Price = 16000m, StockQuantity = 140, MinStockLevel = 30, Unit = "Lon", CategoryId = 5 },
                new Product { ProductId = 13, Barcode = "893600100013", ProductName = "Bánh Mì Sandwich Gà Xé Phô Mai", CostPrice = 17500m, Price = 28000m, StockQuantity = 15, MinStockLevel = 20, Unit = "Gói", CategoryId = 6 },
                new Product { ProductId = 14, Barcode = "893600100014", ProductName = "Snack Khoai Tây O'Star Tảo Biển 56g", CostPrice = 9800m, Price = 14000m, StockQuantity = 130, MinStockLevel = 30, Unit = "Gói", CategoryId = 7 },
                new Product { ProductId = 15, Barcode = "893600100015", ProductName = "Kem Ốc Quế Cornetto Sôcôla 66g", CostPrice = 13000m, Price = 19000m, StockQuantity = 75, MinStockLevel = 20, Unit = "Cây", CategoryId = 8 },
                new Product { ProductId = 16, Barcode = "893600100016", ProductName = "Sữa Tươi Vinamilk Ít Đường Hộp 1L", CostPrice = 28500m, Price = 36000m, StockQuantity = 90, MinStockLevel = 25, Unit = "Hộp", CategoryId = 9 },
                new Product { ProductId = 17, Barcode = "893600100017", ProductName = "Xúc Xích Tiệt Trùng Vissan Heo 5 Cây", CostPrice = 19000m, Price = 26000m, StockQuantity = 110, MinStockLevel = 25, Unit = "Gói", CategoryId = 10 },
                new Product { ProductId = 18, Barcode = "893600100018", ProductName = "Bộ Bàn Chải & Kem Đánh Răng P/S Mini", CostPrice = 22000m, Price = 32000m, StockQuantity = 55, MinStockLevel = 15, Unit = "Bộ", CategoryId = 11 },
                new Product { ProductId = 19, Barcode = "893600100019", ProductName = "Khăn Giấy Ướt Bobby Không Mùi 30 Tờ", CostPrice = 16500m, Price = 24000m, StockQuantity = 10, MinStockLevel = 20, Unit = "Gói", CategoryId = 12 },
                new Product { ProductId = 20, Barcode = "893600100020", ProductName = "Cáp Sạc Nhanh USB-C Express 1m", CostPrice = 45000m, Price = 79000m, StockQuantity = 35, MinStockLevel = 10, Unit = "Sợi", CategoryId = 13 }
            );

            // 4. BẢNG CUSTOMERS (15 khách hàng thành viên CK Club tại TP.HCM)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901122334", Address = "123 Lê Lợi, Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị Kim Loan", PhoneNumber = "0918234567", Address = "45 Điện Biên Phủ, Bình Thạnh, TP. HCM", RewardPoints = 350, MembershipRank = "Vàng" },
                new Customer { CustomerId = 3, CustomerName = "Lê Minh Trí", PhoneNumber = "0977345678", Address = "88 Nam Kỳ Khởi Nghĩa, Quận 3, TP. HCM", RewardPoints = 45, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Quang Trung, Gò Vấp, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "15 Phan Xích Long, Phú Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Tân Bình, TP. HCM", RewardPoints = 210, MembershipRank = "Bạc" },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Quận 10, TP. HCM", RewardPoints = 25, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Quận 7, TP. HCM", RewardPoints = 410, MembershipRank = "Vàng" },
                new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "79 Kinh Dương Vương, Bình Tân, TP. HCM", RewardPoints = 95, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Quận 4, TP. HCM", RewardPoints = 650, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "405 Lê Văn Khương, Quận 12, TP. HCM", RewardPoints = 60, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "123 Đỗ Xuân Hợp, TP. Thủ Đức, TP. HCM", RewardPoints = 180, MembershipRank = "Bạc" },
                new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "67 Lũy Bán Bích, Tân Phú, TP. HCM", RewardPoints = 290, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Quận 8, TP. HCM", RewardPoints = 480, MembershipRank = "Vàng" },
                new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "89 An Dương Vương, Quận 5, TP. HCM", RewardPoints = 40, MembershipRank = "Chuẩn" }
            );

            // 5. BẢNG ORDERS (15 hóa đơn bán lẻ POS Circle K Express, khớp 100% số liệu với OrderDetails)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "CK20261201-001", CreatedDate = new DateTime(2026, 12, 1, 7, 30, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 47000m, RewardPoints = 4 },
                new Order { OrderId = 2, OrderCode = "CK20261201-002", CreatedDate = new DateTime(2026, 12, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 68000m, RewardPoints = 6 },
                new Order { OrderId = 3, OrderCode = "CK20261201-003", CreatedDate = new DateTime(2026, 12, 1, 12, 05, 0), CustomerId = 3, CashierUsername = "cashier02", TotalItems = 5, FinalAmount = 60000m, RewardPoints = 6 },
                new Order { OrderId = 4, OrderCode = "CK20261202-001", CreatedDate = new DateTime(2026, 12, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", TotalItems = 4, FinalAmount = 100000m, RewardPoints = 10 },
                new Order { OrderId = 5, OrderCode = "CK20261202-002", CreatedDate = new DateTime(2026, 12, 2, 14, 20, 0), CustomerId = 5, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 50000m, RewardPoints = 5 },
                new Order { OrderId = 6, OrderCode = "CK20261203-001", CreatedDate = new DateTime(2026, 12, 3, 15, 10, 0), CustomerId = 6, CashierUsername = "cashier03", TotalItems = 4, FinalAmount = 52000m, RewardPoints = 5 },
                new Order { OrderId = 7, OrderCode = "CK20261203-002", CreatedDate = new DateTime(2026, 12, 3, 17, 40, 0), CustomerId = 7, CashierUsername = "cashier04", TotalItems = 4, FinalAmount = 28000m, RewardPoints = 2 },
                new Order { OrderId = 8, OrderCode = "CK20261204-001", CreatedDate = new DateTime(2026, 12, 4, 19, 05, 0), CustomerId = 8, CashierUsername = "cashier04", TotalItems = 3, FinalAmount = 111000m, RewardPoints = 11 },
                new Order { OrderId = 9, OrderCode = "CK20261204-002", CreatedDate = new DateTime(2026, 12, 4, 21, 30, 0), CustomerId = 9, CashierUsername = "cashier05", TotalItems = 3, FinalAmount = 57000m, RewardPoints = 5 },
                new Order { OrderId = 10, OrderCode = "CK20261205-001", CreatedDate = new DateTime(2026, 12, 5, 22, 50, 0), CustomerId = 10, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 44000m, RewardPoints = 4 },
                new Order { OrderId = 11, OrderCode = "CK20261205-002", CreatedDate = new DateTime(2026, 12, 5, 23, 15, 0), CustomerId = 11, CashierUsername = "cashier06", TotalItems = 6, FinalAmount = 54000m, RewardPoints = 5 },
                new Order { OrderId = 12, OrderCode = "CK20261206-001", CreatedDate = new DateTime(2026, 12, 6, 1, 20, 0), CustomerId = 12, CashierUsername = "cashier07", TotalItems = 2, FinalAmount = 52000m, RewardPoints = 5 },
                new Order { OrderId = 13, OrderCode = "CK20261206-002", CreatedDate = new DateTime(2026, 12, 6, 3, 10, 0), CustomerId = 13, CashierUsername = "cashier08", TotalItems = 1, FinalAmount = 32000m, RewardPoints = 3 },
                new Order { OrderId = 14, OrderCode = "CK20261207-001", CreatedDate = new DateTime(2026, 12, 7, 11, 10, 0), CustomerId = 14, CashierUsername = "cashier08", TotalItems = 3, FinalAmount = 72000m, RewardPoints = 7 },
                new Order { OrderId = 15, OrderCode = "CK20261208-001", CreatedDate = new DateTime(2026, 12, 8, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier09", TotalItems = 4, FinalAmount = 48000m, RewardPoints = 4 }
            );

            // 6. BẢNG ORDERDETAILS (20 dòng chi tiết khớp 100% với cả 15 hóa đơn)
            modelBuilder.Entity<OrderDetail>().HasData(
                // Đơn 1: 1 Mì trộn CK (29k) + 1 Froster Coca (18k) = 47k
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 29000m, LineTotal = 29000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 6, Quantity = 1, UnitPrice = 18000m, LineTotal = 18000m },
                // Đơn 2: 2 Cà phê sữa đá CK (40k) + 1 Sandwich gà phô mai (28k) = 68k
                new OrderDetail { OrderDetailId = 3, OrderId = 2, ProductId = 11, Quantity = 2, UnitPrice = 20000m, LineTotal = 40000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 13, Quantity = 1, UnitPrice = 28000m, LineTotal = 28000m },
                // Đơn 3: 5 Mì ly Modern (60k)
                new OrderDetail { OrderDetailId = 5, OrderId = 3, ProductId = 4, Quantity = 5, UnitPrice = 12000m, LineTotal = 60000m },
                // Đơn 4: 2 Sữa tươi 1L (72k) + 2 Snack O'Star (28k) = 100k
                new OrderDetail { OrderDetailId = 6, OrderId = 4, ProductId = 16, Quantity = 2, UnitPrice = 36000m, LineTotal = 72000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 4, ProductId = 14, Quantity = 2, UnitPrice = 14000m, LineTotal = 28000m },
                // Đơn 5: 2 Trà đào cam sả CK (50k)
                new OrderDetail { OrderDetailId = 8, OrderId = 5, ProductId = 7, Quantity = 2, UnitPrice = 25000m, LineTotal = 50000m },
                // Đơn 6: 2 Bánh mì que (30k) + 2 Coca lon (22k) = 52k
                new OrderDetail { OrderDetailId = 9, OrderId = 6, ProductId = 2, Quantity = 2, UnitPrice = 15000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 6, ProductId = 8, Quantity = 2, UnitPrice = 11000m, LineTotal = 22000m },
                // Đơn 7: 4 Lavie 500ml (28k)
                new OrderDetail { OrderDetailId = 11, OrderId = 7, ProductId = 9, Quantity = 4, UnitPrice = 7000m, LineTotal = 28000m },
                // Đơn 8: 1 Cáp sạc USB-C (79k) + 2 Cà phê Highlands (32k) = 111k
                new OrderDetail { OrderDetailId = 12, OrderId = 8, ProductId = 20, Quantity = 1, UnitPrice = 79000m, LineTotal = 79000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 8, ProductId = 12, Quantity = 2, UnitPrice = 16000m, LineTotal = 32000m },
                // Đơn 9: 3 Kem Cornetto (57k)
                new OrderDetail { OrderDetailId = 14, OrderId = 9, ProductId = 15, Quantity = 3, UnitPrice = 19000m, LineTotal = 57000m },
                // Đơn 10: 2 Bánh bao nóng (44k)
                new OrderDetail { OrderDetailId = 15, OrderId = 10, ProductId = 3, Quantity = 2, UnitPrice = 22000m, LineTotal = 44000m },
                // Đơn 11: 6 Mì Indomie (54k)
                new OrderDetail { OrderDetailId = 16, OrderId = 11, ProductId = 5, Quantity = 6, UnitPrice = 9000m, LineTotal = 54000m },
                // Đơn 12: 2 Xúc xích Vissan (52k)
                new OrderDetail { OrderDetailId = 17, OrderId = 12, ProductId = 17, Quantity = 2, UnitPrice = 26000m, LineTotal = 52000m },
                // Đơn 13: 1 Bộ bàn chải P/S mini (32k)
                new OrderDetail { OrderDetailId = 18, OrderId = 13, ProductId = 18, Quantity = 1, UnitPrice = 32000m, LineTotal = 32000m },
                // Đơn 14: 3 Khăn giấy ướt Bobby (72k)
                new OrderDetail { OrderDetailId = 19, OrderId = 14, ProductId = 19, Quantity = 3, UnitPrice = 24000m, LineTotal = 72000m },
                // Đơn 15: 4 Trà xanh Không Độ (48k)
                new OrderDetail { OrderDetailId = 20, OrderId = 15, ProductId = 10, Quantity = 4, UnitPrice = 12000m, LineTotal = 48000m }
            );
        }
    }
}
