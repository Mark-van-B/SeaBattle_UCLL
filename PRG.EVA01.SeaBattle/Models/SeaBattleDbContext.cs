using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PRG.EVA01.SeaBattle.Models;
using PRG.EVA01.SeaBattle.ViewModels.Locations;

namespace PRG.EVA01.SeaBattle.Models;

public partial class SeaBattleDbContext : DbContext
{
    public SeaBattleDbContext()
    {
    }

    public SeaBattleDbContext(DbContextOptions<SeaBattleDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=PRG.Seabattle;Integrated security=true;TrustServerCertificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("Tbl");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    public DbSet<PRG.EVA01.SeaBattle.Models.Boat> Boats { get; set; } = default!;
    public DbSet<PRG.EVA01.SeaBattle.Models.Location> Locations { get; set; } = default!;
    public DbSet<PRG.EVA01.SeaBattle.Models.Game> Games { get; set; } = default!;
    public DbSet<PRG.EVA01.SeaBattle.Models.GameLog> GameLogs { get; set; } = default!;

public DbSet<PRG.EVA01.SeaBattle.ViewModels.Locations.LocationViewModel> LocationViewModel { get; set; } = default!;
}

   
   
