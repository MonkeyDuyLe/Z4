using NCKH.Models;
using System.Collections.ObjectModel;
using NCKH.ViewModels;

namespace NCKH.Views
{
    public partial class HoSoListPage : ContentPage
    {
        // FIX 1: Khai báo biến _currentSelectedHoSo để lưu trữ hồ sơ đang mở trong Popup
        private HoSo _currentSelectedHoSo;

        public HoSoListPage()
        {
            InitializeComponent();

            // 1. LẮNG NGHE LỆNH REFRESH TỪ TRANG TẠO MỚI (MessagingCenter)
            // Khi trang TaoHoSoPage gửi thông báo "RefreshList", hàm này sẽ chạy
            MessagingCenter.Subscribe<App>((App)Application.Current, "RefreshList", (sender) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    // Ép CollectionView cập nhật lại giao diện bằng cách gán null rồi gán lại nguồn
                    HoSoCollectionView.ItemsSource = null;
                    HoSoCollectionView.ItemsSource = HoSoListViewModel.DanhSachHoSo;
                });
            });
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Đảm bảo khi quay lại trang, danh sách luôn được nạp dữ liệu mới nhất
            if (HoSoListViewModel.DanhSachHoSo != null)
            {
                HoSoCollectionView.ItemsSource = HoSoListViewModel.DanhSachHoSo;
            }
        }

        // 2. XỬ LÝ TÌM KIẾM HỒ SƠ
        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = e.NewTextValue?.Trim().ToLower() ?? "";

            if (HoSoListViewModel.DanhSachHoSo == null) return;

            if (string.IsNullOrWhiteSpace(searchText))
            {
                // Nếu xóa trắng ô tìm kiếm, hiện lại toàn bộ danh sách
                HoSoCollectionView.ItemsSource = HoSoListViewModel.DanhSachHoSo;
            }
            else
            {
                // Lọc danh sách dựa trên ID hoặc Tiêu đề
                var filteredList = HoSoListViewModel.DanhSachHoSo.Where(h =>
                    h.Id.ToString().Contains(searchText) ||
                    (!string.IsNullOrEmpty(h.TieuDe) && h.TieuDe.ToLower().Contains(searchText))
                ).ToList();

                HoSoCollectionView.ItemsSource = filteredList;
            }
        }

        // 3. ĐIỀU HƯỚNG TẠO MỚI (MỞ DẠNG MODAL ĐỂ FIX LỖI ĐIỀU HƯỚNG XOAY VÒNG)
        private async void OnTaoHoSoClicked(object sender, EventArgs e)
        {
            // Sử dụng PushModalAsync để trang tạo hồ sơ đè lên trên trang hiện tại
            await Navigation.PushModalAsync(new TaoHoSoPage());
        }


        // 4. XỬ LÝ POPUP CHI TIẾT (KHI BẤM NÚT CHI TIẾT TRÊN DÒNG)
        private void OnChiTietClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button?.CommandParameter is HoSo hoso)
            {
                // FIX 2: Gán hồ sơ hiện tại vào biến này để nút "Xem PDF" bên trong Popup biết đang mở hồ sơ nào
                _currentSelectedHoSo = hoso;

                // Đổ dữ liệu từ đối tượng hoso vào các Label trong Popup đã định nghĩa trong XAML
                PopupTieuDe.Text = hoso.TieuDe ?? "Không có tiêu đề";
                PopupTieuDeDetail.Text = hoso.TieuDe;
                PopupNgayNop.Text = hoso.NgayNop.ToString("dd/MM/yyyy");
                PopupTrangThai.Text = hoso.TrangThai;

                // Thuộc tính BuocHienTai này lấy từ logic Switch trong Model HoSo.cs
                PopupBuoc.Text = hoso.BuocHienTai;

                PopupMoTa.Text = string.IsNullOrEmpty(hoso.MoTa) ? "Không có mô tả." : hoso.MoTa;

                // Hiện lớp phủ Overlay chứa Popup
                PopupOverlay.IsVisible = true;
            }
        }

        private void OnDongPopupClicked(object sender, EventArgs e)
        {
            PopupOverlay.IsVisible = false;

            // FIX 3: Tạm bỏ dòng AttachmentContainer.Content = null vì file XAML của bạn không hề có control này.
            // Nếu để sẽ bị lỗi code (chữ gạch dưới màu đỏ).

            _currentSelectedHoSo = null;
        }

        private void OnPopupOverlayTapped(object sender, TappedEventArgs e)
        {
            // Cho phép đóng popup khi chạm vào vùng đen mờ bên ngoài
            PopupOverlay.IsVisible = false;
        }

        // 5. XỬ LÝ XEM MINH CHỨNG (PDF) TỪ DANH SÁCH - CÁI NÚT MÀU ĐỎ CỦA BẠN
        private async void OnMinhChungPdfTapped(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button?.CommandParameter is HoSo hoso)
            {

                await Navigation.PushModalAsync(new AttachmentsPage(hoso.TieuDe));
            }
        }

        private async void OnPopupXemPdfClicked(object sender, EventArgs e)
        {
            if (_currentSelectedHoSo != null)
            {
                // Sửa thành PushModalAsync để mở màn hình PDF dưới dạng Popup đè lên trên
                await Navigation.PushModalAsync(new AttachmentsPage(_currentSelectedHoSo.TieuDe));

                // Đóng popup chi tiết sau khi bấm xem để giao diện sạch sẽ
                PopupOverlay.IsVisible = false;
            }
        }

        // 6. GIẢI PHÓNG BỘ NHỚ KHI THOÁT TRANG
        protected override void OnDisappearing()
        {
            base.OnDisappearing();

        }
        private async void OnSuaClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button?.CommandParameter is HoSo hoso)
            {
                var popupSua = new SuaHoSoPopup(hoso);

                // Đăng ký sự kiện hứng dữ liệu từ Popup trả về
                popupSua.OnHoSoUpdated += (hoSoMoi) =>
                {
                    // Ép chạy trên luồng giao diện chính
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        var danhSach = ViewModels.HoSoListViewModel.DanhSachHoSo;
                        var index = danhSach.IndexOf(hoso);

                        if (index != -1)
                        {
                            // 1. Cập nhật đối tượng trong danh sách
                            danhSach[index] = hoSoMoi;

                            // 2. QUAN TRỌNG: Ép CollectionView nạp lại dữ liệu
                            // Nếu không có 2 dòng này, danh sách sẽ đứng im
                            HoSoCollectionView.ItemsSource = null;
                            HoSoCollectionView.ItemsSource = danhSach;
                        }
                    });
                };

                await Navigation.PushModalAsync(popupSua);
            }
        }

        private async void OnXoaClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button?.CommandParameter is HoSo hoso)
            {
                // 1. Khởi tạo Popup Xóa
                var popupXoa = new XoaHoSoPopup(hoso);

                // 2. Lắng nghe khi người dùng bấm "Đồng ý xóa" bên Popup
                popupXoa.OnXacNhanXoa += (hosoCanXoa) =>
                {
                    // Xóa khỏi danh sách dữ liệu
                    ViewModels.HoSoListViewModel.DanhSachHoSo.Remove(hosoCanXoa);

                    // Cập nhật lại giao diện
                    HoSoCollectionView.ItemsSource = null;
                    HoSoCollectionView.ItemsSource = ViewModels.HoSoListViewModel.DanhSachHoSo;

                    // Thông báo nhỏ cho người dùng
                    // DisplayAlert("Thành công", "Đã xóa hồ sơ!", "OK");
                };

                // 3. Hiển thị Popup
                await Navigation.PushModalAsync(popupXoa);
            }
        }

    }
}