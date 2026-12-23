using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;
using SatisPazarlama_Tahmin.Entities;

namespace SatisPazarlama_Tahmin.Context
{
    public class BigDataOrdersDbContext:DbContext
    {
        public BigDataOrdersDbContext(DbContextOptions<BigDataOrdersDbContext>options) :base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Review> Reviews { get; set; }
       
    }
}
