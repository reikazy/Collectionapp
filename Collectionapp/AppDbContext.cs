using CollectionApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CollectionApp.Services
{
    public class AppDbContext : DbContext
    {
        public DbSet<CollectionItem> Items { get; set; }
        public DbSet<Coin> Coins { get; set; }
        public DbSet<Stamp> Stamps { get; set; }
        public DbSet<Antique> Antiques { get; set; }
        public DbSet<ItemStatus> Statuses { get; set; }
        public DbSet<StorageLocation> StorageLocations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(AppContext.BaseDirectory, "collection.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CollectionItem>()
                .HasDiscriminator<string>("ItemType")
                .HasValue<Coin>("Coin")
                .HasValue<Stamp>("Stamp")
                .HasValue<Antique>("Antique");

            modelBuilder.Entity<CollectionItem>()
                .HasOne(i => i.Status)
                .WithMany()
                .HasForeignKey(i => i.StatusId);

            modelBuilder.Entity<CollectionItem>()
                .HasOne(i => i.StorageLocation)
                .WithMany()
                .HasForeignKey(i => i.StorageLocationId);
        }
    }
}
