using GprcGreeterClientView.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows.Threading;

namespace GprcGreeterClientView
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IServiceProvider? _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            Current.DispatcherUnhandledException += Application_DispatcherUnhandledException;
            var services = new ServiceCollection();
            ConfigureService(services);
            _serviceProvider = services.BuildServiceProvider();
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private static void ConfigureService(ServiceCollection services)
        {
            // register main-viewModel
            services.AddSingleton<MainWindowViewModel>();

            // register main-view
            services.AddSingleton<MainWindow>();
        }

        private void OnExit(object sender, ExitEventArgs e)
        {
            if (_serviceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        private static void Application_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            ShowExceptionMessage(e.Exception);
            e.Handled = true;
        }

        private static void ShowExceptionMessage(Exception ex)
        {
            var errorMessage = $"{ex.Source} Error: {ex.Message}\r\n\r\n{ex.StackTrace}";
            MessageBox.Show(errorMessage,
                "Initialize Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            if (ex.InnerException != null)
            {
                ShowExceptionMessage(ex.InnerException);
            }
        }
    }

}
