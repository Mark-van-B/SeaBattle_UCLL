using Microsoft.AspNetCore.Mvc;
using PRG.EVA01.SeaBattle.Services.Interfaces;

namespace PRG.EVA01.SeaBattle.Controllers
{
    public class LocationsController : Controller
    {
        private readonly ILocationService _locationService;
        public LocationsController(ILocationService locationService)
        {
            _locationService = locationService;
        }
        public IActionResult Index()
        {
            return View(_locationService.GetLocations());
        }
    }
}