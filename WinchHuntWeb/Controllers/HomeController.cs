using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using WinchHuntWeb.Services;

namespace WinchHuntWeb.Controllers
{
    public class HomeController : Controller
    {

        private readonly IFoxService foxService;

        public HomeController(IFoxService foxService)
        {
            this.foxService = foxService;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Foxes"] = await foxService.GetFoxesAsync();
            return View();
        }

        public async Task<IActionResult> Privacy()
        {
            ViewData["Foxes"] = await foxService.GetFoxesAsync();
            return View();
        }


    }
}
