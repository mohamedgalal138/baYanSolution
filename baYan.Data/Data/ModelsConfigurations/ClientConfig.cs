using baYan.Domain.Enums;
using baYan.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace baYan.Data.Data.ModelsConfigurations
{
    public class ClientConfig : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("Clients");

            builder.HasKey(e=> e.Id);

            builder.Property(e => e.Name).IsRequired().HasMaxLength(100);
    
            builder.Property(e => e.Code).IsRequired().HasMaxLength(50);
    
            builder.Property(e => e.Address).HasMaxLength(200);

            builder.Property(e => e.Balance).IsRequired();

            builder.Property(e => e.Creditlimit).IsRequired(false);


              builder.HasMany(e=> e.Phones).WithOne(p=> p.Client).HasForeignKey(p=> p.ClientId)
                     .OnDelete(DeleteBehavior.Cascade);
            
              builder.HasOne(e => e.Account).WithMany(a => a.Client).HasForeignKey(c => c.AccountNo)
                    .OnDelete(DeleteBehavior.Cascade);
    
              builder.HasMany(e => e.Invoices).WithOne(i => i.Client).HasForeignKey(i => i.ClientId)
                    .OnDelete(DeleteBehavior.Cascade);
    
              builder.HasMany(e => e.ClientTransactionss).WithOne(ct => ct.Client).HasForeignKey(ct => ct.ClientId)
                    .OnDelete(DeleteBehavior.Cascade);
    
              builder.HasMany(e => e.payments).WithOne(p => p.Client).HasForeignKey(p => p.ClientId)
                    .OnDelete(DeleteBehavior.Cascade);
    
              builder.HasMany(e => e.Refunds).WithOne(r => r.Client).HasForeignKey(r => r.ClientId)
                    .OnDelete(DeleteBehavior.Cascade);


            builder.HasIndex(e => e.Code);
            builder.HasIndex(e => e.Id);
            builder.HasIndex(e=> e.Balance);
            builder.HasIndex(e => e.Name);

        }
    }
}
