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
    public class ClientTransActionConfig : IEntityTypeConfiguration<ClienttTransactions>
    {
        public void Configure(EntityTypeBuilder<ClienttTransactions> builder)
        {
            builder.ToTable("ClientTransActions");

            builder.HasKey(e => e.Id);

            builder.Property<DateTime>(e => e.Date)
                   .HasColumnType("DateTime")
                   .IsRequired();

            builder.Property<double?>(e => e.Credit)
                   .HasColumnType("double")
                   .HasDefaultValue(null)
                   .IsRequired(false);


            builder.Property<double?>(e => e.Debit)
                   .HasDefaultValue(null)
                   .HasColumnType("double")
                   .IsRequired(false);

            builder.Property<int>(e => e.RaferanceNo)
                   .IsRequired();

            builder.Property(e => e.RaferanceType)
                .HasConversion<string>()
                .IsRequired();

            builder.Property<string?>(e => e.Statment)
                .HasMaxLength(450)
                .IsRequired(false);


            builder.HasIndex(e => e.RaferanceNo);

            builder.HasIndex(e => e.RaferanceType);


            builder.HasOne(e => e.Client)
                   .WithMany(e => e.ClientTransactionss)
                   .HasForeignKey(e => e.ClientId)
                   .IsRequired();

        }
    }
}
