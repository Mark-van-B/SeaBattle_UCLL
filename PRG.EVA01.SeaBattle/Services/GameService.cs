using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services.Interfaces;
using PRG.EVA01.SeaBattle.ViewModels.Games;

namespace PRG.EVA01.SeaBattle.Services
{
    public class GameService : IGameService
    {
        private readonly SeaBattleDbContext _context;

        public GameService(SeaBattleDbContext context)
        {
            _context = context;
        }

        public IEnumerable<IndexViewModel> GetGames() 
        {
            return _context.Games
                .Select(log => new IndexViewModel
                {
                    Id = log.Id,
                    Boats = log.Boats,
                    PlayerName = log.PlayerName,
                    StartedPlayingOn = log.StartedPlayingOn,
                    AttemptsRemaining = log.AttemptsRemaining,
                    IsOngoing = log.IsOngoing,
                    ClickLogger = log.ClickLogger,
                    BoardSize = log.BoardSize,
                    AmountOfBoats = log.AmountOfBoats,
                    MaximumAttempts = log.MaximumAttempts
                }).ToList();
        }
    }
}
