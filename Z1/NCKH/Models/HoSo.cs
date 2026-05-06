using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Graphics;

namespace NCKH.Models
{
    public class HoSo : INotifyPropertyChanged
    {
        // --- GIỮ NGUYÊN CÁC THUỘC TÍNH CŨ ---
        public int Id { get; set; }
        public string TieuDe { get; set; }
        public DateTime NgayNop { get; set; }
        public string MoTa { get; set; }
        public string TenGiangVien { get; set; }

        // Cập nhật lại TrangThai: Vẫn để get/set để không lỗi các file khác
        // Nhưng thêm logic trả về tiếng Việt đồng bộ với Step
        private string _trangThai;
        public string TrangThai
        {
            get => GetTrangThaiTiengViet(Step);
            set { _trangThai = value; OnPropertyChanged(); }
        }

        private int _step;
        public int Step
        {
            get => _step;
            set
            {
                _step = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ProgressValue));
                OnPropertyChanged(nameof(BuocHienTai));
                OnPropertyChanged(nameof(TrangThai));      // Thông báo cập nhật chữ Trạng Thái
                OnPropertyChanged(nameof(TrangThaiColor)); // Thông báo đổi màu chữ
                OnPropertyChanged(nameof(TrangThaiBg));    // Thông báo đổi màu nền
            }
        }

        // --- CÁC THUỘC TÍNH BINDING ---

        // Hàm phụ trợ để ép chữ hiển thị về tiếng Việt 100%
        private string GetTrangThaiTiengViet(int step) => step switch
        {
            1 => "Bản nháp",
            2 => "Đang xét duyệt",
            3 => "Chờ duyệt (PĐT)",
            4 => "Đã hoàn tất",
            _ => "Chưa xác định"
        };

        public string BuocHienTai => Step switch
        {
            1 => "Nháp",
            2 => "Xét duyệt",
            3 => "Phòng Đào tạo",
            4 => "Hoàn tất",
            _ => "Chưa xác định"
        };

        public Color TrangThaiColor => Step switch
        {
            1 => Color.FromArgb("#64748B"), // Xám
            2 => Color.FromArgb("#D97706"), // Cam
            3 => Color.FromArgb("#7C3AED"), // Tím
            4 => Color.FromArgb("#16A34A"), // Xanh lá
            _ => Colors.Black
        };

        public Color TrangThaiBg => Step switch
        {
            1 => Color.FromArgb("#F1F5F9"),
            2 => Color.FromArgb("#FEF3C7"),
            3 => Color.FromArgb("#F5F3FF"),
            4 => Color.FromArgb("#DCFCE7"),
            _ => Colors.Transparent
        };

        public double ProgressValue => Step / 4.0;

        private bool _isExpanded;
        public bool IsExpanded
        {
            get => _isExpanded;
            set { _isExpanded = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}