using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using TSWAnnounce.Models;

namespace TSWAnnounce.Services
{
    public class ConditionConverter : JsonConverter<Conditions>
    {
        public override Conditions Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;
            var type = root.GetProperty("type").GetString();

            return type switch
            {
                "general.eb" => root.Deserialize<EmergencyBrakeCondition>(options),
                "distance.lessThanBefore" => root.Deserialize<DistanceLessThanBeforeCondition>(options),
                "distance.moreThanAfter" => root.Deserialize<DistanceMoreThanBeforeCondition>(options),
                "station.approaching" => root.Deserialize<ApproachingStationCondition>(options),
                "station.arrived" => root.Deserialize<ArrivedAtStationCondition>(options),
                "station.doorsOpen" => root.Deserialize<DoorsOpenAtStationCondition>(options),
                "station.doorsClosed" => root.Deserialize<DoorsClosedAtStationCondition>(options),
                "station.departed" => root.Deserialize<DepartedStationCondition>(options),
                "associatedStop.isTerminus" => root.Deserialize<IsTerminusCondition>(options),
                "associatedStop.isMajor" => root.Deserialize<IsMajorCondition>(options),
                "associatedStop.hasInterchanges" => root.Deserialize<HasInterchangesCondition>(options),
                "associatedStop.hasCustomTrait" => root.Deserialize<HasCustomTrait>(options),
                _ => throw new JsonException($"Unknown condition type: '{type}'")
            };
        }

        public override void Write(Utf8JsonWriter writer, Conditions value, JsonSerializerOptions options)
            => JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }

    public class AudioEntryConverter : JsonConverter<AudioEntry>
    {
        public override AudioEntry Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;
            var type = root.GetProperty("type").GetString();

            return type switch
            {
                "static" => root.Deserialize<StaticAudioEntry>(options),
                "variant" => root.Deserialize<StationAudioEntry>(options),
                _ => throw new JsonException($"Unknown audio entry type: '{type}'")
            };
        }

        public override void Write(Utf8JsonWriter writer, AudioEntry value, JsonSerializerOptions options)
            => JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}
