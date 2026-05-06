namespace NCKH.Models;

public static class UserSession
{


    public static UserModel? CurrentUser { get; set; }

    // Thêm hàm kiểm tra quyền để dùng cho Dashboard
    public static bool IsTeacher => CurrentUser?.role?.ToLower() == "teacher";
}