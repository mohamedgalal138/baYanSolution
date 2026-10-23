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
    public class SupplierPhonesConfig : IEntityTypeConfiguration<SupplierPhones>
    {
        public void Configure(EntityTypeBuilder<SupplierPhones> builder)
        {
            builder.ToTable("SupplierPhones");

            builder.HasKey(s => s.Id);  

            builder.Property<string>(s => s.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(11);
    
                builder.HasOne(s => s.Supplier)
                    .WithMany(s => s.Phones)
                    .HasForeignKey(s => s.SupplierId)
                    .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
