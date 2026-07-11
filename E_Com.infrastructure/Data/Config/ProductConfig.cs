using E_Com.Core.Entities.Product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Com.infrastructure.Data.Config
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Name).IsRequired();
            builder.Property(x => x.Description).IsRequired();
            builder.Property(x=>x.NewPrice).IsRequired().HasColumnType(typeName:"decimal(18,2)");
            builder.HasData(
                new Product { Id=1,Name="Test",Description="TestDesc",CategoryId=1,NewPrice=120 }
                );
        }
    }
}
