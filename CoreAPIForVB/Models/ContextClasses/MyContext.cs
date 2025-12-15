using CoreAPIForVB.Models.Entities;
using Microsoft.EntityFrameworkCore;
using CoreAPIForVB.Extensions;
using CoreAPIForVB.CustomTools;
using CoreAPIForVB.Models.Configurations;

namespace CoreAPIForVB.Models.ContextClasses
{
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions<MyContext> opt) : base(opt)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            modelBuilder.Seed(); //Extension metot ile kullanım
            //DataSeedStructure.AddCategories(modelBuilder); //normal static class ile kullanım
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

    }
}
