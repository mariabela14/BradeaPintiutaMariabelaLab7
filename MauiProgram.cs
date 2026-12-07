using Microsoft.Extensions.Logging;
using BradeaPintiutaMariabelaLab7.Data;

namespace BradeaPintiutaMariabelaLab7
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
                });

            builder.Services.AddSingleton<ShoppingListDatabase>();
            builder.Services.AddTransient<ListEntryPage>();
            builder.Services.AddTransient<ListPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}