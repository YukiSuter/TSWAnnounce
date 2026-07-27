using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using TSWAnnounce.Services;
using Wpf.Ui.Controls;
using Wpf.Ui.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Wpf.Ui;
using Wpf.Ui.Extensions;

namespace TSWAnnounce.ViewModels
{
    public partial class StartViewModel : ObservableObject
    {
        private readonly TSWDataService _dataService;
        private readonly IContentDialogService _contentDialogService;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ToggleButtonText))]
        private bool _isRunning;

        public string ToggleButtonText => _isRunning ? "Stop" : "Start";
        public IAsyncRelayCommand ToggleCommand { get; }


        public StartViewModel(TSWDataService dataService, IContentDialogService contentDialogService)
        {
            _contentDialogService = contentDialogService;
            _dataService = dataService;
            _dataService.OnConnectionFailed += HandleConnectionFailed;

            ToggleCommand = new AsyncRelayCommand(ToggleAsync, AsyncRelayCommandOptions.AllowConcurrentExecutions);

        }

        private async Task ToggleAsync()
        {
            if (IsRunning)
            {
                _dataService.Stop();
                IsRunning = false;
            }
            else
            {
                IsRunning = true;
                await _dataService.StartAsync();
                IsRunning = false; // loop has ended
            }
        }

        private void HandleConnectionFailed(string message)
        {
            // Raised from the data service's background polling loop; marshal to the UI thread before touching the dialog service.
            var dispatcher = System.Windows.Application.Current.Dispatcher;
            if (dispatcher.CheckAccess())
            {
                _ = ShowConnectionFailedDialogAsync(message);
            }
            else
            {
                dispatcher.InvokeAsync(() => _ = ShowConnectionFailedDialogAsync(message));
            }
        }

        private async Task ShowConnectionFailedDialogAsync(string message)
        {
            await _contentDialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
            {
                Title = "Connection Failed",
                Content = message,
                CloseButtonText = "OK"
            });
        }
    }
}
