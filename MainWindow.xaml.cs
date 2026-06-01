using TSWAnnounce.Models;
using TSWAnnounce.Services;
using Wpf.Ui;
using Wpf.Ui.Abstractions;
using Wpf.Ui.Controls;

namespace TSWAnnounce
{
    public partial class MainWindow : FluentWindow
    {
        public MainWindow(INavigationViewPageProvider pageProvider, IContentDialogService contentDialogService)
        {
            InitializeComponent();
            RootNavigation.SetPageProviderService(pageProvider);
            contentDialogService.SetDialogHost(RootContentDialog);
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            RootNavigation.Navigate(typeof(Views.Pages.HomePage));
        }
    }
}