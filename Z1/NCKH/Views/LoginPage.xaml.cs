using NCKH.Services;
using NCKH.Models; // Gọi UserSession từ thư mục Models của bạn

namespace NCKH.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();

        // Sửa lỗi FE: Đảm bảo người dùng nhìn thấy chữ mình nhập
        EmailEntry.TextColor = Colors.Black;
        PasswordEntry.TextColor = Colors.Black;
    }

    private async void OnDangNhapClicked(object sender, EventArgs e)
    {
        // Bước 1: Kiểm tra đầu vào
        if (string.IsNullOrWhiteSpace(EmailEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Lỗi", "Vui lòng nhập đầy đủ thông tin", "OK");
            return;
        }


        // UX: Vô hiệu hóa nút để tránh nhấn nhầm nhiều lần
        var btn = (Button)sender;
        btn.IsEnabled = false;
        btn.Text = "ĐANG XÁC THỰC...";

        try
        {
            // Bước 2: Gọi API của nhóm trưởng (Đây là phần bạn đang thiếu)
            var apiService = new ApiService();
            var user = await apiService.LoginAsync(EmailEntry.Text, PasswordEntry.Text);

            if (user != null)
            {
                // Bước 3: Đăng nhập đúng -> Lưu vào UserSession trong Models của bạn
                UserSession.CurrentUser = user;

                // Chỉ khi đúng tài khoản mới cho vào Dashboard
                await Shell.Current.GoToAsync("//DashboardPage");
            }
            else
            {
                // Nếu sai tài khoản/mật khẩu
                await DisplayAlert("Thất bại", "Tài khoản hoặc mật khẩu không đúng!", "Thử lại");
            }
        }
        catch (Exception )
        {
            await DisplayAlert("Lỗi", "Không thể kết nối đến máy chủ nhóm trưởng.", "Đóng");
        }
        finally
        {
            btn.IsEnabled = true;
            btn.Text = "ĐANG NHẬP";
        }
    }

    private async void OnForgotPasswordTapped(object sender, EventArgs e)
    {
        await DisplayAlert("Quên mật khẩu", "Vui lòng liên hệ phòng CNTT.", "Đã hiểu");
    }
}