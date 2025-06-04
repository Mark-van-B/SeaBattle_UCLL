using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.ViewModels.GameLogs;

namespace PRG.EVA01.SeaBattle.Services.Interfaces
{
    public interface IGameLogService
    {
        IEnumerable<IndexViewModel> GetLogs();
        Task<GameLog> GetLog(int? Id);
        void RemoveLog(GameLog gameLog);
        Task<int> Save();


    }
}