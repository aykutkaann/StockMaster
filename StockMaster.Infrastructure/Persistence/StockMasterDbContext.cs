using Microsoft.EntityFrameworkCore;
using StockMaster.Domain.Entities;
using System.Reflection;
namespace StockMaster.Infrastructure.Persistence
{
    public class StockMasterDbContext : DbContext
    {
        public StockMasterDbContext(DbContextOptions<StockMasterDbContext> options) : base(options)
        {

        }


        public DbSet<Asset> Assets { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<AssetAssignment> AssetAssignments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }

    }
}
