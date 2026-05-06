using Microsoft.Maui.Controls;
using System;

namespace NCKH.Views
{
    public partial class KiemTraQuaTrinhPage : ContentPage
    {
        public KiemTraQuaTrinhPage()
        {
            InitializeComponent();
        }

        // --- MỞ SIDEBAR (Đã bỏ phần làm mờ) ---
        private async void OnMenuClicked(object sender, EventArgs e)
        {
            // Kéo Sidebar từ -300 vào 0 (Chỉ chạy animation của SidebarControl)
            await SidebarControl.TranslateTo(0, 0, 250, Easing.CubicOut);
        }

        // --- ĐÓNG SIDEBAR (Đã bỏ phần làm mờ) ---
        private async void OnCloseMenuClicked(object sender, EventArgs e)
        {
            // Đẩy Sidebar ngược ra ngoài biên (-300)
            await SidebarControl.TranslateTo(-300, 0, 250, Easing.CubicIn);
        }

        // --- CODE MỞ RỘNG DANH SÁCH (Giữ nguyên) ---
        private void OnExpandTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is string detailName)
            {
                var detailView = this.FindByName<Grid>(detailName);
                if (detailView != null)
                {
                    detailView.IsVisible = !detailView.IsVisible;
                }
            }
        }
    }
}