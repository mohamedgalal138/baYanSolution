using baYan.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Data.Data.ModelsConfigurations
{
    public class InventoryProductsConfig : IEntityTypeConfiguration<InventoryProduct>
    {
        public void Configure(EntityTypeBuilder<InventoryProduct> builder)
        {

            builder.ToTable("inventoryProducts");

            builder.HasKey(x => x.Id);

            builder.HasIndex(e => e.InventoryId);
            builder.HasIndex(e => e.ProductId);


            builder.HasOne(e => e.Inventory)
                .WithMany(e => e.Products)
                .HasForeignKey(e => e.InventoryId)
                .IsRequired();

            builder.HasOne(e => e.Product)
                .WithMany(e => e.InventoryProducts)
                .HasForeignKey(e => e.ProductId)
                .IsRequired();


        }
    }
}
