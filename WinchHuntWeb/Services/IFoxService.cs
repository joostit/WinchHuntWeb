using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WinchHuntWeb.Models;
using WinchHuntWeb.Models.Dto;

namespace WinchHuntWeb.Services
{
    public interface IFoxService
    {
        Task ProcessFoxUpdateAsync(FoxPost post);
        Task<IEnumerable<WinchHuntDevice>> GetFoxesAsync();
        Task<WinchHuntDevice> GetFoxAsync(string id);
    }
}
