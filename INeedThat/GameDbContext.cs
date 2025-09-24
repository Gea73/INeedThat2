using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace INeedThat
{


    public class GameDbContext : DbContext
    {
        // A DbSet represents a table in your database
        public DbSet<Player> Players { get; set; }
        public DbSet<Crew> CrewMembers { get; set; }
        public DbSet<Gun> Guns { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Hood> Hoods { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // This is your connection string. Replace with your actual database details.
            var connectionString = "Host=localhost;Port=5432;Username=postgres;Password=12345;Database = INeedThat";
            optionsBuilder.UseNpgsql(connectionString);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Crew>()
     .HasOne(c => c.GunEquip)
     .WithOne(g => g.UsedBy)
     .HasForeignKey<Crew>(c => c.GunEquipId);

            modelBuilder.Entity<Crew>()
     .HasOne(c => c.Location)
     .WithMany(h => h.CrewInHood)
     .HasForeignKey(c => c.HoodLocationId)
     .IsRequired(false);


            modelBuilder.Entity<Hood>(entity =>
            {
                entity.HasOne(h => h.AdjTop)
                      .WithMany()
                      .HasForeignKey(h => h.AdjTopId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(h => h.AdjBot)
                      .WithMany()
                      .HasForeignKey(h => h.AdjBotId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(h => h.AdjRig)
                      .WithMany()
                      .HasForeignKey(h => h.AdjRigId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(h => h.AdjLef)
                      .WithMany()
                      .HasForeignKey(h => h.AdjLefId)
                      .OnDelete(DeleteBehavior.Restrict);


            });
        }
    }
}
