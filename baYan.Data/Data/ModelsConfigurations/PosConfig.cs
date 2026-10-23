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
    public class PosConfig : IEntityTypeConfiguration<Pos>
    {
        public void Configure(EntityTypeBuilder<Pos> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property<DateOnly>(e => e.Date).HasDefaultValue(DateOnly.FromDateTime(DateTime.Now)).IsRequired();

            builder.Property<TimeOnly>(e => e.Time).HasDefaultValue(TimeOnly.FromDateTime(DateTime.Now)).IsRequired();

            builder.Property<double?>(e=> e.Discount);
            builder.Property<double?>(e => e.Transfer);
            builder.Property<double>(e => e.Total).IsRequired();
            builder.Property<string?>(e => e.Comment).HasMaxLength(256).IsRequired(false);

            builder.HasIndex(e => e.UserId);
            builder.HasIndex(e => e.BranchId);
            builder.HasIndex(e => e.InventoryId);
            builder.HasIndex(e => e.ClientId);
            builder.HasIndex(e => e.Date);
            builder.HasIndex(e => e.Total);


            builder.HasOne(e => e.User).WithMany(e => e.Pos).HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Branch).WithMany(e => e.Pos).HasForeignKey(e => e.BranchId);

            builder.HasOne(e => e.Inventory).WithMany(e => e.Pos).HasForeignKey(e => e.InventoryId);

            builder.HasOne(e => e.CashClient).WithMany(e => e.Pos).HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e=> e.Payments).WithOne(e=> e.Pos).HasForeignKey(e=> e.PosId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e => e.Details).WithOne(e => e.Pos).HasForeignKey(e => e.PosId)
                .OnDelete(DeleteBehavior.Cascade);




        }
    }
}
