using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PRG.EVA01.SeaBattle.Services
{
    public class BoatsService : IBoatsService
    {
        private readonly SeaBattleDbContext _context;

        public BoatsService(SeaBattleDbContext context)
        {
            _context = context;
        }
        public async Task<Boat> GetBoatByIdAsync(int id)
        {
            return await _context.Boats.FindAsync(id);
        }
        public async Task<List<Boat>> GetBoatsAsync()
        {
            return await _context.Boats
                .Include(b => b.Location)  // Include related Location data
                .ToListAsync();
        }
        public async void DeleteBoatByIdAsync(int id)
        {
            _context.Boats.Remove(await GetBoatByIdAsync(id));
            await _context.SaveChangesAsync();
        }
        public async void UpdateBoatAsync(Boat boat)
        {
            if (boat == null)
            {
                throw new ArgumentNullException(nameof(boat), "Boat cannot be null.");
            }
            _context.Boats.Update(boat);
            await _context.SaveChangesAsync();
        }
    }
}
