
namespace baYan.Domain.DTO
{
    public class PurchaseViewModel
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;    
        public DateTime Date { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public double Total { get; set; }
        public double? Discount { get; set; } = 0;
        public double TotalOver  => ((Total) - (Discount ?? 0));
        public double? PaidAmount { get; set; }
        public double? OutStanding => ((TotalOver) -( PaidAmount ?? 0));
        public string? Notes { get; set; }
        public int TotalItems { get; set; }
        public List<PurchaseDetailsViewModel> Details { get; set; }


    }

    public class PurchaseDetailsViewModel
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public double Price { get; set; }
    }
}
