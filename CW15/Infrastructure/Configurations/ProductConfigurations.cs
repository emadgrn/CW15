using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CW15.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CW15.Infrastructure.Configurations
{
    public class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasData(
                new Product { Id = 1, Name = "iPhone 14", Price = 1200, Color = "Black", Brand = "Apple", Stock = 10, CategoryId = 1 },
                new Product { Id = 2, Name = "Galaxy S23", Price = 1100, Color = "White", Brand = "Samsung", Stock = 8, CategoryId = 1 },
                new Product { Id = 3, Name = "T-shirt", Price = 25, Color = "Blue", Brand = "Zara", Stock = 50, CategoryId = 2 },
                new Product { Id = 4, Name = "Jeans", Price = 40, Color = "Black", Brand = "Levis", Stock = 30, CategoryId = 2 },
                new Product { Id = 5, Name = "Microwave", Price = 300, Color = "Silver", Brand = "LG", Stock = 12, CategoryId = 3 },
                new Product { Id = 6, Name = "Vacuum Cleaner", Price = 250, Color = "Red", Brand = "Bosch", Stock = 5, CategoryId = 3 },
                new Product { Id = 7, Name = "Headphones", Price = 150, Color = "White", Brand = "Sony", Stock = 25, CategoryId = 1 },
                new Product { Id = 8, Name = "Blender", Price = 100, Color = "Green", Brand = "Philips", Stock = 7, CategoryId = 3 },
                new Product { Id = 9, Name = "Dress", Price = 80, Color = "Red", Brand = "H&M", Stock = 15, CategoryId = 2 },
                new Product { Id = 10, Name = "Smartwatch", Price = 200, Color = "Black", Brand = "Apple", Stock = 9, CategoryId = 1 }
                );
        }
    }
}
