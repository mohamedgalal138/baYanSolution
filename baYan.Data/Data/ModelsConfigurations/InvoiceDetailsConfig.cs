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
    public class InvoiceDetailsConfig : IEntityTypeConfiguration<InvoiceDetails>
    {
        public void Configure(EntityTypeBuilder<InvoiceDetails> builder)
        {
            builder.ToTable("InvoiceDetails");

            builder.HasKey(e => e.Id);

            builder.Property<int>(e=> e.Quantity)
                .IsRequired();

            builder.Property<double>(e=> e.Price)
                .IsRequired();

            builder.HasOne(e => e.Product)
                .WithMany(e => e.InvoiceDetails)
                .HasForeignKey(e => e.ProductId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e=> e.Invoice)
                .WithMany(e=> e.InvoiceDetails)
                .HasForeignKey(e=> e.InvoiceId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);


            builder.HasIndex(e => e.InvoiceId);

            builder.HasIndex(e => e.ProductId);


        }
    }
}
