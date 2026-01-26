using Microsoft.Extensions.Logging;

namespace DailyReflect;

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
			});

		builder.Services.AddSingleton<DailyReflect.Components.Data.JournalDatabase>();
		builder.Services.AddSingleton<DailyReflect.Components.Services.JournalService>();
		builder.Services.AddSingleton<DailyReflect.Components.Services.ExportService>();
		builder.Services.AddSingleton<DailyReflect.Components.Services.AnalyticsService>();
		builder.Services.AddSingleton<DailyReflect.Components.Services.ThemeService>();


		builder.Services.AddMauiBlazorWebView();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}