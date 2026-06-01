using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TSWAnnounce.Models;
using TSWAnnounce.Services;

namespace TSWAnnounce.ViewModels
{
    public class ConfigurationViewModel : INotifyPropertyChanged
    {
        private readonly SettingsService _settingsService;
        private AppSettings _settings;

        public ConfigurationViewModel(SettingsService settingsService, AppSettings settings)
        {
            _settingsService = settingsService;
            _settings = settings;
        }

        public string ApiKey
        {
            get => _settings.ApiKey;
            set
            {
                _settings.ApiKey = value;
                OnPropertyChanged();
                _settingsService.Save(_settings); // or save only on demand
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
