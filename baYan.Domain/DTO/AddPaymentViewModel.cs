using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.DTO
{
    public class AddPaymentViewModel
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public double Amount { get; set; }
        public DateTime Date { get; set; } 
        public int ClientId { get; set; }
        public int? InvoiceId { get; set; }
        public int PaymethodId { get; set; }
        public int BranchId { get; set; }
        public int TreasuryId { get; set; }
        public string? Comment { get; set; }
        public double? InvoiceTotal { get; set; }
    }

}
