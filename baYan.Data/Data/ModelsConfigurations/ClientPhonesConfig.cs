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
    public class ClientPhonesConfig : IEntityTypeConfiguration<ClientPhones>
    {
        public void Configure(EntityTypeBuilder<ClientPhones> builder)
        {
            builder.ToTable("ClientPhones");

            builder.HasKey(cp => cp.Id);

            builder.Property(cp => cp.Number)
                .IsRequired()
                .HasMaxLength(11);

            builder.HasOne(e=> e.Client)
                .WithMany(c => c.Phones)
                .HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
