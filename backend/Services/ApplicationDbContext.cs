using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services {
    public class ApplicationDbContext : DbContext {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}

        public DbSet<Player> Players => Set<Player>();
        public DbSet<ChampionStats> ChampionStats => Set<ChampionStats>();
        public DbSet<LeagueMatch> LeagueMatches => Set<LeagueMatch>();
        public DbSet<LpSnapshot> LpSnapshots => Set<LpSnapshot>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Favorite> Favorites => Set<Favorite>();
        public DbSet<Race> Races => Set<Race>();
        public DbSet<RacePlayer> RacePlayers => Set<RacePlayer>();
        
        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Player>(entity => {
                entity.Property(p => p.Puuid).HasMaxLength(78).IsRequired();
                entity.Property(p => p.GameName).HasMaxLength(16).IsRequired(); 
                entity.Property(p => p.TagLine).HasMaxLength(5).IsRequired();
                entity.Property(p => p.Region).HasMaxLength(20).IsRequired(); // ?

                entity.HasIndex(p => p.Puuid).IsUnique();

                entity.HasIndex(p => new { p.GameName, p.TagLine, p.Region });
            });

            modelBuilder.Entity<ChampionStats>(entity => {
                entity.HasIndex(cs => new { cs.PlayerId, cs.ChampionId, cs.QueueId }).IsUnique();
            });

            modelBuilder.Entity<LeagueMatch>(entity => {
                entity.Property(lm => lm.MatchId).HasMaxLength(30).IsRequired(); // ?
                entity.Property(lm => lm.Role).HasMaxLength(10);

                entity.HasIndex(lm => new { lm.PlayerId, lm.MatchId }).IsUnique();
                entity.HasIndex(lm => new { lm.PlayerId, lm.MatchEndTimestamp });
                entity.HasIndex(lm => new { lm.PlayerId, lm.QueueId });
            });

            modelBuilder.Entity<LpSnapshot>(entity => {
                entity.Property(s => s.QueueType).HasMaxLength(30).IsRequired(); // ?
                entity.Property(s => s.Tier).HasMaxLength(15); // ?
                entity.Property(s => s.Rank).HasMaxLength(5);

                entity.HasIndex(s => new { s.PlayerId, s.QueueType, s.TakenAt });
            });

            modelBuilder.Entity<RacePlayer>().HasKey(rp => new { rp.RaceId, rp.PlayerId });
            modelBuilder.Entity<Favorite>().HasIndex(f => new { f.UserId, f.PlayerId }).IsUnique();
        }

    }
}