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
        private readonly IBoatsService _boatsService;
        public BoatsController(IBoatsService boatsService)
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
        public async Task<IActionResult> EditAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var boat = await _boatsService.GetBoatByIdAsync((int)id);
            if (boat == null)
            {
                return NotFound();
            }
            return View(boat);
        }
        public async Task<IActionResult> DetailsAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var boat = await _boatsService.GetBoatByIdAsync((int)id);
            if (boat == null)
            {
                return NotFound();
            }
            return View(boat);
        }
        public async Task<IActionResult> DeleteAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var boat = await _boatsService.GetBoatByIdAsync((int)id);
            if (boat == null)
            {
                return NotFound();
            }
            return View(boat);
        }

        [HttpPost, ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditConfirmedAsync(int id, [Bind("Id,Name,LocationId")] Boat boat)
        {
            if (id != boat.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _boatsService.UpdateBoatAsync(boat);
                }
                catch (ArgumentNullException error)
                {
                    ViewBag["ErrorMessage"] = "An error occurred: " + error.Message;
                }
                catch
                {
                    ViewBag["ErrorMessage"] = "An error occurred while updating the boat. Please try again later.";
                }
                return RedirectToAction("Index");
            }
            return View(boat);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmedAsync(int id)
        {
            var boat = await _boatsService.GetBoatByIdAsync(id);
            if (boat != null)
            {
                try
                {
                    _boatsService.DeleteBoatByIdAsync(id);
                }
                catch
                {
                    ViewBag["ErrorMessage"] = "An error occurred while deleting the boat. Please try again later.";
                }
            }
            else
            {
                ViewBag["ErrorMessage"] = "Boat not found.";
            }
            return RedirectToAction("Index");
        }
    }
}
