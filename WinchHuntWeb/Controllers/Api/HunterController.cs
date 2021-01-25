using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WinchHuntWeb.Models.Dto;
using WinchHuntWeb.Services;

namespace WinchHuntWeb.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class HunterController : ControllerBase
    {


        private readonly IHunterService hunterService;

        public HunterController(IHunterService foxService)
        {
            this.hunterService = foxService;
        }

        // GET: api/hunter
        [HttpGet]
        public async Task<HunterDto> Get()
        {

            return await hunterService.GetHunter();
        }

    }
}
