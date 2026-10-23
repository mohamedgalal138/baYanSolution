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
    public class InventoryConfig : IEntityTypeConfiguration<Inventory>
    {
        public void Configure(EntityTypeBuilder<Inventory> builder)
        {

            builder.ToTable<Inventory>("inventories");

            builder.HasKey(i => i.Id);

            builder.Property(e=> e.Name)
                  .HasMaxLength(120)
                  .IsRequired();

            builder.Property(e => e.Description)
                  .HasMaxLength(256)
                  .IsRequired(false);

            builder.Property(e => e.Location)
                  .HasMaxLength(256)
                  .IsRequired(false);

            builder.HasMany(e => e.Products)
                .WithOne(e => e.Inventory)
                .HasForeignKey(e => e.InventoryId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
