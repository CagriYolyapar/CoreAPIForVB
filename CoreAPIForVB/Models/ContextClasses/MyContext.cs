using CoreAPIForVB.Models.Entities;
using Microsoft.EntityFrameworkCore;
using CoreAPIForVB.Extensions;
using CoreAPIForVB.CustomTools;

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
            modelBuilder.Seed(); //Extension metot ile kullanım
            //DataSeedStructure.AddCategories(modelBuilder); //normal static class ile kullanım
        }

        public DbSet<Category> Categories { get; set; }
    }
}
