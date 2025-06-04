using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services.Interfaces;

namespace PRG.EVA01.SeaBattle.Services
{
    public class GameService : IGameService
    {
        private readonly SeaBattleDbContext _context;

        public GameService(SeaBattleDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Game> GetGames() 
        {
            return _context.Games;
        }
    }
}
