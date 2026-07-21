using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSWAnnounce.Helpers
{
    public static class GeoHelpers
    {
        private const double EarthRadiusKm = 6371;
        private const double Deg2Rad = Math.PI / 180;

        public static float DistanceMetres(float lat1, float lon1, float lat2, float lon2)
        {
            double dLat = (lat2 - lat1) * Deg2Rad;
            double dLon = (lon2 - lon1) * Deg2Rad;
            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1 * Deg2Rad) * Math.Cos(lat2 * Deg2Rad) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return (float)(EarthRadiusKm * c * 1000);
        }
    }
}