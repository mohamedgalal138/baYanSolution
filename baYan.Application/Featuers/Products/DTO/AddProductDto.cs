

namespace baYan.Application.Featuers.Products.DTO
{
    public class AddProductDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public string? Barcode { get; set; }

        public int? ReorderLevel { get; set; }

        public int CategoryId { get; set; }

        public int SubcategoryId { get; set; }

        public bool IsActive { get; set; } 

        public decimal Price { get; set; }

    }
}
