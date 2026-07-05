using CleanArchMvc.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchMvc.Infra.Data.EntitiesConfiguration
{
    public class ProductsConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(100).IsRequired();

            builder.Property(x => x.Price).HasPrecision(10, 2);

            builder
                .HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId);

            builder.HasData(
                new Product(1, "Caderno", "Caderno espiral 200 folhas", 15.90m, 50, "caderno.jpg") { CategoryId = 1 },
                new Product(2, "Lápis", "Lápis preto HB n°2", 2.50m, 200, "lapis.jpg") { CategoryId = 1 },
                new Product(3, "Borracha", "Borracha branca", 3.00m, 150, "borracha.jpg") { CategoryId = 1 },
                new Product(4, "Fone Bluetooth", "Fone sem fio com cancelamento de ruído", 89.90m, 30, "fone.jpg") { CategoryId = 2 },
                new Product(5, "Mouse óptico", "Mouse USB com fio 1600DPI", 35.50m, 40, "mouse.jpg") { CategoryId = 2 },
                new Product(6, "Teclado Mecânico", "Teclado RGB switch blue", 199.90m, 20, "teclado.jpg") { CategoryId = 2 },
                new Product(7, "Caneta Azul", "Caneta esferográfica azul", 1.50m, 300, "caneta.jpg") { CategoryId = 1 },
                new Product(8, "Monitor 24\"", "Monitor LED Full HD 60Hz", 699.99m, 15, "monitor.jpg") { CategoryId = 2 }
            );
        }
    }
}
