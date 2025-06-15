using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.ViewModels.Seabattle;

namespace PRG.EVA01.SeaBattle.Services.Interfaces
{
    public interface ISeaBattleService
    {
        double CalculateScore(Game game);
        string CheckBombingResult(Game game, string letter, string number);
        Task<bool> AreThereExistingGamesAsync();
        Task<ResultOfContinueGame> ContinueGameAsync(int id);
        Task<Game> CreateNewGameAsync(NewGameViewModel model);
        Task<EndGameViewModel> GetEndGameViewModelAsync(int id);
        Task<Game> GetGameByIdAsync(int id);
        Task LoadBoatsAsync(Game game);
        Task<ThrowBombViewModel> ProcessThrownBombAsync(int gameID, string letter, string number);
        Task<string> ResultOfAttemptAsync(Location location, Game game);
        Task SaveGameIntoDbAsync(Game game);
        string SetGameBoardSize(int size);
        Task SubmitGameLogAsync(string letter, string number, string result, Game game);
    }
}
