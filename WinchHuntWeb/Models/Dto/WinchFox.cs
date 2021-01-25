using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WinchHuntWeb.Models.Dto
{
    public class WinchFox : WinchHuntDevice
    {


        /// <summary>
        /// Gets last known GPS state information
        /// </summary>
        public GpsInfo Gps { get; set; } = new GpsInfo();


        /// <summary>
        /// Gets the last RSSI from the device
        /// </summary>
        public int LastRssi { get; set; }

    }
}
