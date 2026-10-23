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
    public class ProductsCategoryConfig : IEntityTypeConfiguration<ProductCategory>
    {
        public void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            builder.HasKey(e => e.Id);


            builder.HasMany(e=> e.SubCategories).WithOne(e=> e.Categories).HasForeignKey(e=> e.CategoryId)
                .IsRequired().OnDelete(DeleteBehavior.Restrict);
        }
    }
}
