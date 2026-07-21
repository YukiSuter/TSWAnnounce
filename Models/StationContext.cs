using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSWAnnounce.Models
{
    public class StationContext
    {
        public StoppingPatternStop Stop { get; set; }
        public StationProfile ResolvedStation { get; set; }
    }
}
