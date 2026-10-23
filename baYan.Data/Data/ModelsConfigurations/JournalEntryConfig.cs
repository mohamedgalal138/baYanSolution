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
    public class JournalEntryConfig : IEntityTypeConfiguration<JournalEntry>
    {
        public void Configure(EntityTypeBuilder<JournalEntry> builder)
        {
            builder.ToTable("JournalEntry");

            builder.HasKey(e => e.Id);

            builder.Property<bool>(e => e.isAudit)
                .HasColumnType("TinyInt(1)")
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property<DateTime>(e => e.Date)
                .HasColumnType("DateTime")
                .IsRequired();

            builder.Property<bool>(e=> e.bySystem)
                .HasColumnType("TinyInt(1)")
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property<DateTime>(e => e.CreatedAt)
                .HasColumnType("DateTime")
                .IsRequired();

            builder.Property<string>(e => e.Description)
                .HasMaxLength(450)
                .IsRequired();


            builder.HasMany(e => e.Details)
                .WithOne(e => e.JournalEntry)
                .HasForeignKey(e => e.JournalId)
                .IsRequired();

            builder.HasMany(e => e.LedgerAccounts)
                .WithOne(e => e.JounralEntry)
                .HasForeignKey(e => e.JounralEntryId)
                .IsRequired();

            builder.HasOne(e=> e.AppUser)
                .WithMany(e=> e.JournalEntries)
                .HasForeignKey(e=> e.UserId)
                .IsRequired();


            builder.HasIndex(e => e.Date);
            builder.HasIndex(e => e.Id);

        }
    }
}
