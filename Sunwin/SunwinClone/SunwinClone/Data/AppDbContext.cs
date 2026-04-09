using Microsoft.EntityFrameworkCore;
using SunwinClone.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Game> Games { get; set; }
    public DbSet<GameHistory> GameHistory { get; set; }
    public DbSet<GameConfig> GameConfig { get; set; }
    public DbSet<Jackpot> Jackpot { get; set; }
}