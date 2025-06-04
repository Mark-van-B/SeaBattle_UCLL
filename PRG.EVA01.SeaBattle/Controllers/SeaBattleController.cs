using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PRG.EVA01.SeaBattle.Models;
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
    
        private readonly SeaBattleDbContext _context;

        public SeaBattleController(SeaBattleDbContext context)
        {
            
            _context = context;
        }

        //
        // ==================================================================
        // Public IActionResults
        // ==================================================================
        //


        /// <summary>
        /// The game's main menu, redirects if there are no ongoing games to be found.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            bool thereAreGames = await _context.Games.AnyAsync();
            if (!thereAreGames) return RedirectToAction("NewGame");
            else
            {
                return View();
            }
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
            
            //_game = new(game.PlayerName, game.BoardSize, game.AmountOfBoats, game.MaximumAttempts);
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var game = new Game(model.PlayerName, model.BoardSize, model.AmountOfBoats, model.MaximumAttempts);
            await game.LoadBoatsAsync();
            game.Boats = game.Boats
                .OrderBy(boat => boat.Location.Letter)
                .ThenBy(Boat => Boat.Location.Number)
                .ToList();

            foreach(var Boat in game.Boats)
            {
                _context.Entry(Boat).State = EntityState.Added;
            }
            await SaveGameIntoDbAsync(game);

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
            var game = GetGameById(id);
            if(game is null) 
            { 
                ModelState.AddModelError("id", $"No game found with ID {id}");
                return View();
            }
            if (!game.IsOngoing)
            {
                ModelState.AddModelError("id", $"Game with ID {id} has already ended.");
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
            //_game = GetGameById(id);
            Location thisLocation = new Location { Letter = letter, Number = number };
            Game game = await _context.Games
                        .Include(g => g.Boats)
                            .ThenInclude(g => g.Location)
                        .Include(g => g.ClickLogger)
                        .FirstOrDefaultAsync(g => g.Id == id);

            string result = CheckBombingResult(game, letter, number);
            if (game is null) return NotFound();

            ViewBag.BombingResult = result;
            ViewBag.Location = thisLocation;
            ViewBag.AmountOfSunkBoats = game.CountSunkBoats();
            ViewBag.GridSize = SetGameBoardSize(game.BoardSize);

            if (game.AttemptsRemaining == 0 || game.CountSunkBoats() == game.AmountOfBoats)
                {
                 game.IsOngoing = false;
                 return RedirectToAction("Endgame", game);
                }
            else return View(game);
        }

        /// <summary>
        /// Calculates the details to be shown on the post-game View.
        /// </summary>
        /// <returns></returns>
        public IActionResult EndGame(int id)
        {
            var game = GetGameById(id);
            ViewBag.Score = CalculateScore(game);
            ViewBag.AmountOfSunkBoats = game.CountSunkBoats();
            return View(game);
        }
       
        //
        // ==================================================================
        // Private Methods:
        // ==================================================================
        //


        /// <summary>
        /// Holds and employs the custom scoring formula.
        /// </summary>
        /// <returns>The player score.</returns>
        private double CalculateScore(Game game)
        {
            double gridSize = game.BoardSize;
            double fleetSize = game.AmountOfBoats;
            double maxAttempts = game.MaximumAttempts;

            return Math.Round((gridSize + fleetSize) * 1000 / maxAttempts);
        }

        /// <summary>
        /// Checks the given inputs and updates the game state.
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <returns>"Invalid attempt", "Miss :(", or "Hit!!!"</returns>
        private string CheckBombingResult(Game game, string letter, string number)
        {
            Location thisLocation = new Location { Letter = letter, Number = number };


            if (letter is null && number is null) return "";
            else if (!game.IsValidInput(letter, number)) return "Invalid attempt";
            else return ResultOfAttemptAsync(thisLocation, game).Result;
        }

        private Game FindGameInListById(List<Game> list, int id)
        {
            foreach (var game in list)
            {
                if (game.Id == id) return game;
            }
            return null;
        }
        private Game GetGameById(int id)
        {
            return _context.Games
                .Include(g => g.Boats)
                .Include(g => g.ClickLogger)
                .FirstOrDefault(g=> g.Id == id);

        }


        ///// <summary>
        ///// Pulls random coordinates from an API and assigns boats to them.
        ///// </summary>
        ///// <returns>The promise that there'll be boats assigned to the locations</returns>
        //private async Task LoadBoatsAsync()
        //{
        //    HttpClient httpClient = new HttpClient();
        //    httpClient.BaseAddress = new Uri("https://mgp32-api.azurewebsites.net");
        //    List<Task<HttpResponseMessage>> responses = new();

        //    // Fills the list with request-senders.
        //    for (int i = 0; i < _game.AmountOfBoats; i++)
        //    {
        //        responses.Add(httpClient.GetAsync($"randomlocation/get/{_game.BoardSize}"));
        //    }

        //    // once the list is filled, make the GET-requests all at once before continuing.
        //    foreach (Task<HttpResponseMessage> response in responses)
        //    {
        //        HttpResponseMessage responseMessage = await response;
        //        Location location = await responseMessage.Content.ReadFromJsonAsync<Location>();

        //        // This weeds out any duplicates by getting a new value for it.
        //        if (_game.HasAddedBoat(location) == false)
        //        {
        //            do
        //            {
        //                Task<HttpResponseMessage> newResponse = httpClient.GetAsync($"randomlocation/get/{_game.BoardSize}");
        //                HttpResponseMessage newResponseMessage = await newResponse;
        //                location = await newResponseMessage.Content.ReadFromJsonAsync<Location>();

        //            } while (_game.HasAddedBoat(location) == false);
        //        }
        //    }
        //}


        /// <summary>
        /// Checks if the location hasn't been attempted before and logs the result if true.
        /// </summary>
        /// <param name="location"></param>
        /// <returns>The result of the bombing attempt.</returns>
        private async Task<string> ResultOfAttemptAsync(Location location, Game game)
        {
            string result = "";
            bool isThereABoat = game.IsThereABoat(location);

            if (game.IsValidAttempt(location))
            {
                if (isThereABoat)
                {
                    result = "Hit!!!";
                    game.SinkBoat(game.GetBoatByLocation(location));
                    await SubmitGameLogAsync(location.Letter, location.Number, result, game);
                    return result;
                }
                else
                {
                    result = "Miss :(";
                    await SubmitGameLogAsync(location.Letter, location.Number, result, game);
                    return result;
                }
            }
            else return "";
        }
        /// <summary>
        /// Saves the game into the database.
        /// </summary>
        private async Task SaveGameIntoDbAsync(Game game)
        {
            foreach (var boat in game.Boats)
            {
                var existingLocation = await _context.Locations
                    .FirstOrDefaultAsync(l => l.Letter == boat.Location.Letter && l.Number == boat.Location.Number);

                if (existingLocation != null) boat.Location = existingLocation;
                else _context.Locations.Add(boat.Location);
            }
            _context.Games.Add(game);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Set the value for "grid-template-columns" of the game board's CSS.
        /// </summary>
        /// <param name="boardSize"></param>
        /// <returns> The amount of columns, automatically resized, that will go into the game board element.</returns>
        private string SetGameBoardSize(int boardSize)
        {
            return $"repeat({boardSize}, auto)";
        }

        /// <summary>
        /// Gather the parameters into a new gamelog entry, and add it to the database.
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        private async Task SubmitGameLogAsync(string letter, string number, string result, Game game)
        {
            if (letter is not null && number is not null)
            {
                GameLog gamelog = new GameLog(game.Id, game.PlayerName, letter, number, result);
                _context.GameLogs.Add(gamelog);
                await _context.SaveChangesAsync();
            }
        }
    }
}
