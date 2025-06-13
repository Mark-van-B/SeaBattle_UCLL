using Microsoft.AspNetCore.Mvc;
using PRG.EVA01.SeaBattle.Models;
using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Services.Interfaces;
using PRG.EVA01.SeaBattle.Services;


namespace PRG.EVA01.SeaBattle.Controllers
{
    public class BoatsController : Controller
    {
        //private readonly SeaBattleDbContext _context;

        //public BoatsController(SeaBattleDbContext context)
        //{
        //    _context = context;
        //}
        private readonly IBoatService _boatsService;
        public BoatsController(IBoatService boatsService)
        {
            _boatsService = boatsService;
        }

        public async Task<IActionResult> IndexAsync()
        {
            // Fetch boats from the database
            //var boats = await _context.Boats
            //    .Include(b => b.Location) // Include related Location data
            //    .ToListAsync();
            return View(await _boatsService.GetBoatsAsync());
        }


    }
}
