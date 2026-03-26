using System.Windows;
using WeatherClient.ViewModels;
using System.IO;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WeatherClient.Services;

namespace WeatherClient
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly IHost _host;

        public App()
        {
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Чтение зашитого публичного ключа
                    var pinnedKeyPath = Path.Combine(AppContext.BaseDirectory, "pinned-public-key.txt");
                    var pinnedPublicKey = File.ReadAllText(pinnedKeyPath).Trim();

                    // Регистрация HttpClient с SSL Pinning
                    services.AddSingleton<HttpClient>(sp =>
                    {
                        var logger = sp.GetRequiredService<ILogger<SslPinningHandler>>();
                        var handler = new SslPinningHandler(pinnedPublicKey, logger);

                        return new HttpClient(handler)
                        {
                            BaseAddress = new Uri("https://localhost:5001/"),
                            Timeout = TimeSpan.FromSeconds(30)
                        };
                    });

                    services.AddSingleton<IWeatherApiClient, WeatherApiClient>();
                    services.AddSingleton<MainViewModel>();
                    services.AddSingleton<MainWindow>();

                    services.AddLogging(builder => builder.AddConsole());
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();

            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            // Автоматическая загрузка данных при старте
            var viewModel = _host.Services.GetRequiredService<MainViewModel>();
            await viewModel.LoadWeatherAsync();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
            base.OnExit(e);
        }
    }

}
