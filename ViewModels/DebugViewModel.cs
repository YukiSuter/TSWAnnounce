using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using TSWAnnounce.Models;
using Wpf.Ui.Controls;

namespace TSWAnnounce.ViewModels
{
    public partial class DebugViewModel : ObservableObject
    {
        // Re-navigating the map WebView is expensive (full page load), so only do it when the
        // position has moved meaningfully and not more often than this interval.
        private static readonly TimeSpan MapUpdateInterval = TimeSpan.FromSeconds(2);
        private const double MapUpdateThresholdDegrees = 0.0005; // ~50m

        [ObservableProperty]
        private ObservableCollection<KeyValuePair<string, string>> _tswDataList = new();

        [ObservableProperty]
        private string _mapHtml = "";

        private readonly TSWData _tswData;

        private float _lastMapLat = float.NaN;
        private float _lastMapLon = float.NaN;
        private DateTime _lastMapUpdate = DateTime.MinValue;

        public DebugViewModel(TSWData tswData)
        {
            // populate with test data or inject a service
            _tswData = tswData;
            UpdateData();

            // Data arrives on the data service's background polling thread; marshal back to the UI thread before touching bound properties.
            _tswData.OnNewData += (s, e) =>
            {
                var dispatcher = System.Windows.Application.Current.Dispatcher;
                if (dispatcher.CheckAccess())
                    UpdateData();
                else
                    dispatcher.InvokeAsync(UpdateData);
            };
        }

        public void UpdateData()
        {
            var properties = typeof(TSWData).GetProperties();
            TswDataList = new ObservableCollection<KeyValuePair<string, string>>(
                properties.Select(p => new KeyValuePair<string, string>(
                    p.Name,
                    p.GetValue(_tswData)?.ToString() ?? "null"
                ))
            );

            UpdateMapIfNeeded(_tswData.Lat, _tswData.Lon);
        }

        private void UpdateMapIfNeeded(float lat, float lon)
        {
            var now = DateTime.UtcNow;
            bool movedEnough = float.IsNaN(_lastMapLat)
                || Math.Abs(lat - _lastMapLat) > MapUpdateThresholdDegrees
                || Math.Abs(lon - _lastMapLon) > MapUpdateThresholdDegrees;

            if (!movedEnough || now - _lastMapUpdate < MapUpdateInterval) return;

            _lastMapLat = lat;
            _lastMapLon = lon;
            _lastMapUpdate = now;

            MapHtml = $"https://www.openstreetmap.org/export/embed.html?bbox={lon - 0.005},{lat - 0.005},{lon + 0.005},{lat + 0.005}&layer=mapnik&marker={lat},{lon}";
        }
    }
}