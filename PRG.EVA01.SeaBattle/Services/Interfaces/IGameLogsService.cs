using PRG.EVA01.SeaBattle.Models;

namespace PRG.EVA01.SeaBattle.Services.Interfaces
{
    public interface IGameLogsService
    {
        IEnumerable<GameLog> GetLogs();
        Task<GameLog> GetLog(int? Id);
        void RemoveLog(GameLog gameLog);
        Task<int> Save();


    }
}