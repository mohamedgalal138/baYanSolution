using baYan.Domain.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace baYan.Domain.Models
{
    public class RefundPurchase : IBaseEntity
    {
        public int Id { get; set; }
        public string UserId { get; set ; }
        public int BranchId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool isAudit { get; set; }
        public DateTime Date { get; set; }
        public int SupplierId { get; set; }
        public int PurchaseId { get; set; }
        public double Total { get; set; }
        public string? Comment { get; set; }


        // Navigation property

        public List<RefundPurchaseDetails> Details { get; set; } 

        public AppUser AppUser { get; set; } 
        public Branch Branch {  get; set; }
        public Purchase Purchase { get; set; } 
        public Supplier Supplier { get; set; } 


    }
}
