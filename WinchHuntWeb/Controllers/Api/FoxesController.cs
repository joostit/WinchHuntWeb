using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using WinchHuntWeb.Models;
using WinchHuntWeb.Models.Dto;
using WinchHuntWeb.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WinchHuntWeb.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoxesController : ControllerBase
    {

        private readonly IFoxService foxService;

        public FoxesController(IFoxService foxService)
        {
            this.foxService = foxService;
        }

        // GET: api/foxes
        [HttpGet]
        public async Task<IEnumerable<WinchHuntDevice>> Get()
        {

            return await foxService.GetFoxesAsync();
        }

        // GET api/foxes/5
        [HttpGet("{id}")]
        public async Task<WinchHuntDevice> Get(string id)
        {
            return await foxService.GetFoxAsync(id);
        }

        // POST api/foxes
        [HttpPost]
        public async Task Post([FromBody] FoxPost value)
        {
            await foxService.ProcessFoxUpdateAsync(value);
        }

      
    }
}
