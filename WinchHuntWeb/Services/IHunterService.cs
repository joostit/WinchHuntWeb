using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WinchHuntWeb.Models.Dto;

namespace WinchHuntWeb.Services
{
    public interface IHunterService
    {

        Task SetHunter(WinchHunter hunter);

        Task<HunterDto> GetHunter();
    }
}
