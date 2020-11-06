using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WinchHuntWeb.Models.Dto
{
    public class WinchHuntDevice
    {

        /// <summary>
        /// Gets last known GPS state information
        /// </summary>
        public GpsInfo Gps { get; set; } = new GpsInfo();

        /// <summary>
        /// Gets Device information
        /// </summary>
        public DeviceInfo Device { get; set; } = new DeviceInfo();

        /// <summary>
        /// Gets the time stamp of the last update that was received from the device
        /// </summary>
        public DateTime LastUpdate { get; set; }

    }
}
