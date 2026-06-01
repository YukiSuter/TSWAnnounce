using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TSWAnnounce.ViewModels;

namespace TSWAnnounce.Views.Pages
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class DebugPage : Page
    {
        public DebugPage(DebugViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;

            Loaded += async (s, e) =>
            {
                await MapView.EnsureCoreWebView2Async();


                MapView.CoreWebView2.Settings.IsScriptEnabled = true;
                MapView.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = true;
            };

            vm.PropertyChanged += async (s, e) =>
            {
                Debug.WriteLine($"Property changed: {e.PropertyName}");
                if (e.PropertyName == nameof(DebugViewModel.MapHtml))
                {
                    Debug.WriteLine("New map HTML, updating WebView.");
                    await MapView.EnsureCoreWebView2Async();
                    //MapView.NavigateToString(vm.MapHtml);
                    MapView.Source = new Uri(vm.MapHtml);
                }
            };
        }
    }
}
