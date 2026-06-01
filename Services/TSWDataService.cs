using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TSWAnnounce.Models;

namespace TSWAnnounce.Services
{
    public class TSWDataService
    {
        public event Action<string>? OnConnectionFailed;

        private readonly HttpClient _httpClient;
        public TSWData _tswData;
        private readonly AppSettings _settings;

        private CancellationTokenSource? _cts;

        private String baseURL = "http://localhost:31270/";

        public TSWDataService(HttpClient httpClient, TSWData tswData, AppSettings appSettings)
        {
            _httpClient = httpClient;
            _tswData = tswData;
            _settings = appSettings;
        }

        public async Task StartAsync()
        {
            _cts = new CancellationTokenSource();
            while (!_cts.Token.IsCancellationRequested)
            {
                try
                {
                    await DoWorkAsync(_cts.Token);
                    await Task.Delay(500, _cts.Token);
                } catch (TaskCanceledException)
                {
                    Debug.WriteLine("Data process cancelled");
                }
            }
            


        }

        public void Stop()
        {
            _cts?.Cancel();
        }

        private async Task<HttpResponseMessage?> SendRequestAsync(string url)
        {
            for (int i = 0; i < 3; i++)
            {
                try
                {
                    var request = new HttpRequestMessage(HttpMethod.Get, url);
                    request.Headers.Add("DTGCommKey", _settings.ApiKey);

                    var response = await _httpClient.SendAsync(request);
                    response.EnsureSuccessStatusCode();
                    return response;
                }
                catch (HttpRequestException ex)
                {
                    Debug.WriteLine($"Connection failed (attempt {i + 1}): {ex.Message}");
                    Debug.WriteLine($"Inner exception: {ex.InnerException?.Message}");

                    if (i >= 2)
                    {
                        OnConnectionFailed?.Invoke($"Failed to connect to TSW API.\n{ex.Message}");
                        _cts?.Cancel();
                        break;
                    }
                }
            }

            return null;
        }

        private void mergeNewData(JsonElement newData)
        {
            foreach (var property in newData.EnumerateObject())
            {
                Debug.WriteLine($"Processing property: {property.Name} with value: {property.Value}");
                var prop = _tswData.GetType().GetProperty(property.Name,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

                if (prop == null) continue;

                var value = JsonSerializer.Deserialize(
                    property.Value.GetRawText(), prop.PropertyType);
                prop.SetValue(_tswData, value);

                Debug.WriteLine(_tswData);
            }
        }

        private async Task UpdateInfoDataAsync()
        {
            var response = await SendRequestAsync(baseURL + "info/");
            if (response == null) return;

            var jsonString = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonString);
            var target = doc.RootElement.TryGetProperty("Meta", out var metaProp) ? metaProp : doc.RootElement;
            mergeNewData(target);
        }

        private async Task UpdateLocationDataAsync()
        {
            var response = await SendRequestAsync(baseURL + "get/CurrentDrivableActor.LatLon/");
            if (response == null) return;

            var jsonString = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(jsonString);
            var target = doc.RootElement.TryGetProperty("Values", out var metaProp) ? metaProp : doc.RootElement;
            mergeNewData(target);
        }

        private async Task DoWorkAsync(CancellationToken token)
        {
            Debug.WriteLine("Fetching data from TSW API... ");
            await UpdateInfoDataAsync();
            if (token.IsCancellationRequested) return;
            await UpdateLocationDataAsync();
            if (token.IsCancellationRequested) return;
            _tswData.NotifyNewData();
        }
    }
}
