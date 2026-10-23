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
    public class PurchaseDetailsConfig : IEntityTypeConfiguration<PurchaseDetails>
    {
        public void Configure(EntityTypeBuilder<PurchaseDetails> builder)
        {

            builder.ToTable("PurchaseDetails");

            builder.HasKey(pd => pd.Id);

            builder.Property<int>(e=> e.Quantity)
                .IsRequired();

            builder.Property<double>(e => e.Price)
                .HasColumnType("double")
                .IsRequired();

            builder.HasOne(e => e.Product)
                .WithMany(e => e.PurchaseDetails)
                .HasForeignKey(e => e.ProductId)
                .IsRequired();

            builder.HasOne(e => e.Purchase)
                .WithMany(e => e.PurchaseDetails)
                .HasForeignKey(e => e.PurchaseId)
                .IsRequired();


            builder.HasIndex(e => e.PurchaseId);
            builder.HasIndex(e => e.ProductId);

        }
    }
}
