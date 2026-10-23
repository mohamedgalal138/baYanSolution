using baYan.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace baYan.Data.Data.ModelsConfigurations
{
    public class SupplierConfig : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.ToTable("Suppliers");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name).HasMaxLength(128)
                .IsRequired();

            builder.Property(e => e.Address).HasMaxLength(256)
                .IsRequired(false);

            builder.HasOne(e => e.Account).WithMany(e => e.Supplier).HasForeignKey(e => e.AccountNo)
                .IsRequired().OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Purchase).WithOne(e => e.Supplier).HasForeignKey(e => e.SupplierId)
                .IsRequired().OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Refunds).WithOne(e => e.Supplier).HasForeignKey(e => e.SupplierId)
                .IsRequired().OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.SupplierPayments).WithOne(e => e.Supplier).HasForeignKey(e => e.SupplierId)
                   .IsRequired().OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.Phones).WithOne(e => e.Supplier).HasForeignKey(e => e.SupplierId)
                   .IsRequired().OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e=> e.TransActions).WithOne(e=> e.Supplier).HasForeignKey(e=> e.SupplierId)
                .IsRequired().OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(e => e.Name);
            builder.HasIndex(e => e.AccountNo);
        }
    }
}
