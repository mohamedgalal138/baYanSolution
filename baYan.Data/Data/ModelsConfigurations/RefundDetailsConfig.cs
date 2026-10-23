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
    public class RefundDetailsConfig : IEntityTypeConfiguration<RefundDetelis>
    {
        public void Configure(EntityTypeBuilder<RefundDetelis> builder)
        {

            builder.ToTable("RefundDetails");

            builder.HasKey(e=> e.Id);

            builder.Property<int>(e => e.Quantity)
                   .IsRequired();

            builder.Property<double>(e => e.Price)
                .HasColumnType("double")
                .IsRequired();

            builder.HasOne(e => e.Product)
                    .WithMany(e => e.RefundDetelis)
                    .HasForeignKey(e => e.ProductId)
                    .IsRequired();

            builder.HasOne(e => e.Refund)
                   .WithMany(e => e.RefundDetalis)
                   .HasForeignKey(e => e.RefundId)
                   .IsRequired();

        }
    }
}
