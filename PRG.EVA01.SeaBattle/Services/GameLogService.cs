using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services.Interfaces;

namespace PRG.EVA01.SeaBattle.Services
{
    public class GameLogService : IGameLogService
    {
        private readonly SeaBattleDbContext _context;

        public GameLogService( SeaBattleDbContext context)
        {
            _context = context;
        }
    }
}
