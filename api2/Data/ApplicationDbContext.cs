using api2.Models;
using Microsoft.EntityFrameworkCore;

namespace api2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Product> products { get; set; }
        public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.; Database=api12;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
