using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Diagnostics;
using TSWAnnounce.Models;
using Wpf.Ui.Controls;

namespace TSWAnnounce.ViewModels
{
    public partial class DebugViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<KeyValuePair<string, string>> _tswDataList = new();

        [ObservableProperty]
        private string _mapHtml = "";

        private readonly TSWData _tswData;

        

        public void UpdateData()
        {
            var properties = typeof(TSWData).GetProperties();
            TswDataList = new ObservableCollection<KeyValuePair<string, string>>(
                properties.Select(p => new KeyValuePair<string, string>(
                    p.Name,
                    p.GetValue(_tswData)?.ToString() ?? "null"
                ))
            );

            UpdateMapAsync(_tswData.Lat, _tswData.Lon);
        }
        private async Task UpdateMapAsync(float lat, float lon)
        {
           MapHtml = $"https://www.openstreetmap.org/export/embed.html?bbox={lon - 0.005},{lat - 0.005},{lon + 0.005},{lat + 0.005}&layer=mapnik&marker={lat},{lon}";
            Debug.WriteLine(MapHtml);
        }


        public DebugViewModel(TSWData tswData)
        {
            // populate with test data or inject a service
            _tswData = tswData;
            UpdateData();

            // Subscribe to event and update if triggerred.
            _tswData.OnNewData += (s, e) => UpdateData();
        }
    }
}