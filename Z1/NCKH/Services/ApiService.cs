using System.Net.Http.Json;
using NCKH.Models;
using System.Diagnostics; // Cần thiết để dùng Debug.WriteLine

namespace NCKH.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "http://rms-staging.ap-southeast-1.elasticbeanstalk.com";

    public ApiService()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(BaseUrl) };
    }

    public async Task<UserModel?> LoginAsync(string email, string password)
    {
        try
        {
            // 1. Ghi log kiểm tra dữ liệu trước khi gửi
            Debug.WriteLine("=== ĐANG GỌI API LOGIN ===");
            Debug.WriteLine($"URL: {BaseUrl}/api/Users/login");

            var loginData = new { Email = email, Password = password };

            // 2. Thực hiện gọi API
            var response = await _httpClient.PostAsJsonAsync("/api/Users/login", loginData);

            // 3. Kiểm tra kết quả trả về
            if (response.IsSuccessStatusCode)
            {
                var user = await response.Content.ReadFromJsonAsync<UserModel>();
                Debug.WriteLine("=> THÀNH CÔNG: Đã nhận dữ liệu User.");
                return user;
            }
            else
            {
                // Nếu thất bại (401, 400, 500...), lấy nội dung lỗi chi tiết từ server
                string errorDetail = await response.Content.ReadAsStringAsync();
                Debug.WriteLine($"=> THẤT BẠI: Mã lỗi {response.StatusCode}");
                Debug.WriteLine($"=> Chi tiết từ Server: {errorDetail}");
                return null;
            }
        }
        catch (Exception ex)
        {
            // Nếu lỗi do mạng, sai URL, hoặc Android chặn kết nối HTTP
            Debug.WriteLine("=== LỖI KẾT NỐI (EXCEPTION) ===");
            Debug.WriteLine($"Thông báo lỗi: {ex.Message}");
            return null;
        }
    }

    public async Task<List<ApplicationModel>?> GetApplicationsAsync()
    {
        try
        {
            string stepId = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";
            var url = $"/api/Applications?pageNumber=1&pageSize=10&stepId={stepId}";

            var result = await _httpClient.GetFromJsonAsync<List<ApplicationModel>>(url);
            return result ?? new List<ApplicationModel>();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Lỗi lấy danh sách hồ sơ: {ex.Message}");
            return new List<ApplicationModel>();
        }
    }
}