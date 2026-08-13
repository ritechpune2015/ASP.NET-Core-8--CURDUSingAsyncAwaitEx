using Microsoft.EntityFrameworkCore;

namespace CURDUSingAsyncAwaitEx.Models
{
    public class CompanyContext:DbContext
    {
        public CompanyContext(DbContextOptions<CompanyContext> options) : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                 new Product() {
                  ProductID=1,
                  ProductName="Mouse",
                  MfgName="Intex",
                  Price=450
                 }
                );
        }

        public DbSet<Product> Products { get; set; }
    }
}
