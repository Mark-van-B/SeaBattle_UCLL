using Microsoft.CodeAnalysis;
using PRG.EVA01.SeaBattle.ViewModels.Locations;
using Location = PRG.EVA01.SeaBattle.Models.Location;
namespace PRG.EVA01.SeaBattle.Services.Interfaces
{
    public interface ILocationService
    {
        IEnumerable<LocationViewModel> GetLocations();
    }
}