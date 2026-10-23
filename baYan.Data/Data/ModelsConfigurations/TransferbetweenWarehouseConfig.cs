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
    public class TransferbetweenWarehouseConfig : IEntityTypeConfiguration<TransferBetweenWarehouses>
    {
        public void Configure(EntityTypeBuilder<TransferBetweenWarehouses> builder)
        {
            builder.ToTable("transferbetweenwarehouses");
            builder.HasKey(e => e.Id);
            builder.Property<DateTime>(e => e.Date).IsRequired();
            builder.Property<DateTime>(e=> e.CreatedAt)
                .HasDefaultValue(DateTime.UtcNow);
            builder.Property<bool>(e => e.IsAccepted)
                .HasDefaultValue(false);


            builder.HasIndex(e => e.Id);
            builder.HasIndex(e => e.Date);
            builder.HasIndex(e => e.UserId);
            builder.HasIndex(e => e.FromWarhouseId);
            builder.HasIndex(e => e.ToWarhouseId);
            builder.HasIndex(e => e.BranchId);


            builder.HasOne(e=> e.User).WithMany(e=> e.TransferBetweenWarehouses)
                .HasForeignKey(e=> e.UserId).IsRequired().OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e=> e.Branch).WithMany(e=> e.TransferBetweenWarehouses)
                .HasForeignKey(e=> e.BranchId).IsRequired().OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e=> e.FromInventory).WithMany(e=> e.FromTransfers)
                .HasForeignKey(e=> e.FromWarhouseId).IsRequired().OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.ToInventory).WithMany(e => e.ToTransfers)
                .HasForeignKey(e => e.ToWarhouseId).IsRequired().OnDelete(DeleteBehavior.Cascade);

        }
    }
}
