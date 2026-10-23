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
    public class ExpenseConfig : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            builder.ToTable("Expenses");

            builder.HasKey(e => e.Id);

            builder.Property<DateTime>(e => e.Date)
                .HasColumnType("DateTime")
                .IsRequired();

            builder.Property<double>(e => e.Amount)
                .HasColumnType("double")
                .IsRequired();

            builder.Property<string?>(e => e.Comment)
                .HasMaxLength(450)
                .IsRequired(false);

            builder.Property<DateTime>(e => e.CreatedAt)
                .HasColumnType("DateTime")
                .IsRequired();

            builder.Property<bool>(e => e.isAudit)
                .HasColumnType("TinyInt(1)")
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property<string?>(e => e.ImageUrl)
                .HasMaxLength(256)
                .IsRequired(false);

            builder.HasOne(e=> e.Account)
                .WithOne(e=> e.Expense)
                .HasForeignKey<Expense>(e=> e.AccountId)
                .IsRequired();

            builder.HasOne(e=> e.AppUser)
                .WithMany(e=> e.Expenses)
                .HasForeignKey(e=> e.UserId)
                .IsRequired();

            builder.HasOne(e=> e.category)
                .WithMany(e=> e.Expense)
                .HasForeignKey(e=> e.ExpenseCategoryId)
                .IsRequired();

            builder.HasOne(e=> e.Treasury)
                .WithMany(e=> e.expenses)
                .HasForeignKey(e=> e.TreasuryId)
                .IsRequired();
        }
    }
}
