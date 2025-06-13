using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using PRG.EVA01.SeaBattle.ViewModels.Boats;

namespace PRG.EVA01.SeaBattle.Services
{
    public class BoatService : IBoatService
    {
        private readonly SeaBattleDbContext _context;

        public BoatService(SeaBattleDbContext context)
        {
            _context = context;
        }
        public async Task<List<IndexViewModel>> GetBoatsAsync()
        {
            return await _context.Boats.Select(x => new IndexViewModel
            {
                Id = x.Id,
                Location = x.Location,
                GameId = x.GameId,
                LocationId = x.LocationId,
                Status = x.Status
            }).ToListAsync();


            //.Include(b => b.Location)  // Include related Location data
            //.ToListAsync();
        }
        
        
    }
}
