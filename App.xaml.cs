using System;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TSWAnnounce.Models;
using TSWAnnounce.Services;
using TSWAnnounce.ViewModels;
using TSWAnnounce.Views.Pages;
using Wpf.Ui;
using Wpf.Ui.Abstractions;
using Wpf.Ui.Appearance;

namespace TSWAnnounce
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        private ServiceProvider _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            // Register Services
            services.AddSingleton<SettingsService>();
            services.AddSingleton<INavigationViewPageProvider, DIPageProvider>();
            services.AddSingleton<IContentDialogService, ContentDialogService>();
            services.AddSingleton<HttpClient>();
            services.AddSingleton<TSWDataService>();
            services.AddSingleton<RouteProfileService>();


            // Register Models
            services.AddSingleton<AppSettings>(sp =>
                sp.GetRequiredService<SettingsService>().Load());
            services.AddSingleton<TSWData>();

            // Register ViewModels
            services.AddSingleton<ConfigurationViewModel>();
            services.AddSingleton<DebugViewModel>();
            services.AddSingleton<StartViewModel>();

            // Register Pages
            services.AddTransient<ConfigurationPage>();
            services.AddTransient<StartPage>();
            services.AddTransient<DebugPage>();
            services.AddTransient<HomePage>();

            // Register MainWindow
            services.AddSingleton<MainWindow>();
            
            ApplicationThemeManager.ApplySystemTheme();   // or .ApplySystemTheme()


            _serviceProvider = services.BuildServiceProvider();

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();

        }
    }

}
