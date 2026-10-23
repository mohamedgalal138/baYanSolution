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
    public class PaymentMethodConfig : IEntityTypeConfiguration<PaymentMethod>
    {
        public void Configure(EntityTypeBuilder<PaymentMethod> builder)
        {
            builder.ToTable("PaymentMethods");

            builder.HasKey(e => e.Id);

            builder.Property<string>(e => e.Name)
                .HasMaxLength(128)
                .IsRequired();

            builder.Property<bool>(e => e.IsActive)
                .HasColumnType("TinyInt(1)")
                .HasDefaultValue(1)
                .IsRequired();

            builder.Property<bool>(e=> e.IsSystem)
                .HasColumnType("TinyInt(1)")
                .HasDefaultValue(0)
                .IsRequired();


            builder.HasMany(e => e.payments)
                .WithOne(e => e.PaymentMethod)
                .HasForeignKey(e => e.PaymentMethodId)
                .IsRequired();

            builder.HasMany(e => e.SupplierPayments)
                .WithOne(e => e.PaymentMethod)
                .HasForeignKey(e => e.PayMethodId)
                .IsRequired();


            builder.HasData(

                new List<PaymentMethod>
                {
                    new PaymentMethod { Id = 1, IsActive = true , IsSystem = true  , Name = "رصيد العميل الائتماني"},
                    new PaymentMethod { Id = 2, IsActive = true , IsSystem = false , Name = "نقدا" },
                    new PaymentMethod { Id = 3, IsActive = true , IsSystem = false , Name = "تحويل بنكي"},
                    new PaymentMethod { Id = 4, IsActive = true , IsSystem = false , Name = "بطاقة ائتمان"},
                    new PaymentMethod { Id = 5, IsActive = true , IsSystem = false , Name = " محفظة"},
                    new PaymentMethod { Id = 6, IsActive = true , IsSystem = false , Name = " انستاباي"},
                }

            );


        }
    }
}
