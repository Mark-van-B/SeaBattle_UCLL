using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services.Interfaces;

namespace PRG.EVA01.SeaBattle.Services
{
    public class GameLogsService : IGameLogsService
    {
        private readonly SeaBattleDbContext _context;

        public GameLogsService(SeaBattleDbContext context)
        {
            _context = context;
        }
        public IEnumerable<GameLog> GetLogs()
        {
            return _context.GameLogs;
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