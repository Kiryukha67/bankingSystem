using System.IO;
using System.Windows;
using BankingSystem.Configuration;
using BankingSystem.Repositories;
using BankingSystem.Services;
using BankingSystem.Wpf.Infrastructure;
using BankingSystem.Wpf.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BankingSystem.Wpf;

public partial class App : Application
{
    private ServiceProvider? services;
    private ILogger<App>? logger;

    public static ServiceProvider BuildServices(string directory)
    {
        ServiceCollection registrations = new();
        registrations.AddLogging(builder => builder.AddProvider(
            new FileLoggerProvider(Path.Combine(directory, "logs", $"banking-{DateTime.Today:yyyy-MM-dd}.log"))));
        registrations.AddSingleton<IRepository<Account>>(provider =>
        {
            AppConfig config = ConfigReader.Read(Path.Combine(directory, "appsettings.json"));
            string path = Path.GetFullPath(config.Storage.Path, directory);
            return config.Storage.Type switch
            {
                "InMemory" => new InMemoryRepository<Account>(),
                "Json" => new JsonRepository<Account>(path),
                "Xml" => new XmlRepository<Account>(path),
                _ => throw new ArgumentException("Невідомий тип сховища в appsettings.json.")
            };
        });
        registrations.AddSingleton<IAccountService, AccountService>();
        registrations.AddTransient<MainViewModel>();
        registrations.AddTransient<MainWindow>();
        return registrations.BuildServiceProvider();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            services = BuildServices(AppContext.BaseDirectory);
            logger = services.GetRequiredService<ILogger<App>>();
            logger.LogInformation("ApplicationStarted: BankingSystem WPF 1.0");
            DispatcherUnhandledException += (sender, args) =>
            {
                logger.LogCritical(args.Exception, "UnhandledException");
                args.Handled = true;
                MessageBox.Show("Критична помилка. Перегляньте журнал у папці logs.", "Банківська система");
                Shutdown(1);
            };
            MainWindow = services.GetRequiredService<MainWindow>();
            MainWindow.Show();
        }
        catch (Exception exception)
        {
            logger?.LogCritical(exception, "StartupFailed");
            MessageBox.Show("Не вдалося відкрити застосунок. Перевірте appsettings.json і файл даних.\n" + exception.Message,
                "Помилка запуску", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        logger?.LogInformation("ApplicationStopped");
        services?.Dispose();
        base.OnExit(e);
    }
}
