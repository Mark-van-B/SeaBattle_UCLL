using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services.Interfaces;
using PRG.EVA01.SeaBattle.ViewModels.GameLogs;

namespace PRG.EVA01.SeaBattle.Services
{
    public class GameLogService : IGameLogService
    {
        private readonly SeaBattleDbContext _context;

        public GameLogService(SeaBattleDbContext context)
        {
            _context = context;
        }
        public IEnumerable<IndexViewModel> GetLogs()
        {
            return _context.GameLogs
                .Select(log => new IndexViewModel
                {
                    Id= log.Id,
                    GameId = log.GameId,
                    Game = log.Game,
                    PlayerName = log.PlayerName,
                    LocationLetter = log.LocationLetter,
                    LocationNumber = log.LocationNumber,
                    Result = log.Result,
                    CreatedOn = log.CreatedOn    
                }).ToList();

        }
        public async Task<GameLog> GetLog(int? Id)
        {
            return await _context.GameLogs.FirstOrDefaultAsync(m => m.Id == Id);
        }
        public void RemoveLog(GameLog gameLog)
        {
            _context.GameLogs.Remove(gameLog);
        }
        public async Task<int> Save()
        {
            return await _context.SaveChangesAsync();
        }
    }
}