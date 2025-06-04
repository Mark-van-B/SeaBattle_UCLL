using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services;
using PRG.EVA01.SeaBattle.Services.Interfaces;
using PRG.EVA01.SeaBattle.ViewModels.GameLogs;

namespace PRG.EVA01.SeaBattle.Controllers
{
    public class GameLogsController : Controller
    {
        private readonly IGameLogsService _gameLogsService;

        public GameLogsController(IGameLogsService gameLogsService)
        {
            _gameLogsService = gameLogsService;
        }

        // GET: GameLogs
        public async Task<IActionResult> Index()
        {
            return View(_gameLogsService.GetLogs());
        }

        // GET: GameLogs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gameLog = await _gameLogsService.GetLog(id);

            if (gameLog == null)
            {
                return NotFound();
            }

            return View(gameLog);
        }

        // GET: GameLogs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gameLog = await _gameLogsService.GetLog(id);
            if (gameLog == null)
            {
                return NotFound();
            }

            return View(gameLog);
        }

        // POST: GameLogs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gameLog = await _gameLogsService.GetLog(id);
            if (gameLog != null)
            {
                _gameLogsService.RemoveLog(gameLog);
            }

            await _gameLogsService.Save();
            return RedirectToAction(nameof(Index));
        }
    }
}