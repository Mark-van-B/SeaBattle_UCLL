using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services.Interfaces;
using PRG.EVA01.SeaBattle.ViewModels.Seabattle;

namespace PRG.EVA01.SeaBattle.Services
{
    public class SeaBattleService : ISeaBattleService
    {
        private readonly SeaBattleDbContext _context;
        public SeaBattleService(SeaBattleDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Holds and employs the custom scoring formula.
        /// </summary>
        /// <returns>The player score.</returns>
        public double CalculateScore(Game game)
        {
            double gridSize = game.BoardSize;
            double fleetSize = game.AmountOfBoats;
            double maxAttempts = game.MaximumAttempts;

            // This is a placeholder formula, there's currently no leaderboard anyway.
            return Math.Round((gridSize + fleetSize) * 1000 / maxAttempts);
        }


        /// <summary>
        /// Checks the given inputs and updates the game state.
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <returns>"Invalid attempt", "Miss :(", or "Hit!!!"</returns>
        public string CheckBombingResult(Game game, string letter, string number)
        {
            Location thisLocation = new Location { Letter = letter, Number = number };


            if (letter is null && number is null) return "";
            else if (!game.IsValidInput(letter, number)) return "Invalid attempt";
            else return ResultOfAttemptAsync(thisLocation, game).Result;
        }

        public async Task<bool> AreThereExistingGamesAsync()
        {
            return await _context.Games.AnyAsync();
            
        }
        
        public async Task<ResultOfContinueGame> ContinueGameAsync(int id)
        {
            var result = new ResultOfContinueGame();
            Game game = await _context.Games.FindAsync(id);

            if (game is null)
            {
                result.ModelErrors.Add("id", $"No game found with ID {id}");
            }
            else if (!game.IsOngoing)
            {
                result.ModelErrors.Add("id", $"Game with ID {id} has already ended");
                return result;
            }
            result.Game = game;
            return result;
        }

        public async Task<Game> CreateNewGameAsync(NewGameViewModel model)
        {
            var game = new Game(model.PlayerName, model.BoardSize, model.AmountOfBoats, model.MaximumAttempts);
            await LoadBoatsAsync(game);

            // I like my lists sorted, also looks clean in the Cheat Sheet!
            game.Boats = game.Boats
                .OrderBy(boat => boat.Location.Letter)
                .ThenBy(Boat => Boat.Location.Number)
                .ToList();

            foreach (var Boat in game.Boats)
            {
                _context.Entry(Boat).State = EntityState.Added;
            }
            await SaveGameIntoDbAsync(game);

            return game;
        }

        public async Task<EndGameViewModel> GetEndGameViewModelAsync(int id)
        {
            var game = await GetGameByIdAsync(id);

            if (game is null) return null;

            double score = CalculateScore(game);
            return new EndGameViewModel
            {
                PlayerName = game.PlayerName,
                AmountOfBoats = game.AmountOfBoats,
                AmountOfSunkBoats = game.CountSunkBoats(),
                Score = score
            };
        }

        public async Task<Game> GetGameByIdAsync(int id)
        {
            return _context.Games
                .Include(g => g.Boats)
                .Include(g => g.ClickLogger)
                .FirstOrDefault(g => g.Id == id);
        }

        /// <summary>
        /// Pulls random coordinates from an API and assigns boats to them.
        /// </summary>
        /// <returns>The promise that there'll be boats assigned to the locations</returns>
        public async Task LoadBoatsAsync(Game game)
        {
            HttpClient httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://mgp32-api.azurewebsites.net");
            List<Task<HttpResponseMessage>> responses = new();

            // Fills the list with request-senders.
            for (int i = 0; i < game.AmountOfBoats; i++)
            {
                responses.Add(httpClient.GetAsync($"randomlocation/get/{game.BoardSize}"));
            }

            // once the list is filled, make the GET-requests all at once before continuing.
            foreach (Task<HttpResponseMessage> response in responses)
            {
                HttpResponseMessage responseMessage = await response;
                Location location = await responseMessage.Content.ReadFromJsonAsync<Location>();

                // This weeds out any duplicates by getting a new value for it.
                if (game.HasAddedBoat(location) == false)
                {
                    do
                    {
                        Task<HttpResponseMessage> newResponse = httpClient.GetAsync($"randomlocation/get/{game.BoardSize}");
                        HttpResponseMessage newResponseMessage = await newResponse;
                        location = await newResponseMessage.Content.ReadFromJsonAsync<Location>();

                    } while (game.HasAddedBoat(location) == false);
                }
            }
        }

        /// <summary>
        /// Takes the user-selected Location and associated game, checks the result, checks whether the game is over, and updates/saves the game accordingly.
        /// </summary>
        public async Task<ThrowBombViewModel> ProcessThrownBombAsync(int id, string letter, string number)
        {
            Location thisLocation = new Location { Letter = letter, Number = number };
            Game game = await _context.Games
                        .Include(g => g.Boats)
                            .ThenInclude(g => g.Location)
                        .Include(g => g.ClickLogger)
                        .FirstOrDefaultAsync(g => g.Id == id);

            if (game is null) return null;
            string result = CheckBombingResult(game, letter, number);


            if (game.AttemptsRemaining == 0 || game.CountSunkBoats() == game.AmountOfBoats)
            {
                game.IsOngoing = false;
                await _context.SaveChangesAsync();
            }
            return new ThrowBombViewModel
            {
                Game = game,
                BombingResult = result,
                Location = thisLocation,
                AmountOfSunkBoats = game.CountSunkBoats(),
                BoardSize = SetGameBoardSize(game.BoardSize)
            };

        }



        /// <summary>
        /// Checks if the location hasn't been attempted before and logs the result if true.
        /// </summary>
        /// <param name="location"></param>
        /// <returns>The result of the bombing attempt.</returns>
        public async Task<string> ResultOfAttemptAsync(Location location, Game game)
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
        public async Task SaveGameIntoDbAsync(Game game)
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
        public string SetGameBoardSize(int boardSize)
        {
            return $"repeat({boardSize}, auto)";
        }

        /// <summary>
        /// Gather the parameters into a new gamelog entry, and add it to the database.
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public async Task SubmitGameLogAsync(string letter, string number, string result, Game game)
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
