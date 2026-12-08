using Microsoft.EntityFrameworkCore;
using PR29.Classes.Database;
using PR29.Models;

namespace PR29.Context
{
    public class ShopContext : DbContext
    {
        public DbSet<Orders> Orders { get; set; }
        public DbSet<Products> Products { get; set; }
        public ShopContext()
        {
            Database.EnsureCreated();
            Orders.Load();
            Products.Load();
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(Config.connection, Config.version);
        }
    }
}
