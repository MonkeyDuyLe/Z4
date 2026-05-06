using System.Diagnostics;
using NCKH.Models; // Gọi UserSession và UserModel từ thư mục Models

namespace NCKH.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        try
        {
            InitializeComponent();
        }
        catch (Exception ex)
        {
            Debug.WriteLine("LỖI XAML: " + ex.Message);
        }
    }

    // CHỈ GIỮ LẠI DUY NHẤT MỘT HÀM OnAppearing NÀY
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // 1. Kiểm tra bảo mật: Nếu chưa đăng nhập thì bắt quay xe về trang Login
        if (UserSession.CurrentUser == null)
        {
            await Shell.Current.GoToAsync("//LoginPage");
            return;
        }

        // 2. Nếu đã đăng nhập thành công, thực hiện phân quyền và hiển thị
        // lblFullName là tên Label bạn đặt trong file XAML (nếu có)
        // lblFullName.Text = $"Xin chào, {UserSession.CurrentUser.FullName}";

        // Ví dụ: Chỉ giáo viên mới thấy các nút chức năng đặc biệt
        bool isTeacher = UserSession.IsTeacher;
        // btnDinhMuc.IsVisible = isTeacher; 
    }

    private void OnGotoDashboard(object sender, EventArgs e) { }

    private async void OnGoToHoSoList(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("//HoSoListPage");

    private async void OnGoToDinhMuc(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("//QuanLyDinhMucPage");

    private async void OnGoToKiemTra(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("//KiemTraQuaTrinhPage");

    private async void OnGoToThongBao(object sender, EventArgs e)
        => await Shell.Current.GoToAsync("//ThongBaoPage");

    // Thêm chức năng Đăng xuất để xóa Session
    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        UserSession.CurrentUser = null; // Xóa dữ liệu
        await Shell.Current.GoToAsync("//LoginPage");
    }
}