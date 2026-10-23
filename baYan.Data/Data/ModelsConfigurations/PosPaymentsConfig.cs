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
    public class PosPaymentsConfig : IEntityTypeConfiguration<PosPayment>
    {
        public void Configure(EntityTypeBuilder<PosPayment> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Amount).IsRequired();
            builder.Property(e => e.Comment).HasMaxLength(256).IsRequired(false);

            builder.HasIndex(e => e.PosId);
            builder.HasIndex(e => e.PayMethodId);
            builder.HasIndex(e => e.TreasuryId);

            builder.HasOne(e => e.Pos).WithMany(e => e.Payments).HasForeignKey(e => e.PosId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.PayMethod).WithMany(e => e.PosPayments).HasForeignKey(e => e.PayMethodId);

            builder.HasOne(e => e.Treasury).WithMany(e => e.PosPayments).HasForeignKey(e => e.TreasuryId);

        }
    }
}