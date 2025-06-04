using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PRG.EVA01.SeaBattle.Models;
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

        private static ListOfGames _listOfGames;
        private static Game _game;
        private readonly SeaBattleDbContext _context;

        public SeaBattleController(SeaBattleDbContext context)
        {
            _listOfGames = new();
            _context = context;
            //_listOfGames.SetGamesList(_context.Game.ToList());
        }

        //
        // ==================================================================
        // Public IActionResults
        // ==================================================================
        //


        /// <summary>
        /// The game's main menu, redirects if there are no ongoing games to be found.
        /// </summary>
        public IActionResult Index()
        {
            if(_listOfGames is null) _listOfGames = new();

            if (_game is null) return RedirectToAction("NewGame", _game);
            else return View(_game);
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
        public async Task<IActionResult> NewGame(Game game)
        {
            _game = new(game.PlayerName, game.BoardSize, game.AmountOfBoats, game.MaximumAttempts);
            _listOfGames.AddToList(_game);
            await LoadBoatsAsync();   
            _game.Boats.Sort(); // Sorted by both Letter and Number, using overriden Boat.Compare(). Source = https://stackoverflow.com/a/14161210
            await SaveGameIntoDbAsync(_game);
            return RedirectToAction("ThrowBomb",_game.Id);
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
        public async Task<IActionResult> ContinueGame(string id) // "string" for testing purposes
        {
            // Code for filtering the input (null, int, exists, isOngoing)

            // Code for fetching the game out of _listOfGames, eventually Database

            _game = new($"Test: game with id = {id}", 6, 3, 10); // Placeholder, checks if the form actually works
            _listOfGames.AddToList(_game); 
            // no pont loading in boats in here!
            return RedirectToAction("ThrowBomb");
        }

        /// <summary>
        /// Validates input, updates everything, and continues the game if the last attempt didn't end it.
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <returns>The updated game state to the View.</returns>
        public IActionResult ThrowBomb(string letter, string number, int id)
        {
            //_game = GetGameById(id);
            Location thisLocation = new Location { Letter = letter, Number = number };
            string result = CheckBombingResult(letter, number, id);
            ViewBag.BombingResult = result;
            ViewBag.Location = thisLocation;
            ViewBag.AmountOfSunkBoats = _game.CountSunkBoats();
            ViewBag.GridSize = SetGameBoardSize(_game.BoardSize);

            if (_game.AttemptsRemaining == 0 || _game.CountSunkBoats() == _game.AmountOfBoats)
                {
                 _game.IsOngoing = false;
                 return RedirectToAction("Endgame", _game);
                }
            else return View(_game);
        }

        /// <summary>
        /// Calculates the details to be shown on the post-game View.
        /// </summary>
        /// <returns></returns>
        public IActionResult EndGame()
        {
            ViewBag.Score = CalculateScore();
            ViewBag.AmountOfSunkBoats = _game.CountSunkBoats();
            return View(_game);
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
        private double CalculateScore()
        {
            double gridSize = _game.BoardSize;
            double fleetSize = _game.AmountOfBoats;
            double maxAttempts = _game.MaximumAttempts;

            return Math.Round((gridSize + fleetSize) * 1000 / maxAttempts);
        }

        /// <summary>
        /// Checks the given inputs and updates the game state.
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <returns>"Invalid attempt", "Miss :(", or "Hit!!!"</returns>
        private string CheckBombingResult(string letter, string number, int gameId)
        {
            Location thisLocation = new Location { Letter = letter, Number = number };


            if (letter is null && number is null) return "";
            else if (!_game.IsValidInput(letter, number)) return "Invalid attempt";
            else return ResultOfAttemptAsync(thisLocation, gameId).Result;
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
            return _context.Games.Where(g => g.Id == id).FirstOrDefault();

        }


        /// <summary>
        /// Pulls random coordinates from an API and assigns boats to them.
        /// </summary>
        /// <returns>The promise that there'll be boats assigned to the locations</returns>
        private async Task LoadBoatsAsync()
        {
            HttpClient httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://mgp32-api.azurewebsites.net");
            List<Task<HttpResponseMessage>> responses = new();

            // Fills the list with request-senders.
            for (int i = 0; i < _game.AmountOfBoats; i++)
            {
                responses.Add(httpClient.GetAsync($"randomlocation/get/{_game.BoardSize}"));
            }

            // once the list is filled, make the GET-requests all at once before continuing.
            foreach (Task<HttpResponseMessage> response in responses)
            {
                HttpResponseMessage responseMessage = await response;
                Location location = await responseMessage.Content.ReadFromJsonAsync<Location>();

                // This weeds out any duplicates by getting a new value for it.
                if (_game.HasAddedBoat(location) == false)
                {
                    do
                    {
                        Task<HttpResponseMessage> newResponse = httpClient.GetAsync($"randomlocation/get/{_game.BoardSize}");
                        HttpResponseMessage newResponseMessage = await newResponse;
                        location = await newResponseMessage.Content.ReadFromJsonAsync<Location>();

                    } while (_game.HasAddedBoat(location) == false);
                }
            }
        }


        /// <summary>
        /// Checks if the location hasn't been attempted before and logs the result if true.
        /// </summary>
        /// <param name="location"></param>
        /// <returns>The result of the bombing attempt.</returns>
        private async Task<string> ResultOfAttemptAsync(Location location, int gameId)
        {
            string result = "";
            bool isThereABoat = _game.IsThereABoat(location);

            if (_game.IsValidAttempt(location))
            {
                if (isThereABoat)
                {
                    result = "Hit!!!";
                    _game.SinkBoat(_game.GetBoatByLocation(location));
                    await SubmitGameLogAsync(location.Letter, location.Number, result, gameId);
                    return result;
                }
                else
                {
                    result = "Miss :(";
                    await SubmitGameLogAsync(location.Letter, location.Number, result, gameId);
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
        private async Task SubmitGameLogAsync(string letter, string number, string result, int gameId)
        {
            if (letter is not null && number is not null)
            {
                GameLog gamelog = new GameLog(gameId, _game.PlayerName, letter, number, result);
                _context.GameLogs.Add(gamelog);
                await _context.SaveChangesAsync();
            }
        }
    }
}
