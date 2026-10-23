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
    public class PurchaseConfig : IEntityTypeConfiguration<Purchase>
    {
        public void Configure(EntityTypeBuilder<Purchase> builder)
        {

            builder.ToTable("Purchases");

            builder.HasKey(e => e.Id);


            builder.Property<double>(e=> e.Total)
                .HasColumnType("double")
                .IsRequired();

            builder.Property<double?>(e=> e.Discount)
                .HasColumnType("double")
                .HasDefaultValue(null)
                .IsRequired(false);


            builder.Property<string?>(e => e.Comment)
                .HasMaxLength(450)
                .IsRequired(false);


             builder.Property<DateTime>(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .IsRequired();

            builder.Property(e => e.Date)
                .HasColumnType("datetime")
                .IsRequired();


            builder.Property<bool>(e=> e.isAudit)
                .HasColumnType("TinyInt(1)")
                .HasDefaultValue(false)
                .IsRequired();


            builder.HasOne(p => p.Supplier)
                    .WithMany(s => s.Purchase)
                    .HasForeignKey(p => p.SupplierId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);
   
    
                builder.HasMany(p => p.PurchaseDetails)
                    .WithOne(pd => pd.Purchase)
                    .HasForeignKey(pd => pd.PurchaseId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);


    
                builder.HasMany(p => p.SuppliersPayments)
                    .WithOne(sp => sp.Purchase)
                    .HasForeignKey(sp => sp.PurchaseId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Cascade);

    
                builder.HasMany(p => p.RefundPurchase)
                    .WithOne(rp => rp.Purchase)
                    .HasForeignKey(rp => rp.PurchaseId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);


               builder.HasOne(e=> e.AppUser)
                        .WithMany(e=> e.Purchases)
                        .HasForeignKey(r=> r.UserId)
                        .IsRequired()
                        .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
