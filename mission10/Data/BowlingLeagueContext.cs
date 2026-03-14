using Microsoft.EntityFrameworkCore;
using Mission10Backend.Models;

namespace Mission10Backend.Data
{
    // This class connects EF Core to the SQLite database
    public class BowlingLeagueContext : DbContext
    {
        public BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options)
            : base(options)
        {
        }

        public DbSet<Bowler> Bowlers { get; set; }
        public DbSet<Team> Teams { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Tell EF Core which table names to use
            modelBuilder.Entity<Bowler>().ToTable("Bowlers");
            modelBuilder.Entity<Team>().ToTable("Teams");

            // Primary keys
            modelBuilder.Entity<Bowler>().HasKey(b => b.BowlerID);
            modelBuilder.Entity<Team>().HasKey(t => t.TeamID);

            // Relationship: each bowler belongs to one team
            modelBuilder.Entity<Bowler>()
                .HasOne(b => b.Team)
                .WithMany(t => t.Bowlers)
                .HasForeignKey(b => b.TeamID);
        }
    }
}