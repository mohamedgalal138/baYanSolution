using baYan.Domain.Models.ReadModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Data.Data.ModelsConfigurations
{
    public class ProductLogConfig : IEntityTypeConfiguration<ProductsLog>
    {
        public void Configure(EntityTypeBuilder<ProductsLog> builder)
        {
            builder.ToTable("ProductsLogs");

            builder.HasKey(e=> e.Id);

            builder.Property<int>(e=> e.QuantityChanged)
                .IsRequired();

            builder.Property<DateTime>(e=> e.Date)
                   .HasColumnType("DateTime")
                   .IsRequired();

            builder.Property<int>(e => e.RaferanceNo)
                   .IsRequired();

            builder.Property(e => e.Action)
                   .HasConversion<string>()
                   .IsRequired();

            builder.HasOne(e => e.Product)
                        .WithMany(p => p.ProductsLogs)
                        .HasForeignKey(e => e.ProductId)
                        .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(e => e.RaferanceNo);

            builder.HasIndex(e => e.Date);

            builder.HasIndex(e => e.Action);


        }
    }
}
