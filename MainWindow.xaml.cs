using Wpf.Ui.Controls;

namespace TSWAnnounce
{
    public partial class MainWindow : FluentWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            RootNavigation.Navigate(typeof(Views.Pages.DashboardPage));
        }
    }
}