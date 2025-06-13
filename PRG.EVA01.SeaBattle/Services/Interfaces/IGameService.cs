using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.ViewModels.Games;

namespace PRG.EVA01.SeaBattle.Services.Interfaces
{
    public interface IGameService
    {
        IEnumerable<IndexViewModel> GetGames();
    }
}
