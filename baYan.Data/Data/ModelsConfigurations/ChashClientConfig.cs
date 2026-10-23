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
    public class ChashClientConfig : IEntityTypeConfiguration<CashClient>
    {
        public void Configure(EntityTypeBuilder<CashClient> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name).IsRequired().HasMaxLength(100);

            builder.Property<string?>(e => e.PhoneNumber).HasMaxLength(11).IsRequired(false);

            builder.HasMany(e => e.Pos).WithOne(p => p.CashClient).HasForeignKey(p => p.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
