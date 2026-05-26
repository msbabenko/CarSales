using CarSales.Services;
using CarSales.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace CarSales
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App()
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<ICarDataService, XmlCarDataService>();

            services.AddTransient<MainViewModel>();
            services.AddTransient<WeekendSalesViewModel>();

            services.AddTransient<MainWindow>();
            services.AddTransient<WeekendSalesWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }
    }

}
