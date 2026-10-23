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
    public class PaymentConfig : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {

            builder.ToTable("Payments");

            builder.HasKey(e => e.Id);

            builder.Property(e=> e.Date)
                .HasColumnType("DateTime")
                .IsRequired();

            builder.Property(e=> e.CreatedAt)
                .HasColumnType("DateTime")
                .IsRequired();

            builder.Property<bool>(e=> e.isAudit)
                .HasColumnType("TinyInt(1)")
                .HasDefaultValue(false)
                .IsRequired();


            builder.Property<double>(e=> e.Amount)
                .HasColumnType("double")
                .IsRequired();


            builder.Property<string?>(e=> e.Comment)
                .HasMaxLength(450)
                .IsRequired(false);


            builder.Property<string?>(e=> e.ImageUrl)
                .HasMaxLength(256)
                .IsRequired(false);


            builder.Property<bool>(e=> e.bySystem)
                .HasColumnType("TinyInt(1)")
                .HasDefaultValue(false)
                .IsRequired();


            builder.HasOne(e => e.Client)
                .WithMany(e => e.payments)
                .HasForeignKey(e => e.ClientId)
                .IsRequired();

            builder.HasOne(e=> e.AppUsers)
                .WithMany(e=> e.Payments)
                .HasForeignKey(e=> e.UserId)
                .IsRequired();

            builder.HasOne(e=> e.Treasury)
                .WithMany(e=> e.payments)
                .HasForeignKey(e=> e.TreasuryId)
                .IsRequired();

            builder.HasOne(e=> e.PaymentMethod)
                .WithMany(e=> e.payments)
                .HasForeignKey(e=> e.PaymentMethodId)
                .IsRequired();

            builder.HasOne(e=> e.Invoice)
                .WithMany(e=> e.Payments)
                .HasForeignKey(e=> e.InvoiceId)
                .IsRequired(false);

            builder.HasIndex(e => e.TreasuryId);
            builder.HasIndex(e => e.PaymentMethodId);
            builder.HasIndex(e => e.ClientId);
            builder.HasIndex(e => e.UserId);
            builder.HasIndex(e=> e.Id);


        }
    }
}
