using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WinchHuntWeb.Models.Dto;

namespace WinchHuntWeb.Models
{
    public class FoxPost
    {

        public string AccessToken { get; set; } = "";

        public List<WinchHuntDevice> Devices { get; set; } = new List<WinchHuntDevice>();

    }
}
