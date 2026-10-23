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
    public class JournalEntryDetailsConfig : IEntityTypeConfiguration<JournalEntryDetails>
    {
        public void Configure(EntityTypeBuilder<JournalEntryDetails> builder)
        {
            builder.ToTable("JournalEntryDetails");

            builder.HasKey(e => e.Id);

            builder.Property<double?>(e=> e.Credit)
                .HasColumnType("double")
                .HasDefaultValue(null);

            builder.Property<double?>(e=> e.Debit)
                .HasColumnType("double")
                .HasDefaultValue(null);

            builder.Property<string?>(e=> e.Comment)
                .HasMaxLength(300)
                .IsRequired(false);

            builder.HasOne(e => e.JournalEntry)
                .WithMany(e => e.Details)
                .HasForeignKey(e => e.JournalId)
                .IsRequired();


            builder.HasOne(e=> e.Account)
                .WithMany(e=> e.JournalEntryDetails)
                .HasForeignKey(e=> e.AccountId)
                .IsRequired();



        }
    }
}
