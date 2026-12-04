using System.IO;
using System.Text.Json;
using System.Windows;
using AutoRecharge.Desktop.Services;
using AutoRecharge.Desktop.ViewModels;
using AutoRecharge.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;

namespace AutoRecharge.Desktop;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        var apiBaseUrl = LoadApiBaseUrl();
        var services = new ServiceCollection();

        services.AddSingleton<LocalizationService>();
        services.AddHttpClient<ApiClientService>(client =>
        {
            client.BaseAddress = new Uri(apiBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddTransient<LoginViewModel>();
        services.AddTransient<UsersViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<MainViewModel>();

        services.AddTransient<LoginWindow>();
        services.AddTransient<MainWindow>();

        _serviceProvider = services.BuildServiceProvider();
        ShowLoginWindow();
    }

    private void ShowLoginWindow()
    {
        if (_serviceProvider == null) return;
        var loginVm = _serviceProvider.GetRequiredService<LoginViewModel>();
        var loginWindow = new LoginWindow(loginVm);

        loginVm.LoginSucceeded += () =>
        {
            Dispatcher.Invoke(() =>
            {
                ShowMainWindow();
                loginWindow.Close();
            });
        };

        loginWindow.Closed += (_, _) =>
        {
            if (MainWindow == null || !MainWindow.IsVisible)
                Shutdown();
        };

        MainWindow = loginWindow;
        loginWindow.Show();
    }

    private void ShowMainWindow()
    {
        if (_serviceProvider == null) return;
        var mainVm = _serviceProvider.GetRequiredService<MainViewModel>();
        var mainWindow = new MainWindow(mainVm);

        mainVm.LoggedOut += () =>
        {
            Dispatcher.Invoke(() =>
            {
                MainWindow = null;
                ShowLoginWindow();
                mainWindow.Close();
            });
        };

        mainWindow.Closed += (_, _) =>
        {
            if (MainWindow == mainWindow)
                Shutdown();
        };

        MainWindow = mainWindow;
        mainWindow.Show();
    }

    private static string LoadApiBaseUrl()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (File.Exists(path))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                if (doc.RootElement.TryGetProperty("ApiBaseUrl", out var url) && !string.IsNullOrWhiteSpace(url.GetString()))
                    return url.GetString()!;
            }
        }
        catch { }
        return "http://localhost:5080";
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}
