using PRG.EVA01.SeaBattle.Models;

namespace PRG.EVA01.SeaBattle.Services.Interfaces
{
    public interface IBoatsService
    {
        Task<Boat> GetBoatByIdAsync(int id);
        Task<List<Boat>> GetBoatsAsync();
        void DeleteBoatByIdAsync(int id);
        void UpdateBoatAsync(Boat boat);

    }
}
