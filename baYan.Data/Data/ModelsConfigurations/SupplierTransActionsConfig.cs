using baYan.Domain.Models.ReadModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Data.Data.ModelsConfigurations
{
    public class SupplierTransActionsConfig : IEntityTypeConfiguration<SupplierTransActions>
    {
        public void Configure(EntityTypeBuilder<SupplierTransActions> builder)
        {
            builder.ToTable("SupplierTransActions");

            builder.HasKey(e => e.Id);

            builder.Property<DateTime>(e => e.Date)
                .HasColumnType("DateTime")
                .IsRequired();


            builder.Property<double?>(e => e.Credit)
                   .IsRequired(false);

            builder.Property<double?>(e => e.Debit)
                .IsRequired(false);

            builder.Property<int>(e => e.RaferanceNo)
                  .IsRequired();

            builder.Property(e => e.RaferanceType)
                .HasConversion<string>()
                .IsRequired();

            builder.Property<string?>(e => e.Statment)
                   .HasMaxLength(450)
                   .IsRequired(false);

            builder.HasOne(e => e.Supplier)
                  .WithMany(e => e.TransActions)
                  .HasForeignKey(e => e.SupplierId)
                  .IsRequired();

            builder.HasIndex(e => e.RaferanceNo);

            builder.HasIndex(e => e.RaferanceType);
        }
    }
}
