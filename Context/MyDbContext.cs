using Microsoft.EntityFrameworkCore;
using TI_Devops_2026_IntroAzure.Entities;

namespace TI_Devops_2026_IntroAzure.Context
{
    public class MyDbContext(DbContextOptions<MyDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyDbContext).Assembly);
        }
    }
}
