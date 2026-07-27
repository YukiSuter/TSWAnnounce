using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace TSWAnnounce.Models
{
    public class AudioEntry
    {
        public string FilePath { get; set; } = "";
        public string Language { get; set; } = "en";
    }

    public class StaticAudioEntry : AudioEntry
    {
    }
    
    public class StationAudioEntry : AudioEntry
    {
        public string Context { get; set; } = "default";
    }

    public class StationProfile
    {
        public String StationID { get; set; } = "XXX";
        public String StationName { get; set; } = "Blank StationName";
        public float StationLat { get; set; } = 0;
        public float StationLon { get; set; } = 0;
        public List<AudioEntry> AudioVariants{ get; set; } = [];
    }

    public class AnnouncementProfile
    {
        public string AnnouncementName { get; set; } = "";
        public List<Conditions> AnnouncementConditions { get; set; } = [];
        public List<AudioEntry> AudioFiles { get; set; } = [];
    }

    public class StoppingPatternStop
    {
        public String StopID { get; set; } = "XXX";
        public bool isTerminus { get; set; } = false;
        public bool isMajor { get; set; } = false;
        public List<String> Interchanges { get; set; } = [];
        public List<String> CustomTraits { get; set; } = [];
    }

    public class StoppingPatternProfile
    {
        public string StoppingPatternName { get; set; } = "";
        public List<StoppingPatternStop> Stops { get; set; } = [];
    }

    public class RouteProfile
    {
        public String RouteName { get; set; } = "Blank RouteName";
        public String AudioRootFolder { get; set; } = "";

        public List<StationProfile> Stations { get; set; }
        public List<AnnouncementProfile> Announcements { get; set; }

        public List<StoppingPatternProfile> StoppingPatterns { get; set; }   
    }
}
