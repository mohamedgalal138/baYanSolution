using baYan.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace baYan.Data.Data.ModelsConfigurations
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {

            builder.ToTable("Products");

            builder.HasKey(x => x.Id);

            builder.Property(e => e.Name)
                .HasColumnType("varchar(256)")
                .IsRequired();

            builder.Property(e=> e.Code)
                .HasColumnType("varchar(10)")
                .IsRequired();

            builder.Property(e=> e.ImageUrl)
                .HasColumnType("varchar(256)")
                .IsRequired(false);

            builder.Property(e => e.Price)
                .HasColumnType("decimal(8,2)")
                .IsRequired();

                builder.Property(e => e.barCode)
                .HasMaxLength(13)
                .IsRequired();

            builder.Property(e => e.IsActive).HasColumnType("TinyInt(1)");


            builder.Property(e => e.ReorderLevel)
                .IsRequired(false);

            builder.HasOne(e=> e.CreatedbyUser).WithMany(e=> e.Products)
                .HasForeignKey(e=> e.UserId).IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e=> e.InvoiceDetails).WithOne(e => e.Product)
                .HasForeignKey(e => e.ProductId).IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.PurchaseDetails).WithOne(e => e.Product)
                 .HasForeignKey(e => e.ProductId).IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.RefundDetelis).WithOne(e => e.Product)
                .HasForeignKey(e => e.ProductId).IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.RefundPurchaseDetails).WithOne(e => e.Product)
                .HasForeignKey(e => e.ProductId).IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.ProductsLogs).WithOne(e => e.Product)
                   .HasForeignKey(e => e.ProductId).IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);


            builder.HasMany(e => e.InventoryProducts).WithOne(e => e.Product)
                .HasForeignKey(e => e.ProductId)
                .IsRequired();


            builder.HasIndex(e => e.barCode);
            builder.HasIndex(e => e.Name);
            builder.HasIndex(e=> e.Code);
            builder.HasIndex(e => e.IsActive);
            builder.HasIndex(e => e.UserId);


        }
    }
}
