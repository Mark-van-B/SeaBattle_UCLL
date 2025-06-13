using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.ViewModels.Boats;

namespace PRG.EVA01.SeaBattle.Services.Interfaces
{
    public interface IBoatService
    {
        
        Task<List<IndexViewModel>> GetBoatsAsync();
       

    }
}
