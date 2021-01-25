using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WinchHuntWeb.Services
{
    public interface IAccessService
    {
        bool IsUplinkAllowed(string apiToken);
    }
}
