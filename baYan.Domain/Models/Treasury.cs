
using baYan.Domain.Models.ReadModels;

namespace baYan.Domain.Models
{
    public class Treasury
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool bySystem { get; set; } = false;
        public string? Description { get; set; }
        public int AccountId { get; set; }


        public Account Account { get; set; } 
        public List<Payment> payments { get; set; } 
        public List<PosPayment> PosPayments { get; set; }
        public List<Expense> expenses { get; set; } 
        public List<SupplierPayments> SupplierPayments { get; set; } 
        public List<TreasuryTransActions> TransActions { get; set; } 


    }
}

