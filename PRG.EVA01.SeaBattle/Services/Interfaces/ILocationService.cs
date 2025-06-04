using Microsoft.CodeAnalysis;
using Location = PRG.EVA01.SeaBattle.Models.Location;
namespace PRG.EVA01.SeaBattle.Services.Interfaces
{
    public interface ILocationService
    {
        IEnumerable<Location> GetLocations();
    }
}