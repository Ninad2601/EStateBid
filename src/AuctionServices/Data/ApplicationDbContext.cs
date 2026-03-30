using AuctionServices.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuctionServices.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Auction> Auctions { get; set; }
        public DbSet<Property> Properties { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Auction>()
                .HasOne(a => a.Property)
                .WithOne(p => p.Auction)
                .HasForeignKey<Property>(p => p.AuctionId);
        }
    }
}