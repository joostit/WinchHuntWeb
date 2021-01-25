using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WinchHuntWeb.Models;
using WinchHuntWeb.Services;

namespace WinchHuntWeb.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class UplinkController : ControllerBase
    {

        private readonly IFoxService foxService;

        private readonly IHunterService hunterService;

        public UplinkController(IFoxService foxService, IHunterService hunterService)
        {
            this.foxService = foxService;
            this.hunterService = hunterService;
        }

        // POST api/uplink
        [HttpPost]
        public async Task Post([FromBody] UplinkPost value)
        {
            if (value == null) return;


            // ToDo: Add API Key check


            if (value.Hunter != null)
            {
                await hunterService.SetHunter(value.Hunter);
            }

            if (value.Devices != null)
            {
                await foxService.ProcessFoxUpdateAsync(value);
            }
        }

    }
}
