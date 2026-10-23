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
    public class TreasuryTransActionConfig : IEntityTypeConfiguration<TreasuryTransActions>
    {
        public void Configure(EntityTypeBuilder<TreasuryTransActions> builder)
        {
            builder.ToTable("TreasuryTransActions");

            builder.HasKey(e => e.Id);

            builder.Property<DateTime>(e => e.Date)
                .HasColumnType("DateTime")
                .IsRequired();

            builder.Property<double?>(e => e.Credit)
                .HasColumnType("double")
                .HasDefaultValue(null)
                .IsRequired(false);

            builder.Property<double?>(e => e.Debit)
                .HasColumnType("double")
                .HasDefaultValue(null)
                .IsRequired(false);

            builder.Property<int>(e => e.RaferanceNo)
                .IsRequired();

            builder.Property(e => e.RaferanceType)
                .HasConversion<string>()
                .IsRequired();

            builder.Property<string?>(e => e.Statment)
                .HasMaxLength(450)
                .IsRequired(false);

            builder.HasOne(e => e.Treasury).WithMany(e => e.TransActions).HasForeignKey(e => e.TreasuryId).IsRequired();
            builder.HasOne(e => e.PaymentMethod).WithMany(e => e.TreasuryTransActions).HasForeignKey(e => e.PayMethodId).IsRequired();


            builder.HasIndex(e => e.RaferanceNo);
            builder.HasIndex(e => e.RaferanceType);
            builder.HasIndex(e => e.TreasuryId);
            builder.HasIndex(e => e.PayMethodId);
            builder.HasIndex(e => e.Date);

        }
    }
}
