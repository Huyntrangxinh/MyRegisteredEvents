using Campus_Activity_Manager.Services;
using Campus_Activity_Manager.ViewModels;
using Microsoft.Extensions.Logging;

namespace Campus_Activity_Manager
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
			builder.Services.AddSingleton<IMyEventService, MockMyEventService>();
			builder.Services.AddTransient<MyEventsViewModel>();

#if DEBUG
			builder.Logging.AddDebug();
#endif

			return builder.Build();
		}
	}
}
