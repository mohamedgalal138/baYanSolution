using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.clientPayment.clientPaymentIndex
{
    public class ClientPaymentIndexDto
    {
        public int Id { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public int? InvoiceId { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string TreasuryName { get; set; } = string.Empty;
        public string PayMethodName {  get; set; } = string.Empty;
    }
}
