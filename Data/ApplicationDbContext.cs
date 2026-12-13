using Mergance.Models;
using Microsoft.EntityFrameworkCore;

namespace Mergance.Data
{
    public class ApplicationDbContext :DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
             base(options)
        { }
        public DbSet<Company> Companies { get; set;  }
        public DbSet<News> News { get; set; }
        public DbSet<Deal> Deals { get; set; }
        public DbSet<DealCompany> DealCompanies { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Company>()
                .Property(c => c.Revenue)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Company>()
                .Property(c => c.Profit)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Company>()
                .Property(c => c.Debt)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Company>()
                .Property(c => c.Cash)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Company>()
                .Property(c => c.GrowthRate)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Company>()
                .Property(c => c.ProfitMargin)
                .HasPrecision(5, 2);
        }
    }
}
