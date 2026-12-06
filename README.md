# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Tiến độ đã hoàn thành:**  
> - **Buổi 1:** Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD + Search)  
> - **Buổi 2:** Bảo mật & Phân quyền JWT (Stateless Authentication), Data Annotations Validation, `AuthController`, `FormLogin`, `SessionManager` & Phân quyền giao diện (`Admin` / `Cashier`)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng trong cùng một Solution:

* **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API (.NET 8.0) cung cấp RESTful API, xác thực không trạng thái bằng **JWT Bearer (`HS256`)**, phân quyền theo vai trò **`[Authorize(Roles = "...")]`** và kiểm tra hợp lệ dữ liệu bằng **Data Annotations**.
* **`MiniSupermarket.WinForms` (Frontend Client):** Windows Forms App (.NET 8.0) khởi chạy từ màn hình đăng nhập **`FormLogin`**, lưu JWT Token & vai trò trong **`SessionManager`**, tự động đính kèm Header `Authorization: Bearer <token>` qua `GetAuthenticatedClient()` và phân quyền trực tiếp trên giao diện.
* **`MiniSupermarket.Tests` (Kiểm thử tự động):** Bộ 16 test case tích hợp (xUnit + `WebApplicationFactory`) kiểm chứng đầy đủ các kịch bản `401`, `200`, `201`, `204`, `400`, `403`.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, `Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`, Data Annotations, LINQ
* **Frontend:** Windows Forms App (.NET 8.0), `HttpClient`, `System.Net.Http.Json`, `System.Text.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore` có nút **Authorize** Bearer) & xUnit Integration Tests
* **Môi trường phát triển:** Visual Studio 2022

---

## 🔐 3. Bảo mật JWT, Phân quyền & Validation (Buổi 2)

### 3.1. Tài khoản kiểm thử (`POST /api/auth/login`)
| Tài khoản | Mật khẩu | Vai trò (`Role`) | Quyền hạn |
| :--- | :--- | :---: | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền: Xem/Thêm/Sửa/**Xóa** Nhóm hàng, Khách hàng, Quản lý Vai trò, truy cập `admin-dashboard` & `staff-pos`. |
| `cashier` | `123456` | `Cashier` | Truy cập `staff-pos`, Xem/Tìm kiếm/Thêm/Sửa Nhóm hàng & Khách hàng; **bị chặn Xóa (403)**, **bị chặn `admin-dashboard` (403)** và **bị khóa nút Xóa trên WinForms**. |

### 3.2. Ma trận phân quyền Endpoint
| Endpoint | Chưa có Token | `Cashier` | `Admin` |
| :--- | :---: | :---: | :---: |
| `GET/POST/PUT /api/categories` | `401` | `200 / 201 / 204` | `200 / 201 / 204` |
| `DELETE /api/categories/{id}` | `401` | `403 Forbidden` | `204 NoContent` |
| `GET /api/categories/staff-pos` | `401` | `200 OK` | `200 OK` |
| `GET /api/categories/admin-dashboard` | `401` | `403 Forbidden` | `200 OK` |
| `GET/POST/PUT /api/customers` | `401` | `200 / 201 / 204` *(400 nếu sai Validation)* | `200 / 201 / 204` |
| `DELETE /api/customers/{id}` | `401` | `403 Forbidden` | `204 NoContent` |
| `/api/roles/**` | `401` | `403 Forbidden` | `200 / 201 / 204` |

### 3.3. Data Annotations trên `Customer.cs`
* `CustomerName`: `[Required]`, `[StringLength(100, MinimumLength = 2)]`
* `PhoneNumber`: `[Required]`, `[RegularExpression(@"^0\d{9}$")]` (đủ 10 chữ số, bắt đầu bằng `0`)
* `Address`: `[StringLength(250)]`
* `RewardPoints`: `[Range(0, 1000000)]`

---

## 📂 4. Cấu trúc Solution

```text
Mini-SuperMarket-lenguyenngocduyanh/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   ├── Role.cs                     # Thực thể Vai trò nhân sự
│   │   └── Customer.cs                 # Thực thể Khách hàng + Data Annotations
│   ├── Controllers/
│   │   ├── AuthController.cs           # Cấp phát JWT Token (POST /api/auth/login)
│   │   ├── CategoriesController.cs     # CRUD + [Authorize] + admin-dashboard / staff-pos
│   │   ├── CustomersController.cs      # CRUD + [Authorize(Roles="Admin,Cashier")] + Delete chỉ Admin
│   │   └── RolesController.cs          # CRUD Vai trò ([Authorize(Roles="Admin")])
│   ├── appsettings.json                # Cấu hình JwtSettings:Secret
│   └── Program.cs                      # Cấu hình JwtBearer + Swagger Bearer Authorize
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── SessionManager.cs               # Lưu tĩnh JwtToken, CurrentRole & ApiClientService
│   ├── FormLogin.cs                    # Màn hình đăng nhập lấy JWT Token
│   ├── FormCategoryManagement.cs       # Quản lý Nhóm hàng (gắn Bearer Token & phân quyền)
│   ├── FormCustomerManagement.cs       # Quản lý Khách hàng (khóa nút Xóa với Cashier)
│   ├── FormRoleManagement.cs           # Quản lý Vai trò (gắn Bearer Token)
│   └── Program.cs                      # Điểm khởi chạy (mở FormLogin đầu tiên)
│
├── MiniSupermarket.Tests/              # Bộ test case tự động xUnit (16 test cases)
│   └── Buoi2SecurityAndApiTests.cs
├── .gitignore                          # Bỏ qua bin/, obj/, .vs/
└── README.md                           # Tài liệu mô tả dự án
```

---

## 🚀 5. Hướng dẫn Chạy và Kiểm thử Dự án

### Cách chạy đồng thời cả 2 Project trên Visual Studio
1. Mở tệp `Mini-SuperMarket-lenguyenngocduyanh.sln` bằng Visual Studio 2022.
2. Nhấp chuột phải vào tên Solution → chọn **Properties** → **Startup Project** → chọn **Multiple startup projects**.
3. Đặt **Action = Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
4. Nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI tại `https://localhost:7174/swagger`) và màn hình đăng nhập `FormLogin`.

### Chạy bộ kiểm thử tự động (xUnit)
```powershell
dotnet test Mini-SuperMarket-lenguyenngocduyanh.sln
```

---

## 👨‍💻 6. Tác giả

Họ tên sinh viên: Lê Nguyễn Ngọc Duy Anh  
Mã sinh viên: 2124110340  
Lớp học phần: 229162
