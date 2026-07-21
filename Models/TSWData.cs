using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSWAnnounce.Models
{
    public class TSWData
    {
        public event EventHandler? OnNewData;
        public String GameName { get; set; } = "Unknown";
        public int GameBuildNumber { get; set; } = 0;
        public String GameInstanceID { get; set; } = "Unknown";


        public float Lat { get; set; } = 0;
        public float Lon { get; set; } = 0;

        public float Speed { get; set; } = 0;

        public bool PassengerDoor_FL { get; set; } = false;
        public bool PassengerDoor_FR { get; set; } = false;
        public bool PassengerDoor_BL { get; set; } = false;
        public bool PassengerDoor_BR { get; set; } = false;

        // Telemetry below is evaluated using above information
        public bool EmergencyBrakeActive { get; set; } = false;

        public void NotifyNewData()
        {
            OnNewData?.Invoke(this, EventArgs.Empty);
        }
    }



}
