using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TI_Devops_2026_IntroAzure.Entities;

namespace TI_Devops_2026_IntroAzure.Configurations
{
    public class ProductSeedConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            List<Product> products = [
                    new Product{Id = 1, Name = "Fender Flea Signature"},
                    new Product{Id = 2, Name = "Marcus Miller V10"},
                    new Product{Id = 3, Name = "Tambour des huns"},
                ];
            builder.HasData(products);
        }
    }
}
