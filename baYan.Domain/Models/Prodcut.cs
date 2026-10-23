using baYan.Domain.Models.ReadModels;
namespace baYan.Domain.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public string barCode { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }


        public bool IsActive { get; set; } = true;
        public int? ReorderLevel { get; set; }
        public string UserId { get; set; } = string.Empty;



        public AppUser CreatedbyUser {  get; set; }
        public List<InvoiceDetails> InvoiceDetails { get; set; } 
        public List<PurchaseDetails> PurchaseDetails { get; set; } 
        public List<RefundDetelis> RefundDetelis { get; set; } 
        public List<RefundPurchaseDetails> RefundPurchaseDetails { get; set; } 
        public List<ProductsLog> ProductsLogs { get; set; } 
        public List<InventoryProduct> InventoryProducts { get; set; }
        public ProductCategory Category { get; set; }
        public ProductSubCategory SubCategory { get; set; }

    }

}
