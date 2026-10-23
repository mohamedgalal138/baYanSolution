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
    public class RefundPurchaseConfig : IEntityTypeConfiguration<RefundPurchase>
    {
        public void Configure(EntityTypeBuilder<RefundPurchase> builder)
        {

            builder.HasKey(e => e.Id);

            builder.Property<DateTime>(e => e.CreatedAt)
                .HasColumnType("DateTime")
                .IsRequired();

            builder.Property<DateTime>(e => e.Date)
                    .HasColumnType("DateTime")
                    .IsRequired();

            builder.Property<bool>(e => e.isAudit)
                   .HasColumnType("TinyInt(1)")
                   .HasDefaultValue(false)
                   .IsRequired();


            builder.Property<double>(e => e.Total)
                   .HasColumnType("double")
                   .IsRequired();

            builder.Property<string?>(e => e.Comment)
                   .HasColumnType("varchar(450)")
                   .IsRequired(false);

            builder.HasMany(e => e.Details)
                .WithOne(e => e.Refund)
                .HasForeignKey(e => e.RefundId)
                .IsRequired();

            builder.HasOne(e => e.AppUser)
                   .WithMany(e => e.RefundPurchases)
                   .HasForeignKey(e => e.UserId)
                   .IsRequired();

            builder.HasOne(e => e.Supplier)
                   .WithMany(e => e.Refunds)
                   .HasForeignKey(e => e.SupplierId)
                   .IsRequired();

            builder.HasOne(e => e.Purchase)
                   .WithMany(e => e.RefundPurchase)
                   .HasForeignKey(e => e.PurchaseId)
                   .IsRequired();


        }
    }
}
