using Microsoft.Extensions.DependencyInjection;

namespace Campus_Activity_Manager
{
	public partial class App : Application
	{
		public App()
		{
			InitializeComponent();
		}

		protected override Window CreateWindow(IActivationState? activationState)
		{
			return new Window(new AppShell());
		}
	}
}