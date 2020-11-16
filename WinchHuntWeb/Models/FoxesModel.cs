using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WinchHuntWeb.Models.Dto;

namespace WinchHuntWeb.Models
{
    public class FoxesModel
    {

        IEnumerable<WinchHuntDevice> Foxes { get; set; } = new List<WinchHuntDevice>();

    }
}
