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
    public class SupplierPaymentConfig : IEntityTypeConfiguration<SupplierPayments>
    {
        public void Configure(EntityTypeBuilder<SupplierPayments> builder)
        {

              builder.ToTable("SupplierPayments");

              builder.HasKey(e=> e.Id);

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

            builder.Property<double>(e => e.Amount)
                   .HasColumnType("double")
                   .IsRequired();

            builder.Property<string?>(e => e.Comment)
                    .HasMaxLength(450)
                    .IsRequired(false);


            builder.Property<string?>(e => e.ImageUrl)
                    .HasMaxLength(450)
                    .IsRequired(false);


            builder.HasOne(e => e.AppUser)
                   .WithMany(e => e.SupplierPayments)
                   .HasForeignKey(e => e.UserId)
                   .IsRequired();

            builder.HasOne(e => e.Supplier)
                   .WithMany(e => e.SupplierPayments)
                   .HasForeignKey(e => e.SupplierId)
                   .IsRequired();

            builder.HasOne(e => e.Purchase)
                    .WithMany(e => e.SuppliersPayments)
                    .HasForeignKey(e => e.PurchaseId)
                    .IsRequired(false);

            builder.HasOne(e => e.Treasury)
                   .WithMany(e => e.SupplierPayments)
                   .HasForeignKey(e => e.TreasureId)
                   .IsRequired();

            builder.HasOne(e => e.PaymentMethod)
                   .WithMany(e => e.SupplierPayments)
                   .HasForeignKey(e => e.PayMethodId)
                   .IsRequired();
                   
        }
    }
}
