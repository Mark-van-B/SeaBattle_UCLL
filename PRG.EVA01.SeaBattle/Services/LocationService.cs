using Microsoft.CodeAnalysis;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services.Interfaces;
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

        public IEnumerable<Location> GetLocations()
        {
            return _context.Locations;
        }


    }


}