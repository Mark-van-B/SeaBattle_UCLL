using PRG.EVA01.SeaBattle.Models;

namespace PRG.EVA01.SeaBattle.Services.Interfaces
{
    public interface IGameService
    {
        IEnumerable<Game> GetGames();
    }
}
