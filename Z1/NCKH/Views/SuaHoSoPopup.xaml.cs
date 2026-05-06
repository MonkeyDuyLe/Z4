using NCKH.Models;
using Microsoft.Maui.Storage; // Thư viện cần thiết để chọn file

namespace NCKH.Views
{
    public partial class SuaHoSoPopup : ContentPage
    {
        private HoSo _hoSo;
        private FileResult _selectedFile; // Lưu trữ file người dùng mới chọn

        public event Action<HoSo>? OnHoSoUpdated;

        public SuaHoSoPopup(HoSo hoSo)
        {
            InitializeComponent();
            _hoSo = hoSo;

            // Đổ dữ liệu cũ của hồ sơ vào các ô nhập liệu
            EditTieuDe.Text = hoSo.TieuDe;
            EditMoTa.Text = hoSo.MoTa;

        }

        // Xử lý chọn tệp PDF mới
        private async void OnChonFileTapped(object sender, EventArgs e)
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
            catch (Exception )
            {
                // Xử lý nếu người dùng hủy chọn file
            }
        }

        // Xóa file đang chọn
        private void OnXoaFileClicked(object sender, EventArgs e)
        {
            _selectedFile = null;
            SelectedFileLayout.IsVisible = false;
        }

        // Bấm nút Hủy
        private async void OnHuySuaClicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }

        // Bấm nút Lưu thay đổi
        // Trong hàm OnLuuSuaClicked của file SuaHoSoPopup.xaml.cs
        private async void OnLuuSuaClicked(object sender, EventArgs e)
        {
            _hoSo.TieuDe = EditTieuDe.Text;
            _hoSo.MoTa = EditMoTa.Text;

            if (_selectedFile != null)
            {
                // _hoSo.TenFile = _selectedFile.FileName;
            }
            OnHoSoUpdated?.Invoke(_hoSo);
            await Navigation.PopModalAsync();
        }
    }
}