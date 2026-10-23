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
    public class InvoiceConfig : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable("Invoices");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.CreatedAt).HasColumnType("DateTime").IsRequired();

            builder.Property(e => e.Date).HasColumnType("DateTime").IsRequired();


            builder.Property(e => e.isAudit).HasColumnType<bool>("TinyInt(1)").HasDefaultValue(false).IsRequired();

            builder.Property<string?>(e => e.Comment).HasMaxLength(450).IsRequired(false);

            builder.Property<double?>(e => e.Discount).HasColumnType("double");

            builder.Property<double?>(e => e.Transfer).HasColumnType("double");

            builder.Property<double>(e => e.Total).HasColumnType("double").IsRequired();

            builder.HasOne(e => e.User)
                .WithMany(e => e.Invoices)
                .HasForeignKey(e => e.UserId)
                .IsRequired();

            builder.HasOne(e => e.Client)
                .WithMany(e => e.Invoices)
                .HasForeignKey(e => e.ClientId)
                .IsRequired();

            builder.HasMany(e => e.InvoiceDetails)
                .WithOne(e => e.Invoice)
                .HasForeignKey(e => e.InvoiceId)
                .IsRequired();

            builder.HasMany(e => e.Payments)
                .WithOne(e => e.Invoice)
                .HasForeignKey(e => e.InvoiceId)
                .IsRequired(false);

            builder.HasMany(e => e.refunds)
                .WithOne(e => e.Invoice)
                .HasForeignKey(e => e.InvoiceId)
                .IsRequired();



        }
    }
}
