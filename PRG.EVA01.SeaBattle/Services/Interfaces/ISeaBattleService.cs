using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.ViewModels.Seabattle;

namespace PRG.EVA01.SeaBattle.Services.Interfaces
{
    public interface ISeaBattleService
    {
        Task<bool> CheckForExistingGames();
        Task<Game> CreateNewGameAsync(NewGameViewModel model);
        Task SaveGameIntoDbAsync(Game game);
        Task<ContinueGameResult> ContinueGameAsync(int id);
        Task<ThrowBombViewModel> ProcessThrownBombAsync(int gameID, string letter, string number);
        string SetGameBoardSize(int size);
        string CheckBombingResult(Game game, string letter, string number);
        Task<string> ResultOfAttemptAsync(Location location, Game game);
        Task SubmitGameLogAsync(string letter, string number, string result, Game game);
        Task<EndGameViewModel> GetEndGameViewModelAsync(int id);
        Task<Game> GetGameByIdAsync(int id);
        double CalculateScore(Game game);
    }
}
