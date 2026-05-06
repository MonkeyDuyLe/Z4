using Microsoft.Maui.Storage;
using NCKH.Models;
using NCKH.ViewModels;

namespace NCKH.Views;

public partial class TaoHoSoPage : ContentPage
{
    private FileResult _selectedFile;

    public TaoHoSoPage()
    {
        InitializeComponent();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await ClosePage();
    }

    private async void OnUploadFileTapped(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Chọn tệp PDF",
                FileTypes = FilePickerFileType.Pdf
            });
            if (result != null)
            {
                _selectedFile = result;
                FileNameLabel.Text = result.FileName;
                SelectedFileLayout.IsVisible = true;
            }
        }
        catch { }
    }

    private void OnRemoveFileClicked(object sender, EventArgs e)
    {
        _selectedFile = null;
        SelectedFileLayout.IsVisible = false;
    }

    // ==========================================
    // XỬ LÝ KHI BẤM NÚT GỬI HỒ SƠ
    // ==========================================
    private async void OnNopHoSoClicked(object sender, EventArgs e)
    {
        // 1. Bắt lỗi Tiêu đề
        if (string.IsNullOrWhiteSpace(TieuDeEntry.Text))
        {
            await DisplayAlert("Lỗi", "Vui lòng nhập tiêu đề hồ sơ!", "OK");
            TieuDeEntry.Focus();
            return;
        }

        // 2. Bắt lỗi Picker (Chưa chọn bước)
        if (BuocHienTaiPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Lỗi", "Vui lòng chọn trạng thái hiện tại!", "OK");
            BuocHienTaiPicker.Focus();
            return;
        }

        // 3. Bắt lỗi Mô tả (yêu cầu ít nhất 5 ký tự)
        if (string.IsNullOrWhiteSpace(MoTaEditor.Text) || MoTaEditor.Text.Trim().Length < 5)
        {
            await DisplayAlert("Lỗi", "Mô tả quá ngắn hoặc đang trống (yêu cầu ít nhất 5 ký tự)!", "OK");
            MoTaEditor.Focus();
            return;
        }

        // 4. Bắt lỗi chưa chọn file PDF minh chứng
        if (_selectedFile == null)
        {
            await DisplayAlert("Lỗi", "Vui lòng đính kèm tập tin  (PDF)!", "OK");
            return;
        }

        // --- NẾU OK HẾT THÌ MỚI THÊM VÀO LIST ---
        var hosoMoi = new HoSo
        {
            Id = HoSoListViewModel.DanhSachHoSo.Count + 1,
            TieuDe = TieuDeEntry.Text.Trim(),
            NgayNop = DateTime.Now,
            TrangThai = "Đang xét duyệt",
            MoTa = MoTaEditor.Text.Trim(),
            Step = BuocHienTaiPicker.SelectedIndex + 1
        };

        HoSoListViewModel.DanhSachHoSo.Add(hosoMoi);
        MessagingCenter.Send<App>((App)Application.Current, "RefreshList");

        await DisplayAlert("Thành công", "Đã gửi hồ sơ mới thành công!", "OK");
        await ClosePage();
    }

    // ==========================================
    // XỬ LÝ KHI BẤM NÚT LƯU NHÁP
    // ==========================================
    private async void OnLuuNhapClicked(object sender, EventArgs e)
    {
        // Bắt lỗi Tiêu đề
        if (string.IsNullOrWhiteSpace(TieuDeEntry.Text))
        {
            await DisplayAlert("Lỗi", "Vui lòng nhập tiêu đề hồ sơ để lưu nháp!", "OK");
            TieuDeEntry.Focus();
            return;
        }

        // Bắt lỗi Picker (Chưa chọn bước)
        if (BuocHienTaiPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Lỗi", "Vui lòng chọn trạng thái hiện tại để lưu nháp!", "OK");
            BuocHienTaiPicker.Focus();
            return;
        }

        // Bắt lỗi Mô tả
        if (string.IsNullOrWhiteSpace(MoTaEditor.Text))
        {
            await DisplayAlert("Lỗi", "Vui lòng nhập mô tả để lưu nháp!", "OK");
            MoTaEditor.Focus();
            return;
        }

        // Bắt lỗi file PDF
        if (_selectedFile == null)
        {
            await DisplayAlert("Lỗi", "Vui lòng đính kèm tập tin (PDF) để lưu nháp!", "OK");
            return;
        }

        // --- NẾU ĐÃ NHẬP ĐỦ THÔNG TIN THÌ LƯU NHÁP ---
        var hosoNhap = new HoSo
        {
            Id = HoSoListViewModel.DanhSachHoSo.Count + 1,
            TieuDe = TieuDeEntry.Text.Trim(),
            NgayNop = DateTime.Now,
            TrangThai = "Bản nháp",
            MoTa = MoTaEditor.Text.Trim(),
            Step = 1 // Tương ứng với chữ "Nháp" trong Model của bạn
        };

        HoSoListViewModel.DanhSachHoSo.Add(hosoNhap);
        MessagingCenter.Send<App>((App)Application.Current, "RefreshList");

        await DisplayAlert("Thành công", "Đã lưu vào danh sách nháp!", "OK");
        await ClosePage();
    }

    private async Task ClosePage()
    {
        if (Navigation.ModalStack.Count > 0)
            await Navigation.PopModalAsync();
        else
            await Shell.Current.GoToAsync("..");
    }
}