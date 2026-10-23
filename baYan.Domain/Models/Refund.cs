using baYan.Domain.Interfaces;

namespace baYan.Domain.Models
{
    public class Refund : IBaseEntity
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int BranchId { get; set; }
        public int InventoryId { get; set; }
        public DateTime CreatedAt {  get; set; }
        public bool isAudit { get; set; }
        public DateTime Date { get; set; }
        public int ClientId { get; set; }
        public int InvoiceId { get; set; }
        public double Total { get; set; }
        public string? Comment { get; set; }


        // Navigation property
        public List<RefundDetelis> RefundDetalis { get; set; } 
        public AppUser AppUser { get; set; } 
        public Branch Branch {  get; set; }
        public Inventory Inventory { get; set; }
        public Client Client { get; set; } 
        public Invoice Invoice { get; set; }

    }
}
