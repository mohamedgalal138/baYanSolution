using baYan.Domain.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace baYan.Domain.Models
{
    public class Invoice : IBaseEntity
    {
        public int Id { get ; set ; }
        public string UserId { get; set; }
        public int BranchId { get; set; }
        public int InventoryId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool isAudit { get; set; }
        public DateTime Date { get; set; }
        public int ClientId { get; set; }
        public string? Comment { get; set; }
        public double? Discount { get; set; } = 0;
        public double? Transfer { get; set; } = 0;
        public double Total { get; set; }



        public AppUser User { get; set; } 
        public Branch Branch { get; set; }
        public Inventory Inventory { get; set; }
        public Client Client { get; set; }
        public List<InvoiceDetails> InvoiceDetails { get; set; } 
        public List<Payment> Payments { get; set; } 
        public List<Refund> refunds { get; set; } 

    }
}
