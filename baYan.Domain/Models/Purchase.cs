using baYan.Domain.Interfaces;

namespace baYan.Domain.Models
{
    public class Purchase : IBaseEntity
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public double Total { get; set; }
        public double? Discount { get; set; } = 0;
        public string? Comment { get; set; }
        public string UserId { get ; set ; }
        public int BranchId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool isAudit { get; set; }
        public  DateTime Date { get; set; }

        public int InventoryId {  get; set; }



        public AppUser AppUser { get; set; } 
        public Branch Branch { get; set; }
        public Supplier Supplier { get; set; } 
        public List<PurchaseDetails> PurchaseDetails { get; set; } 
        public List<SupplierPayments> SuppliersPayments { get; set; } 
        public List<RefundPurchase> RefundPurchase { get; set; } 

        public Inventory Inventory {  get; set; }

    }
}
