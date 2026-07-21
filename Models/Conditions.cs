using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using TSWAnnounce.Helpers;

namespace TSWAnnounce.Models
{
    public abstract class Conditions;

    public abstract class TelemetryCondition : Conditions
    {
        public abstract bool Evaluate(TSWData tswData);
    }

    public abstract class StationCondition : Conditions
    {
        public abstract bool Evaluate(TSWData tswData, StationContext stationStop, int stationDistanceThreshold);
    }

    public abstract class StopPropertyCondition: Conditions
    {
        public abstract bool Evaluate(StationContext stationStop);
    }


    public class EmergencyBrakeCondition : TelemetryCondition
    {
        public override bool Evaluate(TSWData tswData) => tswData.EmergencyBrakeActive;
    }

    public class DistanceLessThanBeforeCondition : TelemetryCondition
    {
        // TODO: Make it actually check for before and not just distance
        public float DistanceThreshold { get; set; } = 0;
        public float Lat { get; set; } = 0;
        public float Lon { get; set; } = 0;

        public override bool Evaluate(TSWData tswData)
        {
            float dist = GeoHelpers.DistanceMetres(tswData.Lat, tswData.Lon, Lat, Lon);
            return dist <= DistanceThreshold;
        }
    }

    public class DistanceMoreThanBeforeCondition : TelemetryCondition
    {
        // TODO: Make it actually check for before and not just distance
        public float DistanceThreshold { get; set; } = 0;
        public float Lat { get; set; } = 0;
        public float Lon { get; set; } = 0;

        public override bool Evaluate(TSWData tswData)
        {
            float dist = GeoHelpers.DistanceMetres(tswData.Lat, tswData.Lon, Lat, Lon);
            return dist >= DistanceThreshold;
        }
    }
    public class ApproachingStationCondition : StationCondition
    {
        public override bool Evaluate(TSWData tswData, StationContext stationStop, int stationDistanceThreshold)
        {
            float dist = GeoHelpers.DistanceMetres(tswData.Lat, tswData.Lon, stationStop.ResolvedStation.StationLat, stationStop.ResolvedStation.StationLon);
            return dist >= stationDistanceThreshold;
        }
    }

    public class ArrivedAtStationCondition : StationCondition
    {
        public override bool Evaluate(TSWData tswData, StationContext stationStop, int stationDistanceThreshold)
        {
            float dist = GeoHelpers.DistanceMetres(tswData.Lat, tswData.Lon, stationStop.ResolvedStation.StationLat, stationStop.ResolvedStation.StationLon);

            if (tswData.Speed < 0.1f) // Check if train is essentially stationary
            {
                return dist <= stationDistanceThreshold;
            }
            else { return false; }

        }
    }

    public class DoorsOpenAtStationCondition : StationCondition
    {
        // TODO: Requires knowledge on previous door condition (should check if it was closed beforehand)
        public override bool Evaluate(TSWData tswData, StationContext stationStop, int stationDistanceThreshold)
        {
            float dist = GeoHelpers.DistanceMetres(tswData.Lat, tswData.Lon, stationStop.ResolvedStation.StationLat, stationStop.ResolvedStation.StationLon);

            if (tswData.PassengerDoor_FL ||  tswData.PassengerDoor_FR || tswData.PassengerDoor_BL || tswData.PassengerDoor_BR)
            {
                return dist <= stationDistanceThreshold;
            }

            return false;
        }
    }

    public class DoorsClosedAtStationCondition : StationCondition
    {
        // TODO: Requires knowledge on previous door condition (should check if it was open beforehand)
        public override bool Evaluate(TSWData tswData, StationContext stationStop, int stationDistanceThreshold)
        {
            float dist = GeoHelpers.DistanceMetres(tswData.Lat, tswData.Lon, stationStop.ResolvedStation.StationLat, stationStop.ResolvedStation.StationLon);

            if (!tswData.PassengerDoor_FL && !tswData.PassengerDoor_FR && !tswData.PassengerDoor_BL && !tswData.PassengerDoor_BR)
            {
                return dist <= stationDistanceThreshold;
            }

            return false;
        }
    }

    public class DepartedStationCondition : StationCondition
    {
        public override bool Evaluate(TSWData tswData, StationContext stationStop, int stationDistanceThreshold)
        {
            float dist = GeoHelpers.DistanceMetres(tswData.Lat, tswData.Lon, stationStop.ResolvedStation.StationLat, stationStop.ResolvedStation.StationLon);

            return dist >= stationDistanceThreshold;
        }
    }

    public class IsTerminusCondition: StopPropertyCondition
    {
        public override bool Evaluate(StationContext stationStop)
        {
            
            return stationStop.Stop.isTerminus;
        }
    }

    public class IsMajorCondition : StopPropertyCondition
    {
        public override bool Evaluate(StationContext stationStop)
        {
            return stationStop.Stop.isMajor;
        }
    }

    public class HasInterchangesCondition : StopPropertyCondition
    {
        public override bool Evaluate(StationContext stationStop)
        {
            return stationStop.Stop.Interchanges.Count != 0;
        }
    }

    public class HasCustomTrait : StopPropertyCondition
    {
        public string trait { get; set; } = "";

        public override bool Evaluate(StationContext stationStop)
        {
            if (stationStop.Stop.CustomTraits.Contains(trait))
            {
                return true;
            }
            return false;
        }
    }

    public class IsStoppedCondition : TelemetryCondition
    {
        public override bool Evaluate(TSWData tswData)
        {
            return tswData.Speed < 0.1f;
        }
    }
}