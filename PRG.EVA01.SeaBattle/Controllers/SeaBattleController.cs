using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PRG.EVA01.SeaBattle.Models;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace PRG.EVA01.SeaBattle.Controllers
{
    public class SeaBattleController : Controller
    {
        private static Game _game;
        //private static bool[,,] _clickLogger;
        private readonly SeaBattleDbContext _context;

        public SeaBattleController(SeaBattleDbContext context)
        {
            _context = context;
        }


        //
        // public IActionResults
        //

        /// <summary>
        /// The game's main menu.
        /// </summary>
        /// <returns>A View with the game as Model.</returns>
        public IActionResult Index()
        {
            if(_game is null) ViewBag.NewGame = true;
            return View(_game);
        }

        /// <summary>
        /// Allows the creation of a new game through presenting the form with game settings.
        /// </summary>
        /// <returns></returns>
        public IActionResult NewGame()
        {
            // This makes the game setup form reappear in SeaBattle/Index.cshtml. If the StartNewGame() is called upon, only then will a new game start! 
            ViewBag.NewGame = true;
            return View("Index", _game);
        }

        /// <summary>
        /// Resets the controller's parameters, and makes new ones according to the inputs from the New Game form.
        /// </summary>
        /// <param name="game"></param>
        /// <returns>The View of the new game itself.</returns>
        [HttpPost]
        public async Task<IActionResult> StartNewGame(Game game)
        {
            _game = new(game.PlayerName, game.BoardSize, game.AmountOfBoats, game.MaximumAttempts);
            //_clickLogger = new bool[_game.BoardSize, _game.BoardSize, 2];

            await LoadBoats();   
            _game.Boats.Sort(); // See Models/Boat.cs and https://stackoverflow.com/a/14161210

            // CreateGameLog(_game);
            return RedirectToAction("ThrowBomb");
        }

        /// <summary>
        /// Lets the player continue the existing game.
        /// </summary>
        /// <returns>A ThrowBomb() action without parameters.</returns>
        public IActionResult ContinueGame()
        {
            return RedirectToAction("ThrowBomb");
        }

        /// <summary>
        /// Validates input, updates everything, and continues the game if the last attempt didn't end it.
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <returns>The updated game state to the View.</returns>
        public IActionResult ThrowBomb(string letter, string number)
        {
            Location thisLocation = new Location { Letter = letter, Number = number };

            ViewBag.BombingResult = CheckBombingResult(letter, number);
            ViewBag.Location = thisLocation;
            ViewBag.AmountOfSunkBoats = _game.CountSunkBoats();
            //ViewBag.Clicklogger = _clickLogger;
            ViewBag.GridSize = SetGameBoardSize(_game.BoardSize);

            //UpdateGameLog();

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
        // private methods:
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
        /// Checks the given coordinates to check for a hit, and updates the _clickLogger
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <returns>"Invalid attempt", "Miss :(", or "Hit!!!"</returns>
        private string CheckBombingResult(string letter, string number)
        {
            Location thisLocation = new Location { Letter = letter, Number = number };


            if (letter is null && number is null) return "";
            else if (_game.InputChecker(letter, number) == false) return "Invalid attempt";
            else if (_game.CheckLocationForBoats(thisLocation) == false)
            {
                _game.UpdateClickLogger_And_RemainingAttempts(thisLocation, false);
                return "Miss :(";
            }
            else
            {
                _game.UpdateClickLogger_And_RemainingAttempts(thisLocation, true);
                _game.SinkBoat(_game.GetBoatByLocation(thisLocation));
                return "Hit!!!";
            }
        }

        /// <summary>
        /// Pulls random coordinates from an API and assigns boats to them.
        /// </summary>
        /// <returns>The promise that there'll be boats assigned to the locations</returns>
        private async Task LoadBoats()
        {
            HttpClient httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://mgp32-api.azurewebsites.net");
            List<Task<HttpResponseMessage>> responses = new();

            // Fills the list with requests.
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
                if (await _game.AddBoatAsync(location) == false)
                {
                    do
                    {
                        Task<HttpResponseMessage> newResponse = httpClient.GetAsync($"randomlocation/get/{_game.BoardSize}");
                        HttpResponseMessage newResponseMessage = await newResponse;
                        location = await newResponseMessage.Content.ReadFromJsonAsync<Location>();

                    } while (await _game.AddBoatAsync(location) == false);
                }
            }
        }

        /// <summary>
        /// Fills a string with boardSize amounts of "auto ", to render the right amount of columns.
        /// </summary>
        /// <param name="boardSize"></param>
        /// <returns>A string containing the right amount of "auto ".</returns>
        private string SetGameBoardSize(int boardSize)
        {
            string size = "";
            for (int i = 0; i < boardSize; i++)
            {
                size += "auto ";
            }

            return size;
        }

        /// <summary>
        /// Keeps track of which GameBoard buttons have been clicked, and whether there was a boat there. Also adjusts AttemptsRemaining if (bool[X,Y,0] == false).
        /// </summary>
        /// <param name="thisLocation">The location tied to to the pressed button.</param>
        /// <param name="hitOrMiss"></param>
        //private void UpdateClickLogger_And_RemainingAttempts(Location thisLocation, bool hitOrMiss)
        //{
        //    char letterToChar = Convert.ToChar(thisLocation.Letter);
        //    int letterToInt = letterToChar - 65; 
        //    int numberToInt = int.Parse(thisLocation.Number)-1; // No safety installed because this happens after InputChecker().

        //    if (!_game.ClickLogger[letterToInt, numberToInt, 0]) _game.AttemptsRemaining--; //If this boolean is false, then the attempt was valid!

        //    _game.ClickLogger[letterToInt, numberToInt, 0] = true; // constant because the button got clicked.
        //    _game.ClickLogger[letterToInt, numberToInt, 1] = hitOrMiss; // variable because it may or may not be a hit.
        //}
    }
}
