using Microsoft.Extensions.Logging;

namespace MauiAppHotel
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("PlaywriteHU-ExtraLight.ttf", "PlaywriteHUExtraLight");
                    fonts.AddFont("PlaywriteHU-Light.ttf", "PlaywriteHULight");
                    fonts.AddFont("PlaywriteHU-Regular.ttf", "PlaywriteHURegular");
                    fonts.AddFont("PlaywriteHU-Thin.ttf", "PlaywriteHUThin");

                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
