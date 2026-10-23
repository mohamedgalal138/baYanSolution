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
    public class BranchConfig : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable("Branchs");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.NormlizedName)
                .IsRequired()
                .HasConversion(
                    v => v.ToLowerInvariant(),
                    v => v
                )
                .HasMaxLength(100);

            builder.Property(e => e.CreatedAt)
                .HasColumnType("Date")
                .IsRequired()
                .HasDefaultValue(DateTime.Now);

            builder.HasIndex(e => e.Id);
            builder.HasIndex(e => e.NormlizedName);
            builder.HasIndex(e => e.CreatedAt);


        }
    }
}
