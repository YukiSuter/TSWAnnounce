using Wpf.Ui.Abstractions;

namespace TSWAnnounce.Services
{
    public class DIPageProvider : INavigationViewPageProvider
    {
        private readonly IServiceProvider _serviceProvider;

        public DIPageProvider(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public object? GetPage(Type pageType)
        {
            return _serviceProvider.GetService(pageType);
        }
    }
}