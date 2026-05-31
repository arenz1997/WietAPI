using Microsoft.EntityFrameworkCore;
using WietAPI.Models;
using WietAPI.Models.StoredProcedureResults;

namespace WietAPI.Data
{
    public class WietApiDbContext : DbContext
    {
        public WietApiDbContext(DbContextOptions<WietApiDbContext> options) : base(options)
        {
        }

        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<Restaurant> Restaurants => Set<Restaurant>();
        public DbSet<Player> Players => Set<Player>();

        public DbSet<RestaurantSpResult> RestaurantSpResults => Set<RestaurantSpResult>();
        public DbSet<PlayerSpResult> PlayerSpResults => Set<PlayerSpResult>();
        public DbSet<RelationshipSpResult> RelationshipSpResults => Set<RelationshipSpResult>();
        public DbSet<PlayerRestaurantSpResult> PlayerRestaurantSpResults => Set<PlayerRestaurantSpResult>();
        public DbSet<RestaurantMembershipCountSpResult> RestaurantMembershipCountSpResults => Set<RestaurantMembershipCountSpResult>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Address>().ToTable("Addresses").HasKey(x => x.Id);
            modelBuilder.Entity<Restaurant>().ToTable("Restaurants").HasKey(x => x.Id);
            modelBuilder.Entity<Player>().ToTable("Players").HasKey(x => x.Id);

            modelBuilder.Entity<RestaurantSpResult>().HasNoKey();
            modelBuilder.Entity<PlayerSpResult>().HasNoKey();
            modelBuilder.Entity<RelationshipSpResult>().HasNoKey();
            modelBuilder.Entity<PlayerRestaurantSpResult>().HasNoKey();
            modelBuilder.Entity<RestaurantMembershipCountSpResult>().HasNoKey();
        }
    }
}
