using Microsoft.CodeAnalysis;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services.Interfaces;
using PRG.EVA01.SeaBattle.ViewModels.Locations;
using Location = PRG.EVA01.SeaBattle.Models.Location;

namespace PRG.EVA01.SeaBattle.Services
{
    public class LocationService : ILocationService
    {
        private readonly SeaBattleDbContext _context;

        public LocationService(SeaBattleDbContext context)
        {
            _context = context;
        }

        public IEnumerable<LocationViewModel> GetLocations()
        {
            return _context.Locations.Select(log => new LocationViewModel
            {
                Id = log.Id,
                Letter = log.Letter,
                Number = log.Number
            }

            );
        }


    }


}