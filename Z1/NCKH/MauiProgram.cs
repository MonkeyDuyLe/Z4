using Microsoft.Extensions.Logging;
using NCKH.Services; // Để gọi ApiService

namespace NCKH
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                 // 1. QUAN TRỌNG: Kích hoạt thư viện Camera
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // 2. ĐĂNG KÝ SERVICES: Để các trang có thể gọi API của nhóm trưởng
            builder.Services.AddSingleton<ApiService>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}