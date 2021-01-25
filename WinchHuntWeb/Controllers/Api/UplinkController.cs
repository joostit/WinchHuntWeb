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

        public UplinkController(IFoxService foxService)
        {
            this.foxService = foxService;
        }

        // POST api/foxes
        [HttpPost]
        public async Task Post([FromBody] UplinkPost value)
        {
            await foxService.ProcessFoxUpdateAsync(value);
        }

    }
}
