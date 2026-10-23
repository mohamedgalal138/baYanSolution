using Microsoft.AspNetCore.Identity;

namespace baYan.Domain.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;




        public List<Expense> Expenses { get; set; }
        public List<Invoice> Invoices { get; set; } 
        public List<Payment> Payments { get; set; }
        public List<Refund> Refunds { get; set; } 
        public List<Purchase> Purchases { get; set; } 
        public List<SupplierPayments> SupplierPayments { get; set; } 
        public List<RefundPurchase> RefundPurchases { get; set; } 
        public List<JournalEntry> JournalEntries { get; set; } 
        public List<Pos> Pos { get; set; }
        public List<TransferBetweenWarehouses> TransferBetweenWarehouses { get; set; }
        public List<Product> Products { get; set; }

    }
}
