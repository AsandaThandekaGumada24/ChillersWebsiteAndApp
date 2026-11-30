using Microsoft.EntityFrameworkCore;
using chillersWebsite.Models;

namespace chillersWebsite.DAL
{
    public class ChillerDbContext : DbContext
    {
        public ChillerDbContext(DbContextOptions options) : base(options)
        {

        }

        // The DbSets live HERE directly inside the context!
        public DbSet<Owner> tblOwner { get; set; }
        public DbSet<Chillers> tblChillers { get; set; }
        public DbSet<Investor> tblInvestors { get; set; }
        public DbSet<Store> tblStore { get; set; }
        public DbSet<Product> tblProducts { get; set; }
        public DbSet<Order> tblOrders { get; set; }
        public DbSet<Item> tbltems { get; set; }
        public DbSet<VwSuperAdminMasterSales> SuperAdminMasterSales { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 2. Tell EF Core this is a keyless Database View
            modelBuilder.Entity<VwSuperAdminMasterSales>(entity =>
            {
                entity.HasNoKey(); // Views usually don't have a Primary Key
                entity.ToView("vw_SuperAdminMasterSales"); // Matches exact SQL View name
            });
        }
    }
}
