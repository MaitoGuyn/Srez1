using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Srez1.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Srez1.Connection
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<Database>
    {
        public Database CreateDbContext(string[] args)
        {
            var optgiionsBuilder = new DbContextOptionsBuilder<Database>();
            optgiionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=SrezNumOne;Username=postgres;Password=SSK_NB1415!!myr?");

            return new Database(optgiionsBuilder.Options);
        }
    }
    public class Database : DbContext
    {
        public Database() { }
        public Database(DbContextOptions<Database> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=SrezNumOne;Username=postgres;Password=SSK_NB1415!!myr?");

        public DbSet<Employer> Employer { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Bid> Bids { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<MaterialType> MaterialTypes { get; set; }
        public DbSet<MatrialsSupplier> MatrialsSuppliers { get; set; }
        public DbSet<Partner> Partner { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<SupplierType> SupplierTypes { get; set; }
        public DbSet<UnitsOfMeasurement> UnitsOfMeasurement { get; set; }
    }
}
