using System.Collections.ObjectModel;
using NCKH.Models;

namespace NCKH.ViewModels;

public class HoSoListViewModel
{
    // Thêm từ khóa static ở đây để có thể gọi trực tiếp từ tên Class
    public static ObservableCollection<HoSo> DanhSachHoSo { get; set; } = new();

    public HoSoListViewModel()
    {
        // Chỉ load dữ liệu mẫu nếu danh sách đang trống để tránh bị lặp dữ liệu
        if (DanhSachHoSo.Count == 0)
        {
            LoadDuLieuMau();
        }
    }

    private void LoadDuLieuMau()
    {
        DanhSachHoSo.Add(new HoSo { Id = 1, TieuDe = "Nghiên cứu AI", Step = 4, NgayNop = DateTime.Now, TrangThai = "Approved" });
        DanhSachHoSo.Add(new HoSo { Id = 2, TieuDe = "Dữ liệu lớn", Step = 3, NgayNop = DateTime.Now, TrangThai = "Reviewing" });
        DanhSachHoSo.Add(new HoSo
        {
            Id = 3,
            TieuDe = "Hệ thống IoT Nông nghiệp",
            Step = 2,
            NgayNop = DateTime.Now.AddDays(-5),
            TrangThai = "Đang xét duyệt",
            MoTa = "Dự án nghiên cứu ứng dụng cảm biến độ ẩm và điều khiển tưới tự động.",
            TenGiangVien = "Nguyễn Văn A"
        });

        DanhSachHoSo.Add(new HoSo
        {
            Id = 4,
            TieuDe = "Ứng dụng Blockchain trong Y tế",
            Step = 1,
            NgayNop = DateTime.Now.AddDays(-2),
            TrangThai = "Bản nháp",
            MoTa = "Bản thảo sơ bộ về cấu trúc lưu trữ bệnh án điện tử trên nền tảng chuỗi khối.",
            TenGiangVien = "Trần Thị B"
        });

        DanhSachHoSo.Add(new HoSo
        {
            Id = 5,
            TieuDe = "Phân tích dữ liệu mạng xã hội",
            Step = 3,
            NgayNop = DateTime.Now.AddDays(-10),
            TrangThai = "Phòng Đào tạo",
            MoTa = "Sử dụng Python để phân tích xu hướng người dùng trên các nền tảng phổ biến.",
            TenGiangVien = "Lê Hoàng C"
        });

        DanhSachHoSo.Add(new HoSo
        {
            Id = 6,
            TieuDe = "Xây dựng Website E-commerce",
            Step = 4,
            NgayNop = DateTime.Now.AddDays(-1),
            TrangThai = "Hoàn tất",
            MoTa = "Hệ thống bán hàng trang sức trực tuyến tích hợp thanh toán QR.",
            TenGiangVien = "Phạm Minh D"
        });

        DanhSachHoSo.Add(new HoSo
        {
            Id = 7,
            TieuDe = "Nhận diện khuôn mặt qua Camera",
            Step = 2,
            NgayNop = DateTime.Now.AddDays(-7),
            TrangThai = "Đang xét duyệt",
            MoTa = "Giải pháp an ninh cho phòng Lab dựa trên thư viện OpenCV.",
            TenGiangVien = "Đặng Thị E"
        });
    }
}