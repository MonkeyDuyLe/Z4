using NCKH.Models;

namespace NCKH.Views
{
    public partial class XoaHoSoPopup : ContentPage
    {
        private HoSo _hoSo;
        public event Action<HoSo>? OnXacNhanXoa;

        public XoaHoSoPopup(HoSo hoSo)
        {
            InitializeComponent();
            _hoSo = hoSo;

     
        }

        private async void OnHuyXoaClicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }

        private async void OnXacNhanXoaClicked(object sender, EventArgs e)
        {
            OnXacNhanXoa?.Invoke(_hoSo);
            await Navigation.PopModalAsync();
        }
    }
}