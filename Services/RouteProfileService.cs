using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TSWAnnounce.Models;

namespace TSWAnnounce.Services
{
    public class RouteProfileService
    {
        private RouteProfile? _loadedProfile;

        public RouteProfile LoadedProfile => _loadedProfile
            ?? throw new InvalidOperationException("No route profile has been loaded.");

        public bool IsLoaded => _loadedProfile != null;

        private static JsonSerializerOptions BuildOptions()
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new ConditionConverter());
            options.Converters.Add(new AudioEntryConverter());
            return options;
        }

        public void Load(string jsonPath)
        {
            var json = File.ReadAllText(jsonPath);
            _loadedProfile = JsonSerializer.Deserialize<RouteProfile>(json, BuildOptions())
                ?? throw new InvalidOperationException("Failed to deserialize route profile.");
        }

        public void Unload() => _loadedProfile = null;

        public List<(string FilePath, string RouteName)> SearchFiles()
        {
            var routesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "routes");

            if (!Directory.Exists(routesFolder))
                return [];

            var results = new List<(string, string)>();
            var options = BuildOptions();

            foreach (var file in Directory.GetFiles(routesFolder, "*.json", SearchOption.AllDirectories))
            {
                try
                {
                    var json = File.ReadAllText(file);
                    var profile = JsonSerializer.Deserialize<RouteProfile>(json, options);
                    if (profile != null)
                        results.Add((file, profile.RouteName));
                }
                catch (Exception)
                {
                    // Invalid or unrelated JSON — skip silently
                }
            }

            return results;
        }

    }
}
