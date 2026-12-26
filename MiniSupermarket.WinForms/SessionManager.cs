using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    // Lớp tĩnh lưu trữ phiên làm việc (Token & Vai trò) dùng chung cho toàn bộ các Form
    public static class SessionManager
    {
        // Lưu trữ JWT Token nhận từ Server sau khi đăng nhập thành công
        public static string JwtToken { get; set; } = string.Empty;

        // Lưu trữ vai trò người dùng (Admin / Cashier) để phân quyền giao diện
        public static string CurrentRole { get; set; } = string.Empty;

        // Lưu trữ tên tài khoản đang đăng nhập
        public static string CurrentUsername { get; set; } = string.Empty;

        public static bool IsLoggedIn => !string.IsNullOrEmpty(JwtToken);

        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
            CurrentUsername = string.Empty;
        }
    }

    // Lớp dịch vụ hỗ trợ gọi API đăng nhập và gọi dữ liệu có gắn kèm Bearer Token
    public static class ApiClientService
    {
        // Cổng HTTPS khớp với MiniSupermarket.API/Properties/launchSettings.json (7174)
        public const string BaseApiUrl = "https://localhost:7174/api/";

        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri(BaseApiUrl)
        };

        // HttpClient dùng chung luôn tự đồng bộ Header Bearer Token theo phiên đăng nhập hiện tại
        public static HttpClient Client
        {
            get
            {
                _client.DefaultRequestHeaders.Authorization = SessionManager.IsLoggedIn
                    ? new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken)
                    : null;
                return _client;
            }
        }

        // Tạo HttpClient mới đã gắn sẵn Header Authorization: Bearer <JWT>
        public static HttpClient CreateAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(BaseApiUrl)
            };

            if (SessionManager.IsLoggedIn)
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }

            return client;
        }

        // Hàm gọi API đăng nhập lấy Token
        public static async Task<bool> LoginAsync(string username, string password)
        {
            var loginObj = new { Username = username, Password = password };
            var response = await _client.PostAsJsonAsync("auth/login", loginObj);
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                SessionManager.CurrentUsername = username;
                return true;
            }
            return false;
        }

        // Hàm gọi API lấy dữ liệu có gắn kèm Bearer Token bảo mật
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

            var response = await _client.GetAsync(endpoint);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new Exception("Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                throw new Exception("Bạn không có quyền truy cập chức năng này (403 Forbidden)!");
            }

            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }
    }
}
