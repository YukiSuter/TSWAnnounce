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
                    await DoWorkAsync(_cts.Token).ConfigureAwait(false);
                    await Task.Delay(500, _cts.Token).ConfigureAwait(false);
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

                    var response = await _httpClient.SendAsync(request).ConfigureAwait(false);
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
            var response = await SendRequestAsync(baseURL + "info/").ConfigureAwait(false);
            if (response == null) return;

            var jsonString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            using var doc = JsonDocument.Parse(jsonString);
            var target = doc.RootElement.TryGetProperty("Meta", out var metaProp) ? metaProp : doc.RootElement;
            mergeNewData(target);
        }

        private async Task UpdateLocationDataAsync()
        {
            var response = await SendRequestAsync(baseURL + "get/CurrentDrivableActor.LatLon/").ConfigureAwait(false);
            if (response == null) return;

            var jsonString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            using var doc = JsonDocument.Parse(jsonString);
            var target = doc.RootElement.TryGetProperty("Values", out var metaProp) ? metaProp : doc.RootElement;
            mergeNewData(target);
        }
        
        private static bool TryGetReturnValue(string json, out JsonElement value)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.GetProperty("Result").GetString() != "Success"
                || !root.TryGetProperty("Values", out var values)
                || !values.TryGetProperty("ReturnValue", out var returnValue))
            {
                value = default;
                return false;
            }

            value = returnValue.Clone();
            return true;
        }

        private async Task<JsonElement?> GetCDAOutput(string function)
        {
            var response = await SendRequestAsync(baseURL + $"get/CurrentDrivableActor/{function}.Function.GetCurrentOutputValue").ConfigureAwait(false);
            if (response == null) return null;

            var jsonString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return TryGetReturnValue(jsonString, out var value) ? value : null;
        }

        private async Task GetDoorData()
        {
            var flTask = GetCDAOutput("PassengerDoor_FL");
            var frTask = GetCDAOutput("PassengerDoor_FR");
            var blTask = GetCDAOutput("PassengerDoor_BL");
            var brTask = GetCDAOutput("PassengerDoor_BR");

            await Task.WhenAll(flTask, frTask, blTask, brTask).ConfigureAwait(false);

            var fl = flTask.Result;
            var fr = frTask.Result;
            var bl = blTask.Result;
            var br = brTask.Result;

            _tswData.PassengerDoor_FL = fl != null && fl.Value.GetDouble() == 1;
            _tswData.PassengerDoor_FR = fr != null && fr.Value.GetDouble() == 1;
            _tswData.PassengerDoor_BL = bl != null && bl.Value.GetDouble() == 1;
            _tswData.PassengerDoor_BR = br != null && br.Value.GetDouble() == 1;
        }

        private async Task GetSpeedData()
        {;
            var hud_gs = GetCDAOutput("HUD_GetSpeed");
            
            await hud_gs.ConfigureAwait(false);
            var speed_res = hud_gs.Result;
            _tswData.Speed = speed_res != null ? 0 : speed_res.Value.GetSingle();
        }

        private async Task DoWorkAsync(CancellationToken token)
        {
            Debug.WriteLine("Fetching data from TSW API... ");
            await UpdateInfoDataAsync().ConfigureAwait(false);
            if (token.IsCancellationRequested) return;
            await UpdateLocationDataAsync().ConfigureAwait(false);
            if (token.IsCancellationRequested) return;
            await GetDoorData().ConfigureAwait(false);
            if (token.IsCancellationRequested) return;
            await GetSpeedData().ConfigureAwait(false);
            
            if (token.IsCancellationRequested) return;
            _tswData.NotifyNewData();
        }
    }
}
