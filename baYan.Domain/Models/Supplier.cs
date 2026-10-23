using baYan.Domain.Models.ReadModels;
using System.ComponentModel.DataAnnotations;

namespace baYan.Domain.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int AccountNo { get; set; }


        public Account Account { get; set; } 
        public List<Purchase> Purchase { get; set; } 
        public List<SupplierPayments> SupplierPayments { get; set; } 
        public List<RefundPurchase> Refunds { get; set; } 
        public List<SupplierPhones> Phones { get; set; } 
        public List<SupplierTransActions> TransActions { get; set; } 
    }
}
