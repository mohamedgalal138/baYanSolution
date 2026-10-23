using baYan.Domain.Models.ReadModels;
using System.ComponentModel.DataAnnotations;

namespace baYan.Domain.Models
{
    public class PaymentMethod
    {
        public int Id { get; set; }
        public string Name { get; set; }  = string.Empty;
        public bool IsActive { get; set; } = true;
        public bool IsSystem { get; set; } = false;
        public int? AccountId { get; set; }


        public Account Account { get; set; }
        public List<Payment> payments { get;set; } 
        public List<SupplierPayments> SupplierPayments { get;set; }
        public List<TreasuryTransActions> TreasuryTransActions { get;set; }
        public List<PosPayment> PosPayments { get;set; }

    }
}
