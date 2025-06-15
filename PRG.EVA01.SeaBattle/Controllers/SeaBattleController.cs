using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services;
using PRG.EVA01.SeaBattle.Services.Interfaces;
using PRG.EVA01.SeaBattle.ViewModels.Seabattle;
using System.Diagnostics.Metrics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PRG.EVA01.SeaBattle.Controllers
{
    public class SeaBattleController : Controller
    {
        private readonly ISeaBattleService _service;
        public SeaBattleController(ISeaBattleService service)
        {
            _service = service;
        }
        /// <summary>
        /// The game's main menu, redirects if there are no ongoing games to be found.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            bool thereAreGames = await _service.AreThereExistingGamesAsync();
            if (thereAreGames) return View(); 
            else return RedirectToAction("NewGame");
        }

        /// <summary>
        /// Allows the creation of a new game through presenting the form with game settings.
        /// </summary>
        /// <returns></returns>
        public IActionResult NewGame()
        {
            return View();
        }

        /// <summary>
        /// Resets the controller's parameters, and makes new ones according to the inputs from the New Game form.
        /// </summary>
        /// <param name="game"></param>
        /// <returns>The View of the new game itself.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NewGame([Bind("PlayerName, BoardSize, AmountOfBoats, MaximumAttempts")]NewGameViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var game = await _service.CreateNewGameAsync(model); //async because of the location get-requests
            return RedirectToAction("ThrowBomb",new { id = game.Id });
        }

        /// <summary>
        /// Lets the player continue an ongoing game.
        /// </summary>
        /// <returns>The form in which to enter the Game ID.</returns>
        public IActionResult ContinueGame()
        {
            return View();
        }

        /// <summary>
        /// Retrieves an ongoing game from the database and has the user continue.
        /// </summary>
        /// <param name="id"></param>
        [HttpPost]
        public async Task<IActionResult> ContinueGame(int id) 
        {

            var result = await _service.ContinueGameAsync(id);
            if (!result.IsSuccess)
            {
                foreach (var error in result.ModelErrors)
                {
                    ModelState.AddModelError(error.Key, error.Value);
                }
                return View();
            }
            
            return RedirectToAction("ThrowBomb", new {id});
        }

        /// <summary>
        /// Validates input, updates everything, and continues the game if the last attempt didn't end it.
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <returns>The updated game state to the View.</

        public async Task<IActionResult> ThrowBomb(int id, string letter = null, string number = null)
        {
            var viewModel = await _service.ProcessThrownBombAsync(id, letter, number);

            if (viewModel == null) return NotFound();
            if (!viewModel.Game.IsOngoing)
            {
                return RedirectToAction("Endgame", viewModel.Game);
            }
          
            return View(viewModel);
        }

        /// <summary>
        /// Calculates the details to be shown on the post-game View.
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> EndGame(int id)
        {
            var model = await _service.GetEndGameViewModelAsync(id);
            if (model is null) return NotFound();
            return View(model);
        }
    }
}
