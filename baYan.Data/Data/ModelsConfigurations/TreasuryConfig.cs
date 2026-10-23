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
    public class TreasuryConfig : IEntityTypeConfiguration<Treasury>
    {
        public void Configure(EntityTypeBuilder<Treasury> builder)
        {
            builder.ToTable("Treasuries");

            builder.HasKey(e => e.Id);

            builder.Property<string>(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property<bool>(e => e.bySystem)
                .HasColumnType("TinyInt(1)")
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property<string?>(e=> e.Description)
                .HasMaxLength(450)
                .IsRequired(false);

            
            builder.HasOne(e=> e.Account)
                .WithMany(e=> e.Treasury)
                .HasForeignKey(e=> e.AccountId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.payments)
                .WithOne(e => e.Treasury)
                .HasForeignKey(e => e.TreasuryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e=> e.expenses)
                .WithOne(e=> e.Treasury)
                .HasForeignKey(e=> e.TreasuryId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasMany(e => e.SupplierPayments)
                        .WithOne(e => e.Treasury)
                        .HasForeignKey(e => e.TreasureId)
                        .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e=> e.TransActions)
                  .WithOne(e=> e.Treasury)
                  .HasForeignKey(e=> e.TreasuryId)
                 .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
