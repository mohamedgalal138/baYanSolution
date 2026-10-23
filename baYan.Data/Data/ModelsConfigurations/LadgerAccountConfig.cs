using baYan.Domain.Models.ReadModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace baYan.Data.Data.ModelsConfigurations
{
    public class LadgerAccountConfig : IEntityTypeConfiguration<LedgerAccount>
    {
        public void Configure(EntityTypeBuilder<LedgerAccount> builder)
        {

            builder.ToTable("LadgerAccount");

            builder.HasKey(e => e.Id);

            builder.Property<DateTime>(e => e.Date)
                .HasColumnType("DateTime")
                .IsRequired();

            builder.Property<string>(e => e.Statment)
                   .HasMaxLength(450)
                   .IsRequired();

            builder.Property<double?>(e => e.Credit)
                    .HasColumnType("double")
                    .HasDefaultValue(null)
                    .IsRequired(false);


            builder.Property<double?>(e => e.Debit)
                    .HasColumnType("double")
                    .HasDefaultValue(null)
                    .IsRequired(false);


            builder.HasOne(e => e.Account)
                .WithMany(e => e.LedgerAccounts)
                .HasForeignKey(e => e.AccountId)
                .IsRequired();


            builder.HasOne(e => e.JounralEntry)
                  .WithMany(e => e.LedgerAccounts)
                  .HasForeignKey(e => e.JounralEntryId)
                  .IsRequired();


            builder.HasIndex(e => e.AccountId);

            builder.HasIndex(e => e.JounralEntryId);



        }
    }
}
