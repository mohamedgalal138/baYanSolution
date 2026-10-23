using baYan.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace baYan.Data.Data.ModelsConfigurations
{
    public class RefundConfig : IEntityTypeConfiguration<Refund>
    {
        public void Configure(EntityTypeBuilder<Refund> builder)
        {

            builder.HasKey(e => e.Id);

            builder.Property<DateTime>(e => e.CreatedAt).HasDefaultValue(DateTime.Now)
                .HasColumnType("DateTime")
                .IsRequired();

            builder.Property<bool>(e => e.isAudit)
                .HasColumnType("TinyInt(1)")
                .HasDefaultValue(false)
                .IsRequired();


            builder.Property<DateTime>(e => e.Date)
                    .HasColumnType("DateTime")
                    .IsRequired();

            builder.Property<double>(e => e.Total)
                .IsRequired()
                .HasColumnType("double");

            builder.Property<string?>(e => e.Comment)
                .HasMaxLength(450)
                .IsRequired(false);

            builder.HasMany(e => e.RefundDetalis)
                .WithOne(e => e.Refund)
                .HasForeignKey(e => e.RefundId)
                .IsRequired();

            builder.HasOne(e => e.AppUser)
                .WithMany(e => e.Refunds)
                .HasForeignKey(e => e.UserId)
                .IsRequired();

            builder.HasOne(e => e.Client)
                .WithMany(e => e.Refunds)
                .HasForeignKey(e => e.ClientId)
                .IsRequired();

            builder.HasOne(e => e.Invoice)
                .WithMany(e => e.refunds)
                .HasForeignKey(e => e.InvoiceId)
                .IsRequired();

            builder.HasOne(e => e.Inventory).WithMany(e => e.Refunds).HasForeignKey(e => e.InventoryId).IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(e => e.InvoiceId);
            builder.HasIndex(e => e.UserId);
            builder.HasIndex(e => e.ClientId);
            builder.HasIndex(e=> e.BranchId);



        }
    }
}
