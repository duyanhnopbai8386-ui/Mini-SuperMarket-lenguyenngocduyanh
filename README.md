# 🛒 GIẢI PHÁP PHẦN MỀM BÁN LẺ & KIỂM SOÁT HÀNG TỒN KHO TỰ ĐỘNG — CỬA HÀNG TIỆN LỢI CIRCLE K EXPRESS

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Đề tài phân công:** *Phát triển Giải pháp Phần mềm Bán lẻ và Kiểm soát Hàng tồn kho tự động -- Cửa hàng Tiện lợi Circle K Express*  
> **Tiến độ đã hoàn thành:**  
> - **Buổi 1:** Xây dựng RESTful Web API & Kết nối WinForms Client (CRUD + Search)  
> - **Buổi 2:** Bảo mật & Phân quyền JWT (`HS256`), Data Annotations Validation, Global Filters (`ExecutionTimeFilter`, `GlobalExceptionFilter`), `FormLogin`, `SessionManager` & Phân quyền 3 vai trò (`Admin` / `Cashier` / `Warehouse`)  
> - **Buổi 3:** Tích hợp **SQL Server (`CircleKExpressDb`)** & **Entity Framework Core Code-First** đủ **6 bảng chuẩn 3NF** (`Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`), **Data Seeding toàn diện (15–20 dòng/bảng)**, Migration `InitFullDatabaseCircleKExpress` và API cảnh báo tồn kho tự động (`/api/products/low-stock`)  
> - **Buổi 4:** Thiết kế kiến trúc **WinForms Single-Form Shell (`FormMainShell`)** gồm Left Sidebar + Top Header + Main Content nhúng động 6 Form con (`FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement`) kèm phân quyền 2 lớp (`Admin` / `Cashier` / `Warehouse`) và đầy đủ API `ProductsController`, `OrdersController`, `UsersController`  
> - **Buổi 5:** **ADO.NET nâng cao, Stored Procedure & Giao dịch POS Checkout chuẩn ACID (`SqlTransaction`)**: `AdoProductController` (`SqlDataReader`, `DataTable`/`SqlDataAdapter`, `ExecuteScalar`, `ExecuteNonQuery` + `SqlParameter`), 3 Stored Procedures (`sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts`) gọi qua `ReportsController`, và `CheckoutController` (`POST /api/checkout` + `DELETE /api/checkout/cancel/{orderId}` bọc `Commit`/`Rollback`)

---

## 🗄️ 1. Thiết kế Cơ sở dữ liệu 6 bảng 3NF (`CircleKExpressDb`)

Cơ sở dữ liệu trên Microsoft SQL Server (`.\SQLEXPRESS`, Database **`CircleKExpressDb`**) được tạo tự động bằng EF Core Code-First Migration **`InitFullDatabaseCircleKExpress`** với đầy đủ khóa chính, khóa ngoại, Unique Index và dữ liệu mẫu đặc trưng của **Circle K Express**:

| STT | Bảng SQL Server | Model C# | Khóa & Ràng buộc chính | Số dòng Seed |
| :---: | :--- | :--- | :--- | :---: |
| 1 | `dbo.Users` | `User.cs` | `UserId` (PK), `Username` (UNIQUE), `Role` (`Admin`/`Cashier`/`Warehouse`), `IsActive` | **15** |
| 2 | `dbo.Categories` | `Category.cs` | `CategoryId` (PK), `CategoryName` (UNIQUE) — 15 ngành hàng Circle K Express | **15** |
| 3 | `dbo.Products` | `Product.cs` | `ProductId` (PK), `Barcode` (UNIQUE), `CategoryId` (FK → `Categories`, `Restrict`), `CostPrice`, `Price`, `StockQuantity`, `MinStockLevel` | **20** *(gồm 4 SP tồn kho thấp)* |
| 4 | `dbo.Customers` | `Customer.cs` | `CustomerId` (PK), `PhoneNumber` (UNIQUE, `^0\d{9}$`), `RewardPoints`, `MembershipRank` (CK Club) | **15** |
| 5 | `dbo.Orders` | `Order.cs` | `OrderId` (PK), `OrderCode` (UNIQUE, `CK202612xx-xxx`), `CustomerId` (FK → `Customers`, `Restrict`) | **15** |
| 6 | `dbo.OrderDetails` | `OrderDetail.cs` | `OrderDetailId` (PK), `OrderId` (FK → `Orders`), `ProductId` (FK → `Products`, `Restrict`), khớp 100% tổng tiền & số lượng | **20** |

### Kiểm tra nhanh trên SQL Server Management Studio (SSMS)
```sql
USE CircleKExpressDb;
SELECT 'Users'        AS TableName, COUNT(*) AS TotalRows FROM dbo.Users
UNION ALL SELECT 'Categories',   COUNT(*) FROM dbo.Categories
UNION ALL SELECT 'Products',     COUNT(*) FROM dbo.Products
UNION ALL SELECT 'Customers',    COUNT(*) FROM dbo.Customers
UNION ALL SELECT 'Orders',       COUNT(*) FROM dbo.Orders
UNION ALL SELECT 'OrderDetails', COUNT(*) FROM dbo.OrderDetails;
```

---

## 🏗️ 2. Kiến trúc Solution & Công nghệ

* **`MiniSupermarket.API` (Backend .NET 8.0):**
  * **ORM & CSDL:** `Microsoft.EntityFrameworkCore.SqlServer` (`8.0.11`), `Tools`, `Design`, `SupermarketDbContext`, LINQ `async/await` + `AsNoTracking()` + Eager Loading `.Include()`.
  * **Bảo mật & Filters:** JWT Bearer `HS256` (`AuthController` xác thực trực tiếp bảng `dbo.Users`, chặn tài khoản `IsActive = false`), phân quyền RBAC 3 vai trò, `ExecutionTimeFilter` và `GlobalExceptionFilter`.
  * **Kiểm soát tồn kho tự động:** Endpoint `GET /api/products/with-category` và `GET /api/products/low-stock` (chỉ `Admin` & `Warehouse`).
* **`MiniSupermarket.WinForms` (Frontend .NET 8.0):** Kiến trúc Single-Form Shell (**`FormMainShell`**) khởi chạy sau **`FormLogin`**, tự động phân quyền giao diện 3 vai trò (`Admin` / `Cashier` / `Warehouse`) và nhúng động 6 màn hình nghiệp vụ (`FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement`).
* **`MiniSupermarket.Tests` (xUnit):** **37 integration tests** kiểm chứng đầy đủ JWT, RBAC 3 vai trò, Validation, Global Filters, 6 bảng Seed Data, Products CRUD/Barcode, POS Checkout, ADO.NET (`SqlDataReader`/`DataTable`), Stored Procedures và `SqlTransaction` ACID (Commit / Rollback / CancelOrder).

---

## 🔐 3. Tài khoản đăng nhập mẫu (`POST /api/auth/login`, mật khẩu `123456`)

| Vai trò (`Role`) | Tài khoản trong `dbo.Users` | Quyền hạn |
| :---: | :--- | :--- |
| `Admin` | `admin`, `manager01` | Toàn quyền (Categories, Products, Customers, Roles, `admin-dashboard`, `staff-pos`, `warehouse-inventory`, `low-stock`). |
| `Cashier` | `cashier01` .. `cashier09` *(và alias `cashier`)* | Quầy POS (`staff-pos`), Xem/Tạo đơn hàng, Xem/Thêm/Sửa Customers; **bị chặn Thêm/Sửa/Xóa Categories & Products (403)**, **bị chặn Xóa Customers (403)**, chặn `admin-dashboard` / `low-stock` / `reports` / `users` / `roles`. |
| `Warehouse` | `kho01`, `kho02`, `kho03` | Xem Categories & Products, truy cập `warehouse-inventory` & `low-stock` (kiểm soát tồn kho); **bị chặn Thêm/Sửa/Xóa Categories, Customers, Roles, POS (403)**. |
| *(Bị khóa)* | `staff_lock` (`lock@123`, `IsActive = 0`) | Bị từ chối đăng nhập (`401 Unauthorized`). |

---

## 🚀 4. Hướng dẫn Chạy & Khởi tạo Database

1. Mở `MiniSupermarket.API/appsettings.json` kiểm tra chuỗi kết nối SQL Server:
   ```json
   "DefaultConnection": "Server=.\\SQLEXPRESS;Database=CircleKExpressDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
   ```
2. Chạy Migration để tạo CSDL **`CircleKExpressDb`** kèm dữ liệu 6 bảng:
   ```powershell
   dotnet ef database update --project MiniSupermarket.API --startup-project MiniSupermarket.API
   ```
   *(Hoặc trong Package Manager Console chọn Default project = `MiniSupermarket.API` rồi chạy `Update-Database`).*
3. Đặt **Multiple startup projects** (`MiniSupermarket.API` + `MiniSupermarket.WinForms` = **Start**) rồi nhấn **F5**.
4. Chạy bộ kiểm thử tự động:
   ```powershell
   dotnet test Mini-SuperMarket-lenguyenngocduyanh.sln
   ```

---

## 👨‍💻 5. Tác giả

Họ tên sinh viên: Lê Nguyễn Ngọc Duy Anh  
Mã sinh viên: 2124110340  
Lớp học phần: 229162
